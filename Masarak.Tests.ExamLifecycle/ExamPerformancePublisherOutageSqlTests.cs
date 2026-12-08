using Masarak.Application.DTOs;
using Masarak.Application.Interfaces;
using Masarak.Domain.Entities;
using Masarak.Domain.Events;
using Masarak.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Masarak.Tests.ExamLifecycle;

public sealed class ExamPerformancePublisherOutageSqlTests(ExamLifecycleFixture fixture)
    : IClassFixture<ExamLifecycleFixture>
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(30);

    [SqlConnectedFact]
    public async Task SubmitExam_WhenPublisherThrowsAfterCommit_KeepsCanonicalResultAndComputesAuthoritativePerformance()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, mcq) = await fixture.SeedPublishedExamAsync(
            title: "Publisher Outage Performance Exam",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(50),
            durationMinutes: 60,
            includeTrueFalseQuestion: false);

        using (var seedScope = fixture.CreateServiceScope())
        {
            var db = seedScope.ServiceProvider.GetRequiredService<Context>();

            var assignment1 = Assignment.Create(
                fixture.SeededTeachingAssignmentId,
                lessonId: null,
                title: "Outage Test Assignment 1",
                instructions: null,
                dueDate: fixture.FixedUtcNow.AddDays(1),
                maxScore: 20m);
            assignment1.Publish();

            var assignment2 = Assignment.Create(
                fixture.SeededTeachingAssignmentId,
                lessonId: null,
                title: "Outage Test Assignment 2",
                instructions: null,
                dueDate: fixture.FixedUtcNow.AddDays(2),
                maxScore: 80m);
            assignment2.Publish();

            db.Assignments.AddRange(assignment1, assignment2);
            await db.SaveChangesAsync(ct);

            var submission1 = Submission.Create(
                assignment1.AssignmentId,
                fixture.SeededStudentId,
                answerText: "Submission 1",
                fileUrl: null,
                fileBlobName: null);
            submission1.Grade(20m, "Full marks");

            var submission2 = Submission.Create(
                assignment2.AssignmentId,
                fixture.SeededStudentId,
                answerText: "Submission 2",
                fileUrl: null,
                fileBlobName: null);
            submission2.Grade(40m, "Half marks");

            db.Submissions.AddRange(submission1, submission2);
            await db.SaveChangesAsync(ct);
        }

        fixture.PublishEndpointMock.Reset();
        fixture.PublishEndpointMock
            .Setup(x => x.Publish(It.IsAny<ExamFullyGradedEvent>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Simulated publisher outage"));

        int studentExamId;
        using (var attemptScope = fixture.CreateServiceScope())
        {
            var assessmentService = attemptScope.ServiceProvider.GetRequiredService<IAssessmentService>();

            var attempt = await assessmentService.StartExamAttemptAsync(fixture.SeededStudentUserId, exam.ExamId, ct);
            studentExamId = attempt.StudentExamId;

            await assessmentService.SaveAnswerAsync(
                fixture.SeededStudentUserId,
                studentExamId,
                new SaveAnswerRequest
                {
                    QuestionId = mcq.QuestionId,
                    SelectedOptionId = "A",
                    ExpectedRevision = "0"
                },
                fileStream: null,
                fileName: null,
                contentType: null,
                ct);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => assessmentService.SubmitExamAsync(fixture.SeededStudentUserId, studentExamId, ct));
        }

        fixture.PublishEndpointMock.Verify(
            x => x.Publish(It.IsAny<ExamFullyGradedEvent>(), It.IsAny<CancellationToken>()),
            Times.Once);

        using (var preReleaseScope = fixture.CreateServiceScope())
        {
            var assessmentService = preReleaseScope.ServiceProvider.GetRequiredService<IAssessmentService>();
            var preReleaseResult = await assessmentService.GetStudentExamResultAsync(
                fixture.SeededStudentUserId,
                studentExamId,
                ct);

            Assert.False(preReleaseResult.IsReleased);
        }

        fixture.TimeProvider.SetUtcNow(new DateTimeOffset(exam.EndTime, TimeSpan.Zero));

        using (var perfScope = fixture.CreateServiceScope())
        {
            var assessmentService = perfScope.ServiceProvider.GetRequiredService<IAssessmentService>();
            var db = perfScope.ServiceProvider.GetRequiredService<Context>();

            var performanceList = (await assessmentService.GetStudentPerformanceAsync(
                fixture.SeededStudentUserId,
                "2026",
                ct)).ToList();

            var performance = Assert.Single(performanceList);
            Assert.Equal(100m, performance.AverageExamScore);
            Assert.Equal(60m, performance.AverageAssignmentScore);
            Assert.Equal(1, performance.TotalExamsTaken);
            Assert.Equal(2, performance.TotalAssignmentsSubmitted);

            var projectionCount = await db.StudentPerformances
                .CountAsync(sp => sp.StudentId == fixture.SeededStudentId, ct);
            Assert.Equal(0, projectionCount);
        }
    }
}
