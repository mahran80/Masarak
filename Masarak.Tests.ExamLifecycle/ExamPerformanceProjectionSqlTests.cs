using Masarak.Application.Interfaces;
using Masarak.Domain.Entities;
using Masarak.Domain.Events;
using Masarak.Infrastructure.Messaging;
using Masarak.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Masarak.Tests.ExamLifecycle;

public sealed class ExamPerformanceProjectionSqlTests : IClassFixture<ExamLifecycleFixture>
{
    private readonly ExamLifecycleFixture _fixture;

    public ExamPerformanceProjectionSqlTests(ExamLifecycleFixture fixture)
    {
        _fixture = fixture;
    }

    [SqlConnectedFact]
    public async Task ConcurrentExamGradedConsumer_SerializesPerStudent_ProducesSingleProjectionRow()
    {
        var start = _fixture.FixedUtcNow.AddHours(-2);
        var end = _fixture.FixedUtcNow.AddHours(-1);

        var (exam, _) = await _fixture.SeedPublishedExamAsync(
            title: "Concurrent Projection Test Exam",
            startTimeUtc: start,
            endTimeUtc: end,
            durationMinutes: 60);

        var expectedScore = exam.TotalMarks * 0.85m;

        int studentExamId;
        int subjectId;
        int classId;
        string academicYear;

        using (var seedScope = _fixture.CreateServiceScope())
        {
            var db = seedScope.ServiceProvider.GetRequiredService<Context>();
            var ta = await db.TeachingAssignments
                .FirstAsync(x => x.AssignmentId == _fixture.SeededTeachingAssignmentId);

            subjectId = ta.SubjectId;
            classId = ta.ClassId;
            academicYear = ta.AcademicYear.ToString();

            var studentExam = StudentExam.Begin(exam.ExamId, _fixture.SeededStudentId, 60, start, end);
            studentExam.MarkSubmitted(end);
            studentExam.FinalizeFullAutoGrading(expectedScore);

            db.StudentExams.Add(studentExam);
            await db.SaveChangesAsync();

            studentExamId = studentExam.StudentExamId;
        }

        var message = new ExamFullyGradedEvent(
            studentExamId,
            _fixture.SeededStudentUserId,
            subjectId,
            classId);

        async Task InvokeConsumerAsync()
        {
            using var scope = _fixture.CreateServiceScope();
            var db = scope.ServiceProvider.GetRequiredService<Context>();
            var repo = scope.ServiceProvider.GetRequiredService<IStudentPerformanceRepository>();
            var consumer = new ExamGradedConsumer(repo, db, NullLogger<ExamGradedConsumer>.Instance);

            var consumeContext = new Mock<ConsumeContext<ExamFullyGradedEvent>>();
            consumeContext.SetupGet(c => c.Message).Returns(message);
            consumeContext.SetupGet(c => c.CancellationToken).Returns(CancellationToken.None);

            await consumer.Consume(consumeContext.Object);
        }

        async Task ObserveReadOnlyAsync()
        {
            using var scope = _fixture.CreateServiceScope();
            var repo = scope.ServiceProvider.GetRequiredService<IStudentPerformanceRepository>();
            _ = await repo.GetByStudentSubjectClassAsync(
                _fixture.SeededStudentId,
                subjectId,
                academicYear);
        }

        // Invoke consumer and read-only observer concurrently from separate DI scopes
        await Task.WhenAll(
            InvokeConsumerAsync(),
            InvokeConsumerAsync(),
            InvokeConsumerAsync(),
            InvokeConsumerAsync(),
            ObserveReadOnlyAsync());

        // Assert exactly one projection row exists with expected graded exam data
        using var verifyScope = _fixture.CreateServiceScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<Context>();
        var verifyRepo = verifyScope.ServiceProvider.GetRequiredService<IStudentPerformanceRepository>();

        var rows = await verifyDb.StudentPerformances
            .AsNoTracking()
            .Where(sp => sp.StudentId == _fixture.SeededStudentId &&
                         sp.SubjectId == subjectId &&
                         sp.AcademicYear == academicYear)
            .ToListAsync();

        var projection = Assert.Single(rows);
        Assert.Equal(classId, projection.ClassId);
        Assert.Equal(1, projection.TotalExamsTaken);
        Assert.Equal(85m, projection.AvgExam);

        var repoRead = await verifyRepo.GetByStudentSubjectClassAsync(
            _fixture.SeededStudentId, subjectId, academicYear);
        Assert.NotNull(repoRead);
        Assert.Equal(85m, repoRead!.AvgExam);
    }

