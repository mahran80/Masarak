using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Masarak.Application.DTOs;
using Masarak.Domain.Enums;
using Masarak.Domain.Events;
using Moq;

namespace Masarak.Tests.ExamLifecycle;

public sealed class ExamLifecycleIntegrationTests(ExamLifecycleFixture fixture) : IClassFixture<ExamLifecycleFixture>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [SqlConnectedFact]
    public async Task FullExamLifecycle_AutoGraded_PublishesEventAndReturnsCorrectScore()
    {
        fixture.PublishEndpointMock.Reset();
        fixture.TimeProvider.SetUtcNow(fixture.FixedUtcNow);

        try
        {
            var (exam, mcq) = await fixture.SeedPublishedExamAsync(
                title: "Math Midterm",
                startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
                endTimeUtc: fixture.FixedUtcNow.AddMinutes(60),
                durationMinutes: 60,
                includeTrueFalseQuestion: true);

            using var client = fixture.CreateAuthorizedStudentClient();

            // 1. Start attempt
            var startResponse = await client.PostAsync($"/api/student/assessment/exams/{exam.ExamId}/start", content: null);
            Assert.Equal(HttpStatusCode.OK, startResponse.StatusCode);

            var attempt = await startResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions);
            Assert.NotNull(attempt);
            Assert.Equal(2, attempt.Questions.Count());

            var tfQuestion = Assert.Single(attempt.Questions, q => q.Type == QuestionType.TrueFalse);

            // 2. Save answer to Q1 (MCQ, correct = "A", worth 10)
            using var q1Content = new MultipartFormDataContent();
            q1Content.Add(new StringContent(mcq.QuestionId.ToString()), "QuestionId");
            q1Content.Add(new StringContent("A"), "SelectedOptionId");
            q1Content.Add(new StringContent("0"), "ExpectedRevision");
            var q1Response = await client.PostAsync($"/api/student/assessment/student-exams/{attempt.StudentExamId}/answers", q1Content);
            Assert.Equal(HttpStatusCode.OK, q1Response.StatusCode);

            // 3. Save answer to Q2 (TrueFalse, incorrect = "False", worth 5)
            using var q2Content = new MultipartFormDataContent();
            q2Content.Add(new StringContent(tfQuestion.QuestionId.ToString()), "QuestionId");
            q2Content.Add(new StringContent("False"), "AnswerText");
            q2Content.Add(new StringContent("0"), "ExpectedRevision");
            var q2Response = await client.PostAsync($"/api/student/assessment/student-exams/{attempt.StudentExamId}/answers", q2Content);
            Assert.Equal(HttpStatusCode.OK, q2Response.StatusCode);

            // 4. Submit before scheduled end -> confidentiality enforced
            var submitResponse = await client.PostAsync($"/api/student/assessment/student-exams/{attempt.StudentExamId}/submit", content: null);
            Assert.Equal(HttpStatusCode.OK, submitResponse.StatusCode);

            var receipt = await submitResponse.Content.ReadFromJsonAsync<ExamResultDto>(JsonOptions);
            Assert.NotNull(receipt);
            Assert.False(receipt.IsReleased);
            Assert.Null(receipt.FinalScore);
            Assert.Null(receipt.TotalMarks);
            Assert.Null(receipt.Percentage);
            Assert.Empty(receipt.Answers);

            // 5. Advance TimeProvider to exact EndTime and GET result
            fixture.TimeProvider.SetUtcNow(exam.EndTime);

            var resultResponse = await client.GetAsync($"/api/student/assessment/student-exams/{attempt.StudentExamId}/result");
            Assert.Equal(HttpStatusCode.OK, resultResponse.StatusCode);

            var result = await resultResponse.Content.ReadFromJsonAsync<ExamResultDto>(JsonOptions);
            Assert.NotNull(result);
            Assert.True(result.IsReleased);
            Assert.Equal(10m, result.FinalScore);
            Assert.Equal(15m, result.TotalMarks);
            Assert.Equal(2, result.Answers.Count());

            // 6. Verify one logical event published
            fixture.PublishEndpointMock.Verify(
                p => p.Publish(
                    It.Is<ExamFullyGradedEvent>(e => e.StudentExamId == attempt.StudentExamId),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }
        finally
        {
            fixture.TimeProvider.SetUtcNow(fixture.FixedUtcNow);
        }
    }
}
