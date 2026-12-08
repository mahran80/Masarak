using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Masarak.Application.DTOs;
using Masarak.Application.Interfaces;
using Masarak.Domain.Enums;
using Masarak.Domain.Events;
using Masarak.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Masarak.Tests.ExamLifecycle;

public sealed class ExamLifecycleCommitFaultTests(ExamLifecycleFixture fixture) : IClassFixture<ExamLifecycleFixture>
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(30);

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    [SqlConnectedFact]
    public async Task SQL_FAULT_01_StartExam_PostCommitFault_ReturnsCanonicalSingleAttempt()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, _) = await fixture.SeedPublishedExamAsync(
            title: "SQL_FAULT_01 Exam",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(50),
            durationMinutes: 60);

        using var client = fixture.CreateAuthorizedStudentClient();

        ExamAttemptDto? firstAttempt;
        using (fixture.ArmOneShotPostCommitFault())
        {
            using var startResponse = await client.PostAsync(
                $"api/student/assessment/exams/{exam.ExamId}/start",
                content: null,
                ct);

            Assert.Equal(1, fixture.CommitFaultFiredCount);
            Assert.Equal(HttpStatusCode.OK, startResponse.StatusCode);

            firstAttempt = await startResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions, ct);
            Assert.NotNull(firstAttempt);
            Assert.Equal(exam.ExamId, firstAttempt.ExamId);
        }

        using var replayResponse = await client.PostAsync(
            $"api/student/assessment/exams/{exam.ExamId}/start",
            content: null,
            ct);

        Assert.Equal(HttpStatusCode.OK, replayResponse.StatusCode);
        var replayAttempt = await replayResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions, ct);
        Assert.NotNull(replayAttempt);
        Assert.Equal(firstAttempt.StudentExamId, replayAttempt.StudentExamId);

        using var verifyScope = fixture.CreateServiceScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
        var attempts = await db.StudentExams
            .AsNoTracking()
            .Where(se => se.ExamId == exam.ExamId && se.StudentId == fixture.SeededStudentId)
            .ToListAsync(ct);

        var persistedAttempt = Assert.Single(attempts);
        Assert.Equal(firstAttempt.StudentExamId, persistedAttempt.StudentExamId);
    }

    [SqlConnectedFact]
    public async Task SQL_FAULT_02_SaveAndClearAnswer_PostCommitFault_PersistsSingleAnswerAtExpectedRevision()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, mcq) = await fixture.SeedPublishedExamAsync(
            title: "SQL_FAULT_02 Exam",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(50),
            durationMinutes: 60);

        using var client = fixture.CreateAuthorizedStudentClient();

        using var startResponse = await client.PostAsync(
            $"api/student/assessment/exams/{exam.ExamId}/start",
            content: null,
            ct);
        startResponse.EnsureSuccessStatusCode();
        var attempt = await startResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions, ct);
        Assert.NotNull(attempt);

        using (fixture.ArmOneShotPostCommitFault())
        {
            using var saveForm = BuildSaveAnswerMultipart(mcq.QuestionId, selectedOptionId: "A", expectedRevision: "0");
            using var saveResponse = await client.PostAsync(
                $"api/student/assessment/student-exams/{attempt.StudentExamId}/answers",
                saveForm,
                ct);

            Assert.Equal(1, fixture.CommitFaultFiredCount);
            Assert.Equal(HttpStatusCode.OK, saveResponse.StatusCode);

            var saveResult = await saveResponse.Content.ReadFromJsonAsync<SaveAnswerResultDto>(JsonOptions, ct);
            Assert.NotNull(saveResult);
            Assert.Equal("1", saveResult.Revision);
        }

        using (var attemptAfterSaveResponse = await client.GetAsync($"api/student/assessment/exams/{exam.ExamId}/attempt", ct))
        {
            Assert.Equal(HttpStatusCode.OK, attemptAfterSaveResponse.StatusCode);
            var refreshedAttempt = await attemptAfterSaveResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions, ct);
            Assert.NotNull(refreshedAttempt);
            var savedDto = Assert.Single(refreshedAttempt.SavedAnswers, a => a.QuestionId == mcq.QuestionId);
            Assert.Equal("1", savedDto.Revision);
            Assert.Equal("A", savedDto.SelectedOptionId);
        }

        using (var verifyScope = fixture.CreateServiceScope())
        {
            var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
            var answers = await db.StudentAnswers
                .AsNoTracking()
                .Where(a => a.StudentExamId == attempt.StudentExamId && a.QuestionId == mcq.QuestionId)
                .ToListAsync(ct);

            var persisted = Assert.Single(answers);
            Assert.Equal(1L, persisted.Revision);
            Assert.Equal("A", persisted.SelectedOptionId);
        }

        using (fixture.ArmOneShotPostCommitFault())
        {
            using var clearForm = BuildSaveAnswerMultipart(mcq.QuestionId, selectedOptionId: null, expectedRevision: "1");
            using var clearResponse = await client.PostAsync(
                $"api/student/assessment/student-exams/{attempt.StudentExamId}/answers",
                clearForm,
                ct);

            Assert.Equal(1, fixture.CommitFaultFiredCount);
            Assert.Equal(HttpStatusCode.OK, clearResponse.StatusCode);

            var clearResult = await clearResponse.Content.ReadFromJsonAsync<SaveAnswerResultDto>(JsonOptions, ct);
            Assert.NotNull(clearResult);
            Assert.Equal("2", clearResult.Revision);
        }

        using (var attemptAfterClearResponse = await client.GetAsync($"api/student/assessment/exams/{exam.ExamId}/attempt", ct))
        {
            Assert.Equal(HttpStatusCode.OK, attemptAfterClearResponse.StatusCode);
            var refreshedAttempt = await attemptAfterClearResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions, ct);
            Assert.NotNull(refreshedAttempt);
            var clearedDto = Assert.Single(refreshedAttempt.SavedAnswers, a => a.QuestionId == mcq.QuestionId);
            Assert.Equal("2", clearedDto.Revision);
            Assert.True(string.IsNullOrEmpty(clearedDto.SelectedOptionId));
        }

        using (var verifyScope = fixture.CreateServiceScope())
        {
            var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
            var answers = await db.StudentAnswers
                .AsNoTracking()
                .Where(a => a.StudentExamId == attempt.StudentExamId && a.QuestionId == mcq.QuestionId)
                .ToListAsync(ct);

            var persisted = Assert.Single(answers);
            Assert.Equal(2L, persisted.Revision);
            Assert.True(string.IsNullOrEmpty(persisted.SelectedOptionId));
        }
    }

    [SqlConnectedFact]
    public async Task SQL_FAULT_03_PreCommitFault_RollsBackAbortedCommit_AndLaterNormalRetrySucceeds()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, _) = await fixture.SeedPublishedExamAsync(
            title: "SQL_FAULT_03 Exam",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(50),
            durationMinutes: 60);

        using var client = fixture.CreateAuthorizedStudentClient();

        using (fixture.ArmOneShotPreCommitFault())
        {
            using var startResponse = await client.PostAsync(
                $"api/student/assessment/exams/{exam.ExamId}/start",
                content: null,
                ct);

            Assert.Equal(1, fixture.CommitFaultFiredCount);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, startResponse.StatusCode);
            Assert.True(startResponse.Headers.RetryAfter != null ||
                        startResponse.Headers.Contains("Retry-After"));
        }

        using (var verifyScope = fixture.CreateServiceScope())
        {
            var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
            var countBeforeRetry = await db.StudentExams
                .CountAsync(se => se.ExamId == exam.ExamId && se.StudentId == fixture.SeededStudentId, ct);
            Assert.Equal(0, countBeforeRetry);
        }

        using var retryResponse = await client.PostAsync(
            $"api/student/assessment/exams/{exam.ExamId}/start",
            content: null,
            ct);

        Assert.Equal(HttpStatusCode.OK, retryResponse.StatusCode);
        var retryAttempt = await retryResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions, ct);
        Assert.NotNull(retryAttempt);

        using (var verifyScope = fixture.CreateServiceScope())
        {
            var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
            var attempts = await db.StudentExams
                .AsNoTracking()
                .Where(se => se.ExamId == exam.ExamId && se.StudentId == fixture.SeededStudentId)
                .ToListAsync(ct);

            Assert.Single(attempts);
        }
    }

    [SqlConnectedFact]
    public async Task SQL_FAULT_04_SubmitExam_PostCommitFault_ReturnsCanonicalReceipt_AndReplayPublishesNoSecondEvent()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, mcq) = await fixture.SeedPublishedExamAsync(
            title: "SQL_FAULT_04 Exam",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(50),
            durationMinutes: 60,
            includeTrueFalseQuestion: false);

        using var client = fixture.CreateAuthorizedStudentClient();

        using var startResponse = await client.PostAsync(
            $"api/student/assessment/exams/{exam.ExamId}/start",
            content: null,
            ct);
        startResponse.EnsureSuccessStatusCode();
        var attempt = await startResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions, ct);
        Assert.NotNull(attempt);

        using (var saveForm = BuildSaveAnswerMultipart(mcq.QuestionId, selectedOptionId: "A", expectedRevision: "0"))
        using (var saveResponse = await client.PostAsync(
            $"api/student/assessment/student-exams/{attempt.StudentExamId}/answers",
            saveForm,
            ct))
        {
            saveResponse.EnsureSuccessStatusCode();
        }

        ExamResultDto? firstReceipt;
        using (fixture.ArmOneShotPostCommitFault())
        {
            using var submitResponse = await client.PostAsync(
                $"api/student/assessment/student-exams/{attempt.StudentExamId}/submit",
                content: null,
                ct);

            Assert.Equal(1, fixture.CommitFaultFiredCount);
            Assert.Equal(HttpStatusCode.OK, submitResponse.StatusCode);

            firstReceipt = await submitResponse.Content.ReadFromJsonAsync<ExamResultDto>(JsonOptions, ct);
            Assert.NotNull(firstReceipt);
            Assert.Equal(attempt.StudentExamId, firstReceipt.StudentExamId);
            Assert.Equal(StudentExamStatus.Graded, firstReceipt.Status);
        }

        using var replaySubmitResponse = await client.PostAsync(
            $"api/student/assessment/student-exams/{attempt.StudentExamId}/submit",
            content: null,
            ct);

        Assert.Equal(HttpStatusCode.OK, replaySubmitResponse.StatusCode);
        var replayReceipt = await replaySubmitResponse.Content.ReadFromJsonAsync<ExamResultDto>(JsonOptions, ct);
        Assert.NotNull(replayReceipt);

        Assert.Equal(firstReceipt.StudentExamId, replayReceipt.StudentExamId);
        Assert.Equal(firstReceipt.Status, replayReceipt.Status);
        Assert.Equal(firstReceipt.SubmittedAt, replayReceipt.SubmittedAt);
        Assert.Equal(firstReceipt.FinalScore, replayReceipt.FinalScore);
        Assert.Equal(firstReceipt.TotalMarks, replayReceipt.TotalMarks);
        Assert.Equal(firstReceipt.Percentage, replayReceipt.Percentage);
        Assert.Equal(firstReceipt.IsReleased, replayReceipt.IsReleased);
        Assert.Equal(firstReceipt.ReleaseAt, replayReceipt.ReleaseAt);
        Assert.Equal(firstReceipt.HasPendingManualGrading, replayReceipt.HasPendingManualGrading);

        fixture.PublishEndpointMock.Verify(
            p => p.Publish(
                It.Is<ExamFullyGradedEvent>(e => e.StudentExamId == attempt.StudentExamId),
                It.IsAny<CancellationToken>()),
            Times.AtMostOnce);
    }

    [SqlConnectedFact]
    public async Task SQL_FAULT_05_ExpireExamAttempt_PostCommitFault_PersistsDeadlineSubmissionAndSingleTransition()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, _) = await fixture.SeedPublishedExamAsync(
            title: "SQL_FAULT_05 Exam",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(50),
            durationMinutes: 60,
            includeTrueFalseQuestion: false);

        using var client = fixture.CreateAuthorizedStudentClient();

        using var startResponse = await client.PostAsync(
            $"api/student/assessment/exams/{exam.ExamId}/start",
            content: null,
            ct);
        startResponse.EnsureSuccessStatusCode();
        var attempt = await startResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions, ct);
        Assert.NotNull(attempt);

        try
        {
            fixture.TimeProvider.SetUtcNow(new DateTimeOffset(attempt.ExpiresAt, TimeSpan.Zero));

            using (fixture.ArmOneShotPostCommitFault())
            {
                using var expireScope = fixture.CreateServiceScope();
                var assessmentService = expireScope.ServiceProvider.GetRequiredService<IAssessmentService>();
                await assessmentService.ExpireExamAttemptAsync(attempt.StudentExamId, ct);
                Assert.Equal(1, fixture.CommitFaultFiredCount);
            }

            using var verifyScope = fixture.CreateServiceScope();
            var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
            var persisted = await db.StudentExams
                .AsNoTracking()
                .SingleAsync(se => se.StudentExamId == attempt.StudentExamId, ct);

            Assert.Equal(attempt.ExpiresAt, persisted.SubmittedAt);
            Assert.True(persisted.Status is StudentExamStatus.Submitted or StudentExamStatus.Graded);

            fixture.PublishEndpointMock.Verify(
                p => p.Publish(
                    It.Is<ExamFullyGradedEvent>(e => e.StudentExamId == attempt.StudentExamId),
                    It.IsAny<CancellationToken>()),
                Times.AtMostOnce);
        }
        finally
        {
            fixture.TimeProvider.SetUtcNow(new DateTimeOffset(fixture.FixedUtcNow, TimeSpan.Zero));
        }
    }

    [SqlConnectedFact]
    public async Task SQL_FAULT_06_GradeStudentAnswer_PostCommitFault_PersistsManualMarkAndAllowsSafeIdempotentReplay()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (studentExamId, answerId, _) = await fixture.SeedLegacyStudentAnswerAttachmentAsync("sql-fault-manual.pdf");

        decimal questionMarks;
        using (var prepScope = fixture.CreateServiceScope())
        {
            var db = prepScope.ServiceProvider.GetRequiredService<Context>();
            var answer = await db.StudentAnswers
                .Include(a => a.Question)
                .SingleAsync(a => a.AnswerId == answerId, ct);
            answer.Question.Type = QuestionType.Essay;
            questionMarks = answer.Question.Marks;
            await db.SaveChangesAsync(ct);
        }

        var awardedMarks = Math.Min(5m, questionMarks);
        var gradeRequest = new GradeStudentAnswerRequest
        {
            MarksAwarded = awardedMarks,
            Feedback = "Good essay"
        };

        using (fixture.ArmOneShotPostCommitFault())
        {
            using var gradeScope = fixture.CreateServiceScope();
            var assessmentService = gradeScope.ServiceProvider.GetRequiredService<IAssessmentService>();
            await assessmentService.GradeStudentAnswerAsync(fixture.SeededTeacherUserId, answerId, gradeRequest, ct);
            Assert.Equal(1, fixture.CommitFaultFiredCount);
        }

        using (var verifyScope = fixture.CreateServiceScope())
        {
            var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
            var persistedAnswer = await db.StudentAnswers
                .AsNoTracking()
                .SingleAsync(a => a.AnswerId == answerId, ct);
            var persistedExam = await db.StudentExams
                .AsNoTracking()
                .SingleAsync(se => se.StudentExamId == studentExamId, ct);

            Assert.Equal(awardedMarks, persistedAnswer.MarksAwarded);
            Assert.Equal(StudentExamStatus.Graded, persistedExam.Status);
        }

        using (var replayScope = fixture.CreateServiceScope())
        {
            var assessmentService = replayScope.ServiceProvider.GetRequiredService<IAssessmentService>();
            await assessmentService.GradeStudentAnswerAsync(fixture.SeededTeacherUserId, answerId, gradeRequest, ct);
        }

        using (var verifyReplayScope = fixture.CreateServiceScope())
        {
            var db = verifyReplayScope.ServiceProvider.GetRequiredService<Context>();
            var persistedAnswer = await db.StudentAnswers
                .AsNoTracking()
                .SingleAsync(a => a.AnswerId == answerId, ct);
            var persistedExam = await db.StudentExams
                .AsNoTracking()
                .SingleAsync(se => se.StudentExamId == studentExamId, ct);

            Assert.Equal(awardedMarks, persistedAnswer.MarksAwarded);
            Assert.Equal(StudentExamStatus.Graded, persistedExam.Status);
        }
    }

    [SqlConnectedFact]
    public async Task SQL_FAULT_07_SaveAnswer_PostCommitFaultWithConcurrentSupersedingWrite_Returns409AndPreservesWinner()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, mcq) = await fixture.SeedPublishedExamAsync(
            title: "SQL_FAULT_07 Exam",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(50),
            durationMinutes: 60);

        using var client = fixture.CreateAuthorizedStudentClient();
        using var competingClient = fixture.CreateAuthorizedStudentClient();

        using var startResponse = await client.PostAsync(
            $"api/student/assessment/exams/{exam.ExamId}/start",
            content: null,
            ct);
        startResponse.EnsureSuccessStatusCode();
        var attempt = await startResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions, ct);
        Assert.NotNull(attempt);

        using (fixture.ArmOneShotPostCommitFault(async callbackCt =>
        {
            using var competingForm = BuildSaveAnswerMultipart(mcq.QuestionId, selectedOptionId: "B", expectedRevision: "1");
            using var competingResponse = await competingClient.PostAsync(
                $"api/student/assessment/student-exams/{attempt.StudentExamId}/answers",
                competingForm,
                callbackCt);

            Assert.Equal(HttpStatusCode.OK, competingResponse.StatusCode);
            var competingResult = await competingResponse.Content.ReadFromJsonAsync<SaveAnswerResultDto>(JsonOptions, callbackCt);
            Assert.NotNull(competingResult);
            Assert.Equal("2", competingResult.Revision);
        }))
        {
            using var firstForm = BuildSaveAnswerMultipart(mcq.QuestionId, selectedOptionId: "A", expectedRevision: "0");
            using var firstResponse = await client.PostAsync(
                $"api/student/assessment/student-exams/{attempt.StudentExamId}/answers",
                firstForm,
                ct);

            Assert.Equal(1, fixture.CommitFaultFiredCount);
            Assert.Equal(HttpStatusCode.Conflict, firstResponse.StatusCode);
        }

        using var verifyScope = fixture.CreateServiceScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
        var persisted = await db.StudentAnswers
            .AsNoTracking()
            .SingleAsync(a => a.StudentExamId == attempt.StudentExamId && a.QuestionId == mcq.QuestionId, ct);

        Assert.Equal(2L, persisted.Revision);
        Assert.Equal("B", persisted.SelectedOptionId);
    }

    private static MultipartFormDataContent BuildSaveAnswerMultipart(
        int questionId,
        string? selectedOptionId,
        string expectedRevision)
    {
        var form = new MultipartFormDataContent();
        form.Add(new StringContent(questionId.ToString()), "QuestionId");
        if (selectedOptionId != null)
        {
            form.Add(new StringContent(selectedOptionId), "SelectedOptionId");
        }
        form.Add(new StringContent(expectedRevision), "ExpectedRevision");
        return form;
    }
}