    [SqlConnectedFact]
    public async Task ExamGradedConsumer_WhenNoGradedExamsRemain_ResetsAvgExamToZeroAndPreservesWeightedAssignment()
    {
        var start = _fixture.FixedUtcNow.AddHours(-3);
        var end = _fixture.FixedUtcNow.AddHours(-2);

        var (exam, _) = await _fixture.SeedPublishedExamAsync(
            title: "Projection Reset Test Exam",
            startTimeUtc: start,
            endTimeUtc: end,
            durationMinutes: 60);

        var expectedExamScore = exam.TotalMarks * 0.85m;

        int studentExamId;
        int subjectId;
        int classId;
        string academicYear;

        using (var seedScope = _fixture.CreateServiceScope())
        {
            var db = seedScope.ServiceProvider.GetRequiredService<Context>();
            var ta = await db.TeachingAssignments
                .FirstAsync(x => x.AssignmentId == _fixture.SeededTeachingAssignmentId);

            subjectId = ta.SubjectId;
            classId = ta.ClassId;
            academicYear = ta.AcademicYear.ToString();

            var assignment = Assignment.Create(
                _fixture.SeededTeachingAssignmentId,
                lessonId: null,
                title: "Weighted Assignment",
                instructions: null,
                dueDate: end,
                maxScore: 40m);
            assignment.Publish();
            db.Assignments.Add(assignment);
            await db.SaveChangesAsync();

            var submission = Submission.Create(
                assignment.AssignmentId,
                _fixture.SeededStudentId,
                answerText: "answer",
                fileUrl: null,
                fileBlobName: null);
            submission.Grade(30m, null);
            db.Submissions.Add(submission);

            var studentExam = StudentExam.Begin(exam.ExamId, _fixture.SeededStudentId, 60, start, end);
            studentExam.MarkSubmitted(end);
            studentExam.FinalizeFullAutoGrading(expectedExamScore);
            db.StudentExams.Add(studentExam);

            await db.SaveChangesAsync();
            studentExamId = studentExam.StudentExamId;
        }

        var message = new ExamFullyGradedEvent(
            studentExamId,
            _fixture.SeededStudentUserId,
            subjectId,
            classId);

        async Task InvokeConsumerAsync()
        {
            using var scope = _fixture.CreateServiceScope();
            var db = scope.ServiceProvider.GetRequiredService<Context>();
            var repo = scope.ServiceProvider.GetRequiredService<IStudentPerformanceRepository>();
            var consumer = new ExamGradedConsumer(repo, db, NullLogger<ExamGradedConsumer>.Instance);

            var consumeContext = new Mock<ConsumeContext<ExamFullyGradedEvent>>();
            consumeContext.SetupGet(c => c.Message).Returns(message);
            consumeContext.SetupGet(c => c.CancellationToken).Returns(CancellationToken.None);

            await consumer.Consume(consumeContext.Object);
        }

        // First pass: nonempty graded exam + graded assignment
        await InvokeConsumerAsync();

        using (var midScope = _fixture.CreateServiceScope())
        {
            var midDb = midScope.ServiceProvider.GetRequiredService<Context>();
            var midRow = await midDb.StudentPerformances
                .AsNoTracking()
                .SingleAsync(sp => sp.StudentId == _fixture.SeededStudentId &&
                                   sp.SubjectId == subjectId &&
                                   sp.AcademicYear == academicYear);

            Assert.Equal(1, midRow.TotalExamsTaken);
            Assert.Equal(85m, midRow.AvgExam);
            Assert.Equal(1, midRow.TotalAssignmentsSubmitted);
            Assert.Equal(75m, midRow.AvgAssignment);

            // Move exam.EndTime far into the future relative to real UTC so no graded exam qualifies
            await midDb.Exams
                .Where(e => e.ExamId == exam.ExamId)
                .ExecuteUpdateAsync(s => s.SetProperty(e => e.EndTime, DateTime.UtcNow.AddDays(1)));
        }

        // Second pass: empty graded exams, same projection row
        await InvokeConsumerAsync();

        using var verifyScope = _fixture.CreateServiceScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<Context>();

        var rows = await verifyDb.StudentPerformances
            .AsNoTracking()
            .Where(sp => sp.StudentId == _fixture.SeededStudentId &&
                         sp.SubjectId == subjectId &&
                         sp.AcademicYear == academicYear)
            .ToListAsync();

        var projection = Assert.Single(rows);
        Assert.Equal(0, projection.TotalExamsTaken);
        Assert.Equal(0m, projection.AvgExam);
        Assert.Equal(1, projection.TotalAssignmentsSubmitted);
        Assert.Equal(75m, projection.AvgAssignment);
    }
}
