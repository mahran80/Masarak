using System.Diagnostics;
using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Domain.Events;
using Masarak.Infrastructure.Persistence;
using Masarak.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Masarak.Tests.ExamLifecycle;

public sealed class ExamExpirySweepSqlTests : IClassFixture<ExamLifecycleFixture>
{
    private readonly ExamLifecycleFixture _fixture;

    public ExamExpirySweepSqlTests(ExamLifecycleFixture fixture)
    {
        _fixture = fixture;
    }

    [SqlConnectedFact]
    public async Task ProcessExpiredExamsAsync_Sweeps200DueInBatchesOf100_LeavesFutureUntouchedAndEmptySweepStable()
    {
        _fixture.PublishEndpointMock.Invocations.Clear();

        var now = _fixture.FixedUtcNow;
        var examStart = now.AddHours(-3);
        var examEnd = now.AddHours(2);

        const int dueCount = 200;
        const int futureCount = 5;

        var dueExamIds = new List<int>(dueCount);
        var futureExamIds = new List<int>(futureCount);

        using (var seedScope = _fixture.CreateServiceScope())
        {
            var db = seedScope.ServiceProvider.GetRequiredService<Context>();

            var dueAttempts = new List<StudentExam>(dueCount);
            for (var i = 0; i < dueCount; i++)
            {
                var exam = Exam.Create(
                    _fixture.SeededTeachingAssignmentId,
                    lessonId: null,
                    title: $"Sweep Due Exam {i:D3}",
                    instructions: null,
                    startTime: examStart,
                    endTime: examEnd,
                    durationMinutes: 60);

                db.Exams.Add(exam);

                // Include exact FixedUtcNow equality on i == 0, and earlier deadlines for others
                var expiresAt = i == 0 ? now : now.AddSeconds(-(i + 1));
                var attempt = StudentExam.Begin(
                    examId: 0,
                    studentId: _fixture.SeededStudentId,
                    durationMinutes: 60,
                    startedAtUtc: examStart,
                    examEndTimeUtc: examEnd);
                attempt.Exam = exam;
                attempt.ExpiresAt = expiresAt;

                dueAttempts.Add(attempt);
                db.StudentExams.Add(attempt);
            }

            var futureAttempts = new List<StudentExam>(futureCount);
            for (var i = 0; i < futureCount; i++)
            {
                var exam = Exam.Create(
                    _fixture.SeededTeachingAssignmentId,
                    lessonId: null,
                    title: $"Sweep Future Exam {i:D3}",
                    instructions: null,
                    startTime: examStart,
                    endTime: examEnd,
                    durationMinutes: 60);

                db.Exams.Add(exam);

                var attempt = StudentExam.Begin(
                    examId: 0,
                    studentId: _fixture.SeededStudentId,
                    durationMinutes: 60,
                    startedAtUtc: now.AddMinutes(-5),
                    examEndTimeUtc: examEnd);
                attempt.Exam = exam;
                attempt.ExpiresAt = now.AddMinutes(30 + i);

                futureAttempts.Add(attempt);
                db.StudentExams.Add(attempt);
            }

            await db.SaveChangesAsync();

            dueExamIds.AddRange(dueAttempts.Select(a => a.StudentExamId));
            futureExamIds.AddRange(futureAttempts.Select(a => a.StudentExamId));
        }

        using var rootScope = _fixture.CreateServiceScope();
        var job = new ExamAutoExpireJob(
            rootScope.ServiceProvider,
            NullLogger<ExamAutoExpireJob>.Instance,
            _fixture.TimeProvider);

        var sw = Stopwatch.StartNew();

        // Sweep 1: processes first 100 due attempts
        await job.ProcessExpiredExamsAsync(CancellationToken.None);

        using (var verifyScope1 = _fixture.CreateServiceScope())
        {
            var db1 = verifyScope1.ServiceProvider.GetRequiredService<Context>();
            var dueTerminalCount1 = await db1.StudentExams
                .AsNoTracking()
                .CountAsync(se => dueExamIds.Contains(se.StudentExamId) &&
                                  se.Status != StudentExamStatus.InProgress);
            var futureInProgressCount1 = await db1.StudentExams
                .AsNoTracking()
                .CountAsync(se => futureExamIds.Contains(se.StudentExamId) &&
                                  se.Status == StudentExamStatus.InProgress);

            Assert.Equal(100, dueTerminalCount1);
            Assert.Equal(futureCount, futureInProgressCount1);
        }

        _fixture.PublishEndpointMock.Verify(
            p => p.Publish(It.IsAny<ExamFullyGradedEvent>(), It.IsAny<CancellationToken>()),
            Times.Exactly(100));

        // Sweep 2: processes remaining 100 due attempts
        await job.ProcessExpiredExamsAsync(CancellationToken.None);

        using (var verifyScope2 = _fixture.CreateServiceScope())
        {
            var db2 = verifyScope2.ServiceProvider.GetRequiredService<Context>();
            var dueTerminalCount2 = await db2.StudentExams
                .AsNoTracking()
                .CountAsync(se => dueExamIds.Contains(se.StudentExamId) &&
                                  se.Status != StudentExamStatus.InProgress);
            var futureInProgressCount2 = await db2.StudentExams
                .AsNoTracking()
                .CountAsync(se => futureExamIds.Contains(se.StudentExamId) &&
                                  se.Status == StudentExamStatus.InProgress);

            Assert.Equal(200, dueTerminalCount2);
            Assert.Equal(futureCount, futureInProgressCount2);
        }

        _fixture.PublishEndpointMock.Verify(
            p => p.Publish(It.IsAny<ExamFullyGradedEvent>(), It.IsAny<CancellationToken>()),
            Times.Exactly(200));

        // Sweep 3: empty later sweep remains stable
        await job.ProcessExpiredExamsAsync(CancellationToken.None);

        sw.Stop();

        using (var verifyScope3 = _fixture.CreateServiceScope())
        {
            var db3 = verifyScope3.ServiceProvider.GetRequiredService<Context>();
            var dueTerminalCount3 = await db3.StudentExams
                .AsNoTracking()
                .CountAsync(se => dueExamIds.Contains(se.StudentExamId) &&
                                  se.Status != StudentExamStatus.InProgress);
            var futureInProgressCount3 = await db3.StudentExams
                .AsNoTracking()
                .CountAsync(se => futureExamIds.Contains(se.StudentExamId) &&
                                  se.Status == StudentExamStatus.InProgress);

            Assert.Equal(200, dueTerminalCount3);
            Assert.Equal(futureCount, futureInProgressCount3);
        }

        _fixture.PublishEndpointMock.Verify(
            p => p.Publish(It.IsAny<ExamFullyGradedEvent>(), It.IsAny<CancellationToken>()),
            Times.Exactly(200));
    }
}
