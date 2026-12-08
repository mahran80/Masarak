using System.Data.Common;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Masarak.API.Controllers;
using Masarak.API.Extensions;
using Masarak.Application.Interfaces;
using Masarak.Domain.Constants;
using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Infrastructure.Persistence;
using Masarak.Infrastructure.Persistence.Repositories;
using Masarak.Infrastructure.Services;
using MassTransit;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace Masarak.Tests.ExamLifecycle;

/// <summary>
/// Narrowly scoped HTTP + SQL Server fixture for EXM-01 connected acceptance tests.
/// Uses <see cref="Context.Database"/> <c>EnsureCreatedAsync</c> on a run-owned catalog
/// (<c>MasarakExm01_&lt;guid&gt;</c>); this is a contract lane and NOT migration parity coverage.
/// Authentication uses synthetic test-only claims via <see cref="TestAuthHandler"/> (JWT and real browser are not covered).
/// </summary>
public sealed class ExamLifecycleFixture : IAsyncLifetime
{
    public const string SqlConnectionEnvVar = "EXM_TEST_SQL_CONNECTION";
    internal const string TestSchemeName = "TestScheme";
    internal const string TestUserIdHeader = "X-Test-UserId";
    internal const string TestRoleHeader = "X-Test-Role";

    private static readonly Regex RunOwnedCatalogPattern =
        new("^MasarakExm01_[0-9a-f]{32}$", RegexOptions.Compiled);

    private static readonly HashSet<string> SystemDatabases =
        new(StringComparer.OrdinalIgnoreCase) { "master", "model", "msdb", "tempdb" };

    private readonly CommitFaultTransactionInterceptor _commitFaultInterceptor = new();
    private readonly AttemptLockObservationInterceptor _attemptLockInterceptor = new();
    private readonly StaleReadDuplicateKeyInterceptor _staleReadDuplicateKeyInterceptor = new();
    private readonly StaleReadSaveChangesInterceptor _staleReadSaveChangesInterceptor;
    private TestServer? _server;
    private string? _connectionString;
    private string? _databaseName;
    private string? _originalCatalog;

    public ExamLifecycleFixture()
    {
        _staleReadSaveChangesInterceptor = new StaleReadSaveChangesInterceptor(_staleReadDuplicateKeyInterceptor);
    }

