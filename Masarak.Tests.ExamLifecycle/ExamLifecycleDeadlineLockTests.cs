using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Masarak.Application.DTOs;
using Masarak.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Masarak.Tests.ExamLifecycle;

public sealed class ExamLifecycleDeadlineLockTests(ExamLifecycleFixture fixture) : IClassFixture<ExamLifecycleFixture>
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(30);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [SqlConnectedFact]
    public async Task SQL_DEADLINE_LOCK_01_SaveAnswer_DeniesAndLeavesNoAnswer_WhenDeadlineExpiresWhileWaitingForAttemptLock()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, mcq) = await fixture.SeedPublishedExamAsync(
            title: "SQL_DEADLINE_LOCK_01 Exam",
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

        DateTime persistedExpiresAt;
        using (var readScope = fixture.CreateServiceScope())
        {
            var db = readScope.ServiceProvider.GetRequiredService<Context>();
            persistedExpiresAt = await db.StudentExams
                .AsNoTracking()
                .Where(se => se.StudentExamId == attempt.StudentExamId)
                .Select(se => se.ExpiresAt)
                .SingleAsync(ct);
        }

        await using var lockConn = await fixture.OpenRunOwnedSqlConnectionAsync(disablePooling: true, ct);
        await using var lockTx = (SqlTransaction)await lockConn.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted, ct);
        var lockReleased = false;

        try
        {
            await AcquireAttemptGateAsync(lockConn, lockTx, attempt.StudentExamId, ct);

            using var lockObservationScope = fixture.ArmAttemptLockObservation(out var lockObserved);
            using var saveForm = BuildSaveAnswerMultipart(mcq.QuestionId, selectedOption: "A", expectedRevision: 0);

            var saveTask = client.PostAsync(
                $"api/student/assessment/student-exams/{attempt.StudentExamId}/answers",
                saveForm,
                ct);

            await lockObserved.WaitAsync(ct);

            var expiresAtUtc = new DateTimeOffset(DateTime.SpecifyKind(persistedExpiresAt, DateTimeKind.Utc), TimeSpan.Zero);
            fixture.TimeProvider.SetUtcNow(expiresAtUtc);

            await lockTx.RollbackAsync(ct);
            lockReleased = true;

            using var saveResponse = await saveTask;
            Assert.False(saveResponse.IsSuccessStatusCode);
            Assert.NotEqual(HttpStatusCode.ServiceUnavailable, saveResponse.StatusCode);
        }
        finally
        {
            if (!lockReleased)
            {
                await lockTx.RollbackAsync(CancellationToken.None);
            }
        }

        using (var verifyScope = fixture.CreateServiceScope())
        {
            var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
            var answerCount = await db.StudentAnswers
                .AsNoTracking()
                .CountAsync(a => a.StudentExamId == attempt.StudentExamId && a.QuestionId == mcq.QuestionId, ct);
            Assert.Equal(0, answerCount);
        }
    }

    private static MultipartFormDataContent BuildSaveAnswerMultipart(int questionId, string selectedOption, int expectedRevision)
    {
        var form = new MultipartFormDataContent();
        form.Add(new StringContent(questionId.ToString()), "QuestionId");
        form.Add(new StringContent(selectedOption), "SelectedOptionId");
        form.Add(new StringContent(expectedRevision.ToString()), "ExpectedRevision");
        return form;
    }

    private static async Task AcquireAttemptGateAsync(SqlConnection conn, SqlTransaction tx, int studentExamId, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "SELECT StudentExamId FROM dbo.[student_exams] WITH (UPDLOCK, ROWLOCK) WHERE StudentExamId = @studentExamId;";
        cmd.Parameters.AddWithValue("@studentExamId", studentExamId);
        await cmd.ExecuteScalarAsync(ct);
    }
}
