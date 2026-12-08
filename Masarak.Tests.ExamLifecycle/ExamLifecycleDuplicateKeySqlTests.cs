using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Masarak.Application.DTOs;
using Masarak.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Masarak.Tests.ExamLifecycle;

public sealed class ExamLifecycleDuplicateKeySqlTests(ExamLifecycleFixture fixture) : IClassFixture<ExamLifecycleFixture>
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(30);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [SqlConnectedFact]
    public async Task SQL_DUP_01_StartExam_ReplayWithStalePreInsertRead_TriggersUniqueIndexAndReturnsOriginalAttempt()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, _) = await fixture.SeedPublishedExamAsync(
            title: "SQL_DUP_01 Exam",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(50),
            durationMinutes: 60);

        using var client = fixture.CreateAuthorizedStudentClient();

        using var firstResponse = await client.PostAsync(
            $"api/student/assessment/exams/{exam.ExamId}/start",
            content: null,
            ct);

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        var firstAttempt = await firstResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions, ct);
        Assert.NotNull(firstAttempt);

        using (fixture.ArmOneShotStaleStartRead())
        {
            using var replayResponse = await client.PostAsync(
                $"api/student/assessment/exams/{exam.ExamId}/start",
                content: null,
                ct);

            Assert.Equal(HttpStatusCode.OK, replayResponse.StatusCode);
            var replayedAttempt = await replayResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions, ct);
            Assert.NotNull(replayedAttempt);
            Assert.Equal(firstAttempt.StudentExamId, replayedAttempt.StudentExamId);
            Assert.Equal(firstAttempt.ExpiresAt, replayedAttempt.ExpiresAt);
        }

        Assert.Equal(1, fixture.StaleStartReadCount);
        Assert.Equal(1, fixture.ObservedUniqueKeyViolationCount);
        Assert.True(fixture.LastUniqueKeyViolationNumber is 2601 or 2627);
        Assert.NotNull(fixture.LastUniqueKeyViolationMessage);
        Assert.Contains("UX_student_exams_Exam_Student", fixture.LastUniqueKeyViolationMessage, StringComparison.OrdinalIgnoreCase);

        using var verifyScope = fixture.CreateServiceScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
        var rowCount = await db.StudentExams
            .CountAsync(se => se.ExamId == exam.ExamId && se.StudentId == fixture.SeededStudentId, ct);
        Assert.Equal(1, rowCount);
    }
}