    public bool IsConfigured { get; private set; }
    public DateTime FixedUtcNow { get; } = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);
    public FixedTimeProvider TimeProvider { get; private set; } = null!;
    public Mock<IPublishEndpoint> PublishEndpointMock { get; } = new();
    public Mock<IFileStorageService> FileStorageMock { get; } = new();
    public Mock<ISubscriptionAccessService> SubscriptionAccessMock { get; } = new();

    public int SeededStudentUserId { get; private set; }
    public int SeededStudentId { get; private set; }
    public int SeededTeacherUserId { get; private set; }
    public int SeededTeachingAssignmentId { get; private set; }

    public async Task InitializeAsync()
    {
        var rawConnection = Environment.GetEnvironmentVariable(SqlConnectionEnvVar);
        if (string.IsNullOrWhiteSpace(rawConnection))
        {
            IsConfigured = false;
            return;
        }

        var csb = new SqlConnectionStringBuilder(rawConnection);
        _originalCatalog = csb.InitialCatalog;
        _databaseName = $"MasarakExm01_{Guid.NewGuid():N}";
        VerifyRunOwnedCatalogName(_databaseName, _originalCatalog);

        csb.InitialCatalog = _databaseName;
        _connectionString = csb.ConnectionString;
        TimeProvider = new FixedTimeProvider(new DateTimeOffset(FixedUtcNow, TimeSpan.Zero));

        var webHostBuilder = new WebHostBuilder()
            .ConfigureServices(services =>
            {
                services.AddDbContext<Context>(options =>
                    options.UseSqlServer(_connectionString, sql =>
                        sql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null))
                        .AddInterceptors(_commitFaultInterceptor, _attemptLockInterceptor, _staleReadDuplicateKeyInterceptor, _staleReadSaveChangesInterceptor));

                services.AddScoped<IAssignmentRepository, AssignmentRepository>();
                services.AddScoped<IExamRepository, ExamRepository>();
                services.AddScoped<IStudentExamRepository, StudentExamRepository>();
                services.AddScoped<ISubmissionRepository, SubmissionRepository>();
                services.AddScoped<IStudentPerformanceRepository, StudentPerformanceRepository>();
                services.AddScoped<ITeachingAssignmentRepository, TeachingAssignmentRepository>();
                services.AddScoped<IStudentClassRepository, StudentClassRepository>();
                services.AddScoped<IParentStudentLinkRepository, ParentStudentLinkRepository>();

                services.AddSingleton(PublishEndpointMock.Object);
                services.AddSingleton(FileStorageMock.Object);
                services.AddSingleton(SubscriptionAccessMock.Object);
                services.AddSingleton<TimeProvider>(TimeProvider);
                services.AddScoped<IAssessmentService, AssessmentService>();

                services.AddAuthentication(TestSchemeName)
                    .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestSchemeName, _ => { });
                services.AddAuthorizationPolicies();

                services.AddControllers()
                    .AddApplicationPart(typeof(StudentAssessmentController).Assembly)
                    .AddJsonOptions(options =>
                        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
            })
            .Configure(app =>
            {
                app.UseMiddleware<GlobalExceptionMiddleware>();
                app.UseRouting();
                app.UseAuthentication();
                app.UseAuthorization();
                app.UseEndpoints(endpoints => endpoints.MapControllers());
            });

        _server = new TestServer(webHostBuilder);

        using var scope = _server.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Context>();

        VerifyRunOwnedCatalogName(_databaseName, _originalCatalog);
        await db.Database.EnsureCreatedAsync();

        var connectedDatabase = db.Database.GetDbConnection().Database;
        if (!string.Equals(connectedDatabase, _databaseName, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Connected database '{connectedDatabase}' does not match expected run-owned catalog '{_databaseName}'.");
        }

        await SeedBaseDataAsync(db);
        IsConfigured = true;
    }

    public async Task DisposeAsync()
    {
        _server?.Dispose();
        _server = null;

        if (!IsConfigured || string.IsNullOrWhiteSpace(_connectionString) || string.IsNullOrWhiteSpace(_databaseName))
        {
            return;
        }

        VerifyRunOwnedCatalogName(_databaseName, _originalCatalog);
        SqlConnection.ClearAllPools();

        var options = new DbContextOptionsBuilder<Context>()
            .UseSqlServer(_connectionString)
            .Options;

        await using var db = new Context(options);
        await db.Database.EnsureDeletedAsync();
    }

    public HttpClient CreateAuthorizedStudentClient()
    {
        if (_server == null)
            throw new InvalidOperationException("TestServer is not initialized.");

        var client = _server.CreateClient();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        client.DefaultRequestHeaders.Add(TestUserIdHeader, SeededStudentUserId.ToString());
        client.DefaultRequestHeaders.Add(TestRoleHeader, AppRoles.Student);
        return client;
    }

    public HttpClient CreateAuthorizedTeacherClient()
    {
        if (_server == null)
            throw new InvalidOperationException("TestServer is not initialized.");

        var client = _server.CreateClient();
        client.DefaultRequestHeaders.Add(TestUserIdHeader, SeededTeacherUserId.ToString());
        client.DefaultRequestHeaders.Add(TestRoleHeader, AppRoles.Teacher);
        return client;
    }

    public HttpClient CreateAnonymousClient()
    {
        if (_server == null)
            throw new InvalidOperationException("TestServer is not initialized.");

        return _server.CreateClient();
    }

    public int CommitFaultFiredCount => _commitFaultInterceptor.FiredCount;

    public IDisposable ArmOneShotPreCommitFault()
        => _commitFaultInterceptor.ArmOneShot(CommitFaultMode.BeforeCommit);

    public IDisposable ArmOneShotPostCommitFault()
        => _commitFaultInterceptor.ArmOneShot(CommitFaultMode.AfterCommit);

    public IDisposable ArmOneShotPostCommitFault(Func<CancellationToken, Task>? onBeforeThrow)
        => _commitFaultInterceptor.ArmOneShot(CommitFaultMode.AfterCommit, onBeforeThrow);

    public void ResetCommitFault()
        => _commitFaultInterceptor.Reset();

    internal string? RunOwnedConnectionString => _connectionString;

    public IServiceScope CreateServiceScope()
    {
        if (_server == null)
            throw new InvalidOperationException("TestServer is not initialized.");

        return _server.Services.CreateScope();
    }

    public async Task<SqlConnection> OpenRunOwnedSqlConnectionAsync(
        bool disablePooling = false,
        CancellationToken ct = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(_connectionString) || string.IsNullOrWhiteSpace(_databaseName))
            throw new InvalidOperationException("Fixture SQL connection is not configured.");

        VerifyRunOwnedCatalogName(_databaseName, _originalCatalog);

        var csb = new SqlConnectionStringBuilder(_connectionString);
        VerifyRunOwnedCatalogName(csb.InitialCatalog, _originalCatalog);
        if (disablePooling)
        {
            csb.Pooling = false;
        }

        var connection = new SqlConnection(csb.ConnectionString);
        await connection.OpenAsync(ct);

        if (!string.Equals(connection.Database, _databaseName, StringComparison.Ordinal))
        {
            await connection.DisposeAsync();
            throw new InvalidOperationException(
                $"Connected database '{connection.Database}' does not match expected run-owned catalog '{_databaseName}'.");
        }

        return connection;
    }

    public async Task<(int StudentExamId, int AnswerId, string BlobName)> SeedLegacyStudentAnswerAttachmentAsync(string blobName)
    {
        if (_server == null)
            throw new InvalidOperationException("TestServer is not initialized.");

        var (exam, mcq) = await SeedPublishedExamAsync(
            title: "EXM-01 Teacher Attachment",
            startTimeUtc: FixedUtcNow.AddMinutes(-20),
            endTimeUtc: FixedUtcNow.AddMinutes(40),
            durationMinutes: 60,
            includeTrueFalseQuestion: false);

        using var scope = _server.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Context>();

        var studentExam = new StudentExam
        {
            ExamId = exam.ExamId,
            StudentId = SeededStudentId,
            StartedAt = FixedUtcNow.AddMinutes(-10),
            ExpiresAt = FixedUtcNow.AddMinutes(50),
            SubmittedAt = FixedUtcNow,
            Status = StudentExamStatus.Submitted
        };
        db.StudentExams.Add(studentExam);
        await db.SaveChangesAsync();

        var answer = new StudentAnswer
        {
            StudentExamId = studentExam.StudentExamId,
            QuestionId = mcq.QuestionId,
            FileBlobName = blobName
        };
        db.StudentAnswers.Add(answer);
        await db.SaveChangesAsync();

        return (studentExam.StudentExamId, answer.AnswerId, blobName);
    }

    public async Task<(Exam Exam, Question PrimaryMcqQuestion)> SeedPublishedExamAsync(
        string title,
        DateTime startTimeUtc,
        DateTime endTimeUtc,
        int durationMinutes,
        bool includeTrueFalseQuestion = true)
    {
        if (_server == null)
            throw new InvalidOperationException("TestServer is not initialized.");

        using var scope = _server.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Context>();

        var exam = Exam.Create(
            SeededTeachingAssignmentId,
            lessonId: null,
            title: title,
            instructions: "Answer all questions.",
            startTime: startTimeUtc,
            endTime: endTimeUtc,
            durationMinutes: durationMinutes);

        var mcq = new Question
        {
            Type = QuestionType.MCQ,
            QuestionText = "What is 2 + 2?",
            Marks = 10m,
            Difficulty = DifficultyLevel.Easy,
            OrderNum = 1,
            CorrectAns = "A"
        };
        mcq.Options.Add(new QuestionOption { Label = 'A', Text = "4" });
        mcq.Options.Add(new QuestionOption { Label = 'B', Text = "5" });
        exam.Questions.Add(mcq);

        if (includeTrueFalseQuestion)
        {
            exam.Questions.Add(new Question
            {
                Type = QuestionType.TrueFalse,
                QuestionText = "The sky is blue.",
                Marks = 5m,
                Difficulty = DifficultyLevel.Easy,
                OrderNum = 2,
                CorrectAns = "True"
            });
        }

        exam.Publish();
        db.Exams.Add(exam);
        await db.SaveChangesAsync();

        return (exam, mcq);
    }

    private async Task SeedBaseDataAsync(Context db)
    {
        const int academicYear = 2026;

        var studentRole = new Role { Name = AppRoles.Student };
        var teacherRole = new Role { Name = AppRoles.Teacher };
        db.Roles.AddRange(studentRole, teacherRole);
        await db.SaveChangesAsync();

        var studentUser = new User
        {
            RoleId = studentRole.RoleId,
            FullName = "Exm Student",
            Email = $"student.{Guid.NewGuid():N}@masarak.test",
            PasswordHash = "synthetic-test-hash",
            IsActive = true,
            EmailConfirmed = true,
            CreatedAt = FixedUtcNow
        };
        var teacherUser = new User
        {
            RoleId = teacherRole.RoleId,
            FullName = "Exm Teacher",
            Email = $"teacher.{Guid.NewGuid():N}@masarak.test",
            PasswordHash = "synthetic-test-hash",
            IsActive = true,
            EmailConfirmed = true,
            CreatedAt = FixedUtcNow
        };
        db.Users.AddRange(studentUser, teacherUser);
        await db.SaveChangesAsync();

        var grade = Grade.Create("Grade 10", null, GradeStage.Secondary, order: 10);
        var category = new SubjectCategory { Name = "Mathematics", IsActive = true };
        db.Grades.Add(grade);
        db.SubjectCategories.Add(category);
        await db.SaveChangesAsync();

        var subject = Subject.Create(grade.GradeId, category.SubjectCategoryId, "Mathematics", null, "MATH-G10-EXM");
        var @class = Class.Create(grade.GradeId, "10A", maxCapacity: 30, academicYear);
        db.Subjects.Add(subject);
        db.Classes.Add(@class);
        await db.SaveChangesAsync();

        var teacher = new Teacher
        {
            UserId = teacherUser.UserId,
            Specialization = "Mathematics",
            HiringDate = FixedUtcNow.AddYears(-1)
        };
        var student = new Student
        {
            UserId = studentUser.UserId,
            GradeId = grade.GradeId,
            EnrollmentDate = FixedUtcNow.AddMonths(-2),
            AcademicStatus = "Active"
        };
        db.Teachers.Add(teacher);
        db.Students.Add(student);
        await db.SaveChangesAsync();

        var enrollment = StudentClass.Enroll(student.StudentId, @class.ClassId, academicYear, EnrollmentType.FullClass);
        var teachingAssignment = TeachingAssignment.Create(teacher.TeacherId, @class.ClassId, subject.SubjectId, academicYear);
        db.StudentClasses.Add(enrollment);
        db.TeachingAssignments.Add(teachingAssignment);

        var plan = new Plan
        {
            Name = "Exm Full Curriculum",
            Type = PlanType.FullCurriculum,
            PriceMonthly = 100m,
            Currency = "USD",
            DurationDays = 30,
            IsActive = true
        };
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var subscription = new Subscription
        {
            UserId = studentUser.UserId,
            PlanId = plan.PlanId,
            Status = SubscriptionStatus.Active,
            StartDate = FixedUtcNow.AddDays(-5),
            EndDate = FixedUtcNow.AddDays(25),
            ActivationMethod = ActivationMethod.AdminManual,
            BillingCycle = "Monthly",
            CreatedAt = FixedUtcNow.AddDays(-5)
        };
        db.Subscriptions.Add(subscription);
        await db.SaveChangesAsync();

        SeededStudentUserId = studentUser.UserId;
        SeededStudentId = student.StudentId;
        SeededTeacherUserId = teacherUser.UserId;
        SeededTeachingAssignmentId = teachingAssignment.AssignmentId;
    }

    private static void VerifyRunOwnedCatalogName(string? catalogName, string? originalCatalog)
    {
        if (string.IsNullOrWhiteSpace(catalogName) ||
            !RunOwnedCatalogPattern.IsMatch(catalogName) ||
            SystemDatabases.Contains(catalogName) ||
            (!string.IsNullOrWhiteSpace(originalCatalog) &&
             string.Equals(catalogName, originalCatalog, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                $"Refusing to create or delete non-run-owned SQL catalog '{catalogName}'.");
        }
    }

    public sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        private DateTimeOffset _utcNow = utcNow;

        public override DateTimeOffset GetUtcNow() => _utcNow;

        public void SetUtcNow(DateTimeOffset utcNow) => _utcNow = utcNow;

        public void SetUtcNow(DateTime utcNow) =>
            _utcNow = new DateTimeOffset(DateTime.SpecifyKind(utcNow, DateTimeKind.Utc), TimeSpan.Zero);
    }

    internal sealed class TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue(TestUserIdHeader, out var userIdValues) ||
                string.IsNullOrWhiteSpace(userIdValues.FirstOrDefault()))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var userId = userIdValues.First()!;
            var role = Request.Headers.TryGetValue(TestRoleHeader, out var roleValues) &&
                       !string.IsNullOrWhiteSpace(roleValues.FirstOrDefault())
                ? roleValues.First()!
                : AppRoles.Student;

            var claims = new[]
            {
                new Claim("userid", userId),
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, TestSchemeName);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, TestSchemeName);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }

    public IDisposable ArmAttemptLockObservation(out Task observed)
    {
        return _attemptLockInterceptor.ArmOneShot(out observed);
    }

    public IDisposable ArmOneShotStaleStartRead()
        => _staleReadDuplicateKeyInterceptor.ArmOneShot();

    public int StaleStartReadCount => _staleReadDuplicateKeyInterceptor.StaleReadCount;
    public int ObservedUniqueKeyViolationCount => _staleReadDuplicateKeyInterceptor.UniqueKeyViolationCount;
    public int? LastUniqueKeyViolationNumber => _staleReadDuplicateKeyInterceptor.LastViolationNumber;
    public string? LastUniqueKeyViolationMessage => _staleReadDuplicateKeyInterceptor.LastViolationMessage;

    private enum CommitFaultMode
    {
        None = 0,
        BeforeCommit = 1,
        AfterCommit = 2
    }

    private sealed class CommitFaultTransactionInterceptor : DbTransactionInterceptor
    {
        private int _armedMode = (int)CommitFaultMode.None;
        private int _firedCount;
        private Func<CancellationToken, Task>? _postCommitCallback;

        public int FiredCount => Volatile.Read(ref _firedCount);

        public IDisposable ArmOneShot(CommitFaultMode mode, Func<CancellationToken, Task>? postCommitCallback = null)
        {
            Volatile.Write(ref _firedCount, 0);
            Volatile.Write(ref _postCommitCallback, postCommitCallback);
            Interlocked.Exchange(ref _armedMode, (int)mode);
            return new FaultArmScope(this);
        }

        public void Reset()
        {
            Interlocked.Exchange(ref _armedMode, (int)CommitFaultMode.None);
            Volatile.Write(ref _postCommitCallback, null);
            Volatile.Write(ref _firedCount, 0);
        }

        public override ValueTask<InterceptionResult> TransactionCommittingAsync(
            DbTransaction transaction,
            TransactionEventData eventData,
            InterceptionResult result,
            CancellationToken cancellationToken = default)
        {
            if (Interlocked.CompareExchange(
                    ref _armedMode,
                    (int)CommitFaultMode.None,
                    (int)CommitFaultMode.BeforeCommit) == (int)CommitFaultMode.BeforeCommit)
            {
                Interlocked.Increment(ref _firedCount);
                throw new TimeoutException("Synthetic one-shot pre-commit fault.");
            }

            return base.TransactionCommittingAsync(transaction, eventData, result, cancellationToken);
        }

        public override async Task TransactionCommittedAsync(
            DbTransaction transaction,
            TransactionEndEventData eventData,
            CancellationToken cancellationToken = default)
        {
            if (Interlocked.CompareExchange(
                    ref _armedMode,
                    (int)CommitFaultMode.None,
                    (int)CommitFaultMode.AfterCommit) == (int)CommitFaultMode.AfterCommit)
            {
                var callback = Interlocked.Exchange(ref _postCommitCallback, null);
                if (callback != null)
                {
                    await callback(cancellationToken);
                }

                Interlocked.Increment(ref _firedCount);
                throw new TimeoutException("Synthetic one-shot post-commit fault.");
            }

            await base.TransactionCommittedAsync(transaction, eventData, cancellationToken);
        }

        private sealed class FaultArmScope(CommitFaultTransactionInterceptor owner) : IDisposable
        {
            private int _disposed;

            public void Dispose()
            {
                if (Interlocked.Exchange(ref _disposed, 1) == 0)
                {
                    owner.Reset();
                }
            }
        }
    }

    private sealed class AttemptLockObservationInterceptor : DbCommandInterceptor
    {
        private int _armed;
        private TaskCompletionSource? _tcs;

        public IDisposable ArmOneShot(out Task observed)
        {
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            Volatile.Write(ref _tcs, tcs);
            Interlocked.Exchange(ref _armed, 1);
            observed = tcs.Task;
            return new ArmScope(this);
        }

        public void Reset()
        {
            Interlocked.Exchange(ref _armed, 0);
            Volatile.Write(ref _tcs, null);
        }

        public override InterceptionResult<DbDataReader> ReaderExecuting(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<DbDataReader> result)
        {
            TryObserve(command);
            return base.ReaderExecuting(command, eventData, result);
        }

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<DbDataReader> result,
            CancellationToken cancellationToken = default)
        {
            TryObserve(command);
            return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
        }

        private void TryObserve(DbCommand command)
        {
            var sql = command.CommandText;
            if (string.IsNullOrEmpty(sql) ||
                !sql.Contains("SELECT", StringComparison.OrdinalIgnoreCase) ||
                !sql.Contains("UPDLOCK", StringComparison.OrdinalIgnoreCase) ||
                !sql.Contains("student_exams", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (Interlocked.CompareExchange(ref _armed, 0, 1) == 1)
            {
                Volatile.Read(ref _tcs)?.TrySetResult();
            }
        }

        private sealed class ArmScope(AttemptLockObservationInterceptor owner) : IDisposable
        {
            private int _disposed;

            public void Dispose()
            {
                if (Interlocked.Exchange(ref _disposed, 1) == 0)
                {
                    owner.Reset();
                }
            }
        }
    }

    private sealed class StaleReadDuplicateKeyInterceptor : DbCommandInterceptor
    {
        private int _armed;
        private int _observingFailures;
        private int _staleReadCount;
        private int _uniqueKeyViolationCount;
        private int _lastViolationNumber;
        private string? _lastViolationMessage;

        public int StaleReadCount => Volatile.Read(ref _staleReadCount);
        public int UniqueKeyViolationCount => Volatile.Read(ref _uniqueKeyViolationCount);
        public int? LastViolationNumber => Volatile.Read(ref _lastViolationNumber) is var n && n == 0 ? null : n;
        public string? LastViolationMessage => Volatile.Read(ref _lastViolationMessage);

        public IDisposable ArmOneShot()
        {
            Volatile.Write(ref _staleReadCount, 0);
            Volatile.Write(ref _uniqueKeyViolationCount, 0);
            Volatile.Write(ref _lastViolationNumber, 0);
            Volatile.Write(ref _lastViolationMessage, null);
            Interlocked.Exchange(ref _observingFailures, 1);
            Interlocked.Exchange(ref _armed, 1);
            return new ArmScope(this);
        }

        public void Reset()
        {
            Interlocked.Exchange(ref _armed, 0);
            Interlocked.Exchange(ref _observingFailures, 0);
        }

        public override InterceptionResult<DbDataReader> ReaderExecuting(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<DbDataReader> result)
        {
            TryConsumeStaleRead(command);
            return base.ReaderExecuting(command, eventData, result);
        }

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<DbDataReader> result,
            CancellationToken cancellationToken = default)
        {
            TryConsumeStaleRead(command);
            return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
        }

        private void TryConsumeStaleRead(DbCommand command)
        {
            if (Volatile.Read(ref _armed) == 0)
            {
                return;
            }

            var sql = command.CommandText;
            if (string.IsNullOrEmpty(sql) ||
                !sql.Contains("SELECT", StringComparison.OrdinalIgnoreCase) ||
                !sql.Contains("[student_exams]", StringComparison.OrdinalIgnoreCase) ||
                !sql.Contains("[student_answers]", StringComparison.OrdinalIgnoreCase) ||
                !sql.Contains("[StudentId]", StringComparison.OrdinalIgnoreCase) ||
                !sql.Contains("[ExamId]", StringComparison.OrdinalIgnoreCase) ||
                sql.Contains("UPDLOCK", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var topIndex = sql.IndexOf("TOP(1)", StringComparison.OrdinalIgnoreCase);
            var topLength = 6;
            if (topIndex < 0)
            {
                topIndex = sql.IndexOf("TOP (1)", StringComparison.OrdinalIgnoreCase);
                topLength = 7;
            }

            if (topIndex < 0)
            {
                return;
            }

            if (Interlocked.CompareExchange(ref _armed, 0, 1) == 1)
            {
                command.CommandText = string.Concat(
                    sql.AsSpan(0, topIndex),
                    "TOP(0)",
                    sql.AsSpan(topIndex + topLength));
                Interlocked.Increment(ref _staleReadCount);
            }
        }

        internal void ObserveFailure(Exception exception)
        {
            if (Volatile.Read(ref _observingFailures) == 0)
            {
                return;
            }

            for (var current = exception; current != null; current = current.InnerException)
            {
                if (current is SqlException sqlEx &&
                    sqlEx.Number is 2601 or 2627 &&
                    sqlEx.Message.Contains("UX_student_exams_Exam_Student", StringComparison.OrdinalIgnoreCase))
                {
                    Interlocked.Increment(ref _uniqueKeyViolationCount);
                    Volatile.Write(ref _lastViolationNumber, sqlEx.Number);
                    Volatile.Write(ref _lastViolationMessage, sqlEx.Message);
                    return;
                }
            }
        }

        private sealed class ArmScope(StaleReadDuplicateKeyInterceptor owner) : IDisposable
        {
            private int _disposed;

            public void Dispose()
            {
                if (Interlocked.Exchange(ref _disposed, 1) == 0)
                {
                    owner.Reset();
                }
            }
        }
    }

    private sealed class StaleReadSaveChangesInterceptor(StaleReadDuplicateKeyInterceptor owner) : SaveChangesInterceptor
    {
        public override void SaveChangesFailed(DbContextErrorEventData eventData)
        {
            owner.ObserveFailure(eventData.Exception);
            base.SaveChangesFailed(eventData);
        }

        public override Task SaveChangesFailedAsync(
            DbContextErrorEventData eventData,
            CancellationToken cancellationToken = default)
        {
            owner.ObserveFailure(eventData.Exception);
            return base.SaveChangesFailedAsync(eventData, cancellationToken);
        }
    }
}
