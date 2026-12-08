using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Masarak.Application.DTOs;
using Masarak.Domain.Enums;
using Masarak.Domain.Events;
using Moq;

namespace Masarak.Tests.ExamLifecycle;

public sealed class SqlConnectedFactAttribute : FactAttribute
{
    public SqlConnectedFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(ExamLifecycleFixture.SqlConnectionEnvVar)))
        {
            Skip = $"Set {ExamLifecycleFixture.SqlConnectionEnvVar} to run SQL-connected EXM tests.";
        }
    }
}

public sealed class ExamLifecycleConnectedTests(ExamLifecycleFixture fixture) : IClassFixture<ExamLifecycleFixture>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [SqlConnectedFact]
    public async Task AuthorizedStudent_StartGetSaveClearSubmit_BeforeScheduledRelease_ReturnsReceipt()
    {
        fixture.PublishEndpointMock.Reset();
        var (exam, mcq) = await fixture.SeedPublishedExamAsync(
            title: "EXM-01 Normal Lifecycle",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(90),
            durationMinutes: 60,
            includeTrueFalseQuestion: true);

        using var client = fixture.CreateAuthorizedStudentClient();

        // 1. Start attempt
        var startResponse = await client.PostAsync($"/api/student/assessment/exams/{exam.ExamId}/start", content: null);
        Assert.Equal(HttpStatusCode.OK, startResponse.StatusCode);

        var started = await startResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions);
        Assert.NotNull(started);
        Assert.True(started.StudentExamId > 0);
        Assert.Equal(exam.ExamId, started.ExamId);
        Assert.Equal(fixture.FixedUtcNow.AddMinutes(60), started.ExpiresAt);
        Assert.Equal(2, started.Questions.Count());
        Assert.Empty(started.SavedAnswers);

        // 2. Canonical GET attempt
        var getBeforeSaveResponse = await client.GetAsync($"/api/student/assessment/exams/{exam.ExamId}/attempt");
        Assert.Equal(HttpStatusCode.OK, getBeforeSaveResponse.StatusCode);

        var fetched = await getBeforeSaveResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions);
        Assert.NotNull(fetched);
        Assert.Equal(started.StudentExamId, fetched.StudentExamId);
        Assert.Equal(2, fetched.Questions.Count());
        Assert.Empty(fetched.SavedAnswers);

        // 3. Save answer: revision 0 -> 1
        using var saveContent = new MultipartFormDataContent();
        saveContent.Add(new StringContent(mcq.QuestionId.ToString()), "QuestionId");
        saveContent.Add(new StringContent("A"), "SelectedOptionId");
        saveContent.Add(new StringContent("0"), "ExpectedRevision");
        var saveResponse = await client.PostAsync($"/api/student/assessment/student-exams/{started.StudentExamId}/answers", saveContent);
        Assert.Equal(HttpStatusCode.OK, saveResponse.StatusCode);

        var saveResult = await saveResponse.Content.ReadFromJsonAsync<SaveAnswerResultDto>(JsonOptions);
        Assert.NotNull(saveResult);
        Assert.Equal(mcq.QuestionId, saveResult.QuestionId);
        Assert.Equal("1", saveResult.Revision);
        Assert.Equal(fixture.FixedUtcNow, saveResult.ServerNowUtc);

        var afterSave = await client.GetFromJsonAsync<ExamAttemptDto>($"/api/student/assessment/exams/{exam.ExamId}/attempt", JsonOptions);
        Assert.NotNull(afterSave);
        var savedAfterSave = Assert.Single(afterSave.SavedAnswers, a => a.QuestionId == mcq.QuestionId);
        Assert.Equal("A", savedAfterSave.SelectedOptionId);
        Assert.Equal("1", savedAfterSave.Revision);

        // 4. Clear answer: revision 1 -> 2
        using var clearContent = new MultipartFormDataContent();
        clearContent.Add(new StringContent(mcq.QuestionId.ToString()), "QuestionId");
        clearContent.Add(new StringContent("1"), "ExpectedRevision");
        var clearResponse = await client.PostAsync($"/api/student/assessment/student-exams/{started.StudentExamId}/answers", clearContent);
        Assert.Equal(HttpStatusCode.OK, clearResponse.StatusCode);

        var clearResult = await clearResponse.Content.ReadFromJsonAsync<SaveAnswerResultDto>(JsonOptions);
        Assert.NotNull(clearResult);
        Assert.Equal(mcq.QuestionId, clearResult.QuestionId);
        Assert.Equal("2", clearResult.Revision);

        var afterClear = await client.GetFromJsonAsync<ExamAttemptDto>($"/api/student/assessment/exams/{exam.ExamId}/attempt", JsonOptions);
        Assert.NotNull(afterClear);
        var savedAfterClear = Assert.Single(afterClear.SavedAnswers, a => a.QuestionId == mcq.QuestionId);
        Assert.True(string.IsNullOrEmpty(savedAfterClear.SelectedOptionId));
        Assert.True(string.IsNullOrEmpty(savedAfterClear.AnswerText));
        Assert.Equal("2", savedAfterClear.Revision);

        // 5. Submit before scheduled release -> receipt only
        var submitResponse = await client.PostAsync($"/api/student/assessment/student-exams/{started.StudentExamId}/submit", content: null);
        Assert.Equal(HttpStatusCode.OK, submitResponse.StatusCode);

        var receipt = await submitResponse.Content.ReadFromJsonAsync<ExamResultDto>(JsonOptions);
        Assert.NotNull(receipt);
        Assert.Equal(started.StudentExamId, receipt.StudentExamId);
        Assert.Equal(StudentExamStatus.Graded, receipt.Status);
        Assert.False(receipt.IsReleased);
        Assert.Null(receipt.FinalScore);
        Assert.Null(receipt.TotalMarks);
        Assert.Null(receipt.Percentage);
        Assert.Empty(receipt.Answers);
        Assert.Equal(fixture.FixedUtcNow, receipt.SubmittedAt);
        Assert.Equal(exam.EndTime, receipt.ReleaseAt);

        fixture.PublishEndpointMock.Verify(
            p => p.Publish(
                It.Is<ExamFullyGradedEvent>(e => e.StudentExamId == started.StudentExamId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [SqlConnectedFact]
    public async Task AuthorizedStudent_RepeatStartWhileInProgress_ReturnsSameAttempt()
    {
        var (exam, _) = await fixture.SeedPublishedExamAsync(
            title: "EXM-01 Repeat Start",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-5),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(60),
            durationMinutes: 45,
            includeTrueFalseQuestion: false);

        using var client = fixture.CreateAuthorizedStudentClient();

        var firstResponse = await client.PostAsync($"/api/student/assessment/exams/{exam.ExamId}/start", content: null);
        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        var firstAttempt = await firstResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions);

        var secondResponse = await client.PostAsync($"/api/student/assessment/exams/{exam.ExamId}/start", content: null);
        Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);
        var secondAttempt = await secondResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions);

        Assert.NotNull(firstAttempt);
        Assert.NotNull(secondAttempt);
        Assert.Equal(firstAttempt.StudentExamId, secondAttempt.StudentExamId);
        Assert.Equal(firstAttempt.ExpiresAt, secondAttempt.ExpiresAt);
    }

    [SqlConnectedFact]
    public async Task AuthorizedStudent_StartNearExamEnd_CapsExpiresAtToExamEndTime()
    {
        var expectedEndTime = fixture.FixedUtcNow.AddMinutes(15);
        var (exam, _) = await fixture.SeedPublishedExamAsync(
            title: "EXM-01 Deadline Cap",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-30),
            endTimeUtc: expectedEndTime,
            durationMinutes: 60,
            includeTrueFalseQuestion: false);

        using var client = fixture.CreateAuthorizedStudentClient();

        var response = await client.PostAsync($"/api/student/assessment/exams/{exam.ExamId}/start", content: null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var attempt = await response.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions);
        Assert.NotNull(attempt);
        Assert.Equal(expectedEndTime, attempt.ExpiresAt);
        Assert.Equal(15 * 60, attempt.SecondsRemaining);
    }

    [SqlConnectedFact]
    public async Task OwningTeacher_GetStudentAnswerAttachment_ReturnsBytesWithNoStore_AndAnonymousGets401()
    {
        fixture.FileStorageMock.Reset();
        var (studentExamId, answerId, blobName) =
            await fixture.SeedLegacyStudentAnswerAttachmentAsync("legacy-answer-001.pdf");

        var expectedBytes = "synthetic-attachment-bytes"u8.ToArray();
        fixture.FileStorageMock
            .Setup(s => s.OpenReadAsync(blobName, "exam-answers", It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new MemoryStream(expectedBytes));

        var route = $"/api/teacher/assessment/student-exams/{studentExamId}/answers/{answerId}/attachment";

        using var teacherClient = fixture.CreateAuthorizedTeacherClient();
        var teacherResponse = await teacherClient.GetAsync(route);
        Assert.Equal(HttpStatusCode.OK, teacherResponse.StatusCode);
        Assert.True(teacherResponse.Headers.CacheControl?.NoStore);
        var actualBytes = await teacherResponse.Content.ReadAsByteArrayAsync();
        Assert.Equal(expectedBytes, actualBytes);

        using var anonymousClient = fixture.CreateAnonymousClient();
        var anonymousResponse = await anonymousClient.GetAsync(route);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
    }

    [SqlConnectedFact]
    public async Task AuthorizedStudent_ConcurrentStarts_ReturnSameAttemptId()
    {
        var (exam, _) = await fixture.SeedPublishedExamAsync(
            title: "EXM-01 Concurrent Start",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-5),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(60),
            durationMinutes: 45,
            includeTrueFalseQuestion: false);

        using var client1 = fixture.CreateAuthorizedStudentClient();
        using var client2 = fixture.CreateAuthorizedStudentClient();

        var responses = await Task.WhenAll(
            client1.PostAsync($"/api/student/assessment/exams/{exam.ExamId}/start", content: null),
            client2.PostAsync($"/api/student/assessment/exams/{exam.ExamId}/start", content: null));

        Assert.Equal(HttpStatusCode.OK, responses[0].StatusCode);
        Assert.Equal(HttpStatusCode.OK, responses[1].StatusCode);

        var attempt1 = await responses[0].Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions);
        var attempt2 = await responses[1].Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions);

        Assert.NotNull(attempt1);
        Assert.NotNull(attempt2);
        Assert.Equal(attempt1.StudentExamId, attempt2.StudentExamId);
    }
}
