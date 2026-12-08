using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Masarak.Application.DTOs;
using Masarak.Application.Exceptions;
using Masarak.Application.Interfaces;
using Masarak.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Masarak.Tests.ExamLifecycle;

public sealed class ExamLifecycleSqlTests(ExamLifecycleFixture fixture) : IClassFixture<ExamLifecycleFixture>
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(30);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [SqlConnectedFact]
    public async Task SQL_LOCK_01_StartExam_Returns503WithRetryAfter_WhenExamGateHeld_ThenSucceedsOnceReleased()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, _) = await fixture.SeedPublishedExamAsync(
            title: "SQL_LOCK_01 Exam",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(50),
            durationMinutes: 60);

        using var client = fixture.CreateAuthorizedStudentClient();

        await using var lockConn = await fixture.OpenRunOwnedSqlConnectionAsync(disablePooling: true, ct);
        await using var lockTx = (SqlTransaction)await lockConn.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted, ct);

        try
        {
            await AcquireExamGateAsync(lockConn, lockTx, exam.ExamId, ct);

            using var blockedResponse = await client.PostAsync(
                $"api/student/assessment/exams/{exam.ExamId}/start",
                content: null,
                ct);

            Assert.Equal(HttpStatusCode.ServiceUnavailable, blockedResponse.StatusCode);
            Assert.True(blockedResponse.Headers.RetryAfter != null ||
                        blockedResponse.Headers.Contains("Retry-After"));
        }
        finally
        {
            await lockTx.RollbackAsync(CancellationToken.None);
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
        var attempt = await retryResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions, ct);
        Assert.NotNull(attempt);

        using (var verifyScope = fixture.CreateServiceScope())
        {
            var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
            var countAfterRetry = await db.StudentExams
                .CountAsync(se => se.ExamId == exam.ExamId && se.StudentId == fixture.SeededStudentId, ct);
            Assert.Equal(1, countAfterRetry);
        }
    }

    [SqlConnectedFact]
    public async Task SQL_LOCK_02_SaveAnswer_Returns503AndLeavesAnswerUnchanged_WhenAttemptGateHeld_ThenSavesOnceReleased()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, mcq) = await fixture.SeedPublishedExamAsync(
            title: "SQL_LOCK_02 Exam",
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

        await using var lockConn = await fixture.OpenRunOwnedSqlConnectionAsync(disablePooling: true, ct);
        await using var lockTx = (SqlTransaction)await lockConn.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted, ct);

        try
        {
            await AcquireAttemptGateAsync(lockConn, lockTx, attempt.StudentExamId, ct);

            using var blockedForm = BuildSaveAnswerMultipart(mcq.QuestionId, selectedOption: "A", expectedRevision: 0);
            using var blockedResponse = await client.PostAsync(
                $"api/student/assessment/student-exams/{attempt.StudentExamId}/answers",
                blockedForm,
                ct);

            Assert.Equal(HttpStatusCode.ServiceUnavailable, blockedResponse.StatusCode);
            Assert.Equal(TimeSpan.FromSeconds(2), blockedResponse.Headers.RetryAfter?.Delta);
        }
        finally
        {
            await lockTx.RollbackAsync(CancellationToken.None);
        }

        using (var verifyScope = fixture.CreateServiceScope())
        {
            var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
            var savedBeforeRetry = await db.StudentAnswers
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.StudentExamId == attempt.StudentExamId && a.QuestionId == mcq.QuestionId, ct);
            Assert.Null(savedBeforeRetry);
        }

        using var retryForm = BuildSaveAnswerMultipart(mcq.QuestionId, selectedOption: "A", expectedRevision: 0);
        using var retryResponse = await client.PostAsync(
            $"api/student/assessment/student-exams/{attempt.StudentExamId}/answers",
            retryForm,
            ct);

        Assert.Equal(HttpStatusCode.OK, retryResponse.StatusCode);

        using (var verifyScope = fixture.CreateServiceScope())
        {
            var db = verifyScope.ServiceProvider.GetRequiredService<Context>();
            var savedAfterRetry = await db.StudentAnswers
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.StudentExamId == attempt.StudentExamId && a.QuestionId == mcq.QuestionId, ct);
            Assert.NotNull(savedAfterRetry);
            Assert.Equal(1L, savedAfterRetry.Revision);
            Assert.Equal("A", savedAfterRetry.SelectedOptionId);
        }
    }

    [SqlConnectedFact]
    public async Task SQL_POOL_01_SuccessfulServiceCall_RestoresLockTimeout_OnSameOpenConnection()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, _) = await fixture.SeedPublishedExamAsync(
            title: "SQL_POOL_01 Exam",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(50),
            durationMinutes: 60);

        using var scope = fixture.CreateServiceScope();
        var db = scope.ServiceProvider.GetRequiredService<Context>();
        var assessmentService = scope.ServiceProvider.GetRequiredService<IAssessmentService>();

        await db.Database.OpenConnectionAsync(ct);
        try
        {
            var sqlConn = (SqlConnection)db.Database.GetDbConnection();
            var originalTimeout = await ReadLockTimeoutAsync(sqlConn, ct);

            await using (var setCmd = sqlConn.CreateCommand())
            {
                setCmd.CommandText = "SET LOCK_TIMEOUT 1234;";
                await setCmd.ExecuteNonQueryAsync(ct);
            }

            var modifiedTimeout = await ReadLockTimeoutAsync(sqlConn, ct);
            Assert.Equal(1234, modifiedTimeout);

            var attempt = await assessmentService.StartExamAttemptAsync(
                fixture.SeededStudentUserId,
                exam.ExamId,
                ct);
            Assert.NotNull(attempt);

            var restoredTimeout = await ReadLockTimeoutAsync(sqlConn, ct);
            Assert.Equal(modifiedTimeout, restoredTimeout);

            await using (var restoreCmd = sqlConn.CreateCommand())
            {
                restoreCmd.CommandText = $"SET LOCK_TIMEOUT {originalTimeout};";
                await restoreCmd.ExecuteNonQueryAsync(ct);
            }
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }

    [SqlConnectedFact]
    public async Task SQL_POOL_02_RetryableFailure_RestoresLockTimeout_OnSameOpenConnection()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, _) = await fixture.SeedPublishedExamAsync(
            title: "SQL_POOL_02 Exam",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(50),
            durationMinutes: 60);

        using var scope = fixture.CreateServiceScope();
        var db = scope.ServiceProvider.GetRequiredService<Context>();
        var assessmentService = scope.ServiceProvider.GetRequiredService<IAssessmentService>();

        await db.Database.OpenConnectionAsync(ct);
        try
        {
            var sqlConn = (SqlConnection)db.Database.GetDbConnection();
            var originalTimeout = await ReadLockTimeoutAsync(sqlConn, ct);

            try
            {
                await SetLockTimeoutAsync(sqlConn, 1234, ct);

                var modifiedTimeout = await ReadLockTimeoutAsync(sqlConn, ct);
                Assert.Equal(1234, modifiedTimeout);

                await using var lockConn = await fixture.OpenRunOwnedSqlConnectionAsync(disablePooling: true, ct);
                await using var lockTx = (SqlTransaction)await lockConn.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted, ct);
                try
                {
                    await AcquireExamGateAsync(lockConn, lockTx, exam.ExamId, ct);

                    await Assert.ThrowsAsync<RetryableAssessmentException>(() =>
                        assessmentService.StartExamAttemptAsync(
                            fixture.SeededStudentUserId,
                            exam.ExamId,
                            ct));

                    var restoredTimeout = await ReadLockTimeoutAsync(sqlConn, ct);
                    Assert.Equal(1234, restoredTimeout);
                }
                finally
                {
                    await lockTx.RollbackAsync(CancellationToken.None);
                }
            }
            finally
            {
                await SetLockTimeoutAsync(sqlConn, originalTimeout, CancellationToken.None);
            }
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }

    [SqlConnectedFact]
    public async Task SQL_POOL_03_SaveAnswer_CancellationWhileWaitingForAttemptLock_RestoresCallerLockTimeoutAndLeavesNoAnswer()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var (exam, mcq) = await fixture.SeedPublishedExamAsync(
            title: "SQL_POOL_03 Exam",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(50),
            durationMinutes: 60);

        using var scope = fixture.CreateServiceScope();
        var db = scope.ServiceProvider.GetRequiredService<Context>();
        var assessmentService = scope.ServiceProvider.GetRequiredService<IAssessmentService>();

        var attempt = await assessmentService.StartExamAttemptAsync(
            fixture.SeededStudentUserId,
            exam.ExamId,
            ct);

        await db.Database.OpenConnectionAsync(ct);
        try
        {
            var sqlConn = (SqlConnection)db.Database.GetDbConnection();
            var originalTimeout = await ReadLockTimeoutAsync(sqlConn, ct);

            try
            {
                await SetLockTimeoutAsync(sqlConn, 1234, ct);

                var modifiedTimeout = await ReadLockTimeoutAsync(sqlConn, ct);
                Assert.Equal(1234, modifiedTimeout);

                await using var lockConn = await fixture.OpenRunOwnedSqlConnectionAsync(disablePooling: true, ct);
                await using var lockTx = (SqlTransaction)await lockConn.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted, ct);
                try
                {
                    await AcquireAttemptGateAsync(lockConn, lockTx, attempt.StudentExamId, ct);

                    using var lockObservationScope = fixture.ArmAttemptLockObservation(out var lockObserved);
                    using var cancelCts = CancellationTokenSource.CreateLinkedTokenSource(ct);

                    var saveTask = assessmentService.SaveAnswerAsync(
                        fixture.SeededStudentUserId,
                        attempt.StudentExamId,
                        new SaveAnswerRequest
                        {
                            QuestionId = mcq.QuestionId,
                            SelectedOptionId = "A",
                            ExpectedRevision = "0"
                        },
                        fileStream: null,
                        fileName: null,
                        contentType: null,
                        cancelCts.Token);

                    await lockObserved.WaitAsync(ct);
                    cancelCts.Cancel();

                    await Assert.ThrowsAnyAsync<OperationCanceledException>(() => saveTask);

                    var restoredTimeout = await ReadLockTimeoutAsync(sqlConn, ct);
                    Assert.Equal(1234, restoredTimeout);
                }
                finally
                {
                    await lockTx.RollbackAsync(CancellationToken.None);
                }
            }
            finally
            {
                await SetLockTimeoutAsync(sqlConn, originalTimeout, CancellationToken.None);
            }
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }

        using var verifyScope = fixture.CreateServiceScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<Context>();
        var persistedCount = await verifyDb.StudentAnswers
            .AsNoTracking()
            .CountAsync(a => a.StudentExamId == attempt.StudentExamId && a.QuestionId == mcq.QuestionId, ct);
        Assert.Equal(0, persistedCount);
    }

    private static MultipartFormDataContent BuildSaveAnswerMultipart(int questionId, string selectedOption, int expectedRevision)
    {
        var form = new MultipartFormDataContent();
        form.Add(new StringContent(questionId.ToString()), "QuestionId");
        form.Add(new StringContent(selectedOption), "SelectedOptionId");
        form.Add(new StringContent(expectedRevision.ToString()), "ExpectedRevision");
        return form;
    }

    private static async Task AcquireExamGateAsync(SqlConnection conn, SqlTransaction tx, int examId, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "SELECT ExamId FROM dbo.[exams] WITH (UPDLOCK, ROWLOCK) WHERE ExamId = @examId;";
        cmd.Parameters.AddWithValue("@examId", examId);
        await cmd.ExecuteScalarAsync(ct);
    }

    private static async Task AcquireAttemptGateAsync(SqlConnection conn, SqlTransaction tx, int studentExamId, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "SELECT StudentExamId FROM dbo.[student_exams] WITH (UPDLOCK, ROWLOCK) WHERE StudentExamId = @studentExamId;";
        cmd.Parameters.AddWithValue("@studentExamId", studentExamId);
        await cmd.ExecuteScalarAsync(ct);
    }

    private static async Task<int> ReadLockTimeoutAsync(SqlConnection conn, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT @@LOCK_TIMEOUT;";
        var result = await cmd.ExecuteScalarAsync(ct);
        return Convert.ToInt32(result);
    }

    private static async Task SetLockTimeoutAsync(SqlConnection conn, int timeoutMs, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SET LOCK_TIMEOUT {timeoutMs};";
        await cmd.ExecuteNonQueryAsync(ct);
    }
}
