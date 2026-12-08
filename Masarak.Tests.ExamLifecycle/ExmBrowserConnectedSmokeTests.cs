using System.Diagnostics;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Masarak.API.Controllers;
using Masarak.API.Extensions;
using Masarak.Application.Interfaces;
using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Infrastructure.Persistence;
using Masarak.Infrastructure.Services;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;

namespace Masarak.Tests.ExamLifecycle;

public sealed class ExmBrowserConnectedSmokeTests : IClassFixture<ExamLifecycleFixture>
{
    public const string BrowserDistEnvVar = "EXM_BROWSER_DIST";
    private const string OpenExamTitle = "EXM-Connected-Open-Exam";
    private const string DisallowedExamTitle = "EXM-Connected-Disallowed-Exam";
    private const string GradingEntryExamTitle = "EXM-Connected-Grading-Entry-Exam";

    private readonly ExamLifecycleFixture _fixture;

    public ExmBrowserConnectedSmokeTests(ExamLifecycleFixture fixture)
    {
        _fixture = fixture;
    }

    [BrowserConnectedFact]
    public async Task Student_Login_And_Exam_List_Start_Smoke()
    {
        var browserDist = Environment.GetEnvironmentVariable(BrowserDistEnvVar);
        if (string.IsNullOrWhiteSpace(browserDist))
        {
            throw new InvalidOperationException($"Environment variable '{BrowserDistEnvVar}' must be set to a built frontend dist directory.");
        }

        var fullBrowserDist = Path.GetFullPath(browserDist);
        var indexHtmlPath = Path.Combine(fullBrowserDist, "index.html");
        if (!Directory.Exists(fullBrowserDist) || !File.Exists(indexHtmlPath))
        {
            throw new DirectoryNotFoundException($"Frontend dist directory '{fullBrowserDist}' must exist and contain 'index.html'.");
        }

        if (!_fixture.IsConfigured)
        {
            throw new InvalidOperationException($"Environment variable '{ExamLifecycleFixture.SqlConnectionEnvVar}' must be set.");
        }

        var connectionString = _fixture.RunOwnedConnectionString
            ?? throw new InvalidOperationException("Run-owned SQL connection string is not available.");

        var ephemeralJwtKey = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
            + Convert.ToBase64String(Guid.NewGuid().ToByteArray());

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = connectionString,
                ["JwtSettings:SecretKey"] = ephemeralJwtKey,
                ["JwtSettings:Issuer"] = "Masarak.ConnectedSmoke",
                ["JwtSettings:Audience"] = "Masarak.ConnectedSmoke.Client",
                ["JwtSettings:ExpiryMinutes"] = "60",
                ["JwtSettings:RefreshTokenExpiryDays"] = "1"
            })
            .Build();

        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            EnvironmentName = "Development"
        });

        builder.WebHost.UseKestrel(options =>
        {
            options.Listen(IPAddress.Loopback, 0);
        });

        builder.Services.AddDbContext<Context>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null)));

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddSignalR();
        builder.Services.AddMemoryCache();
        builder.Services.AddApplicationServices(config);
        builder.Services.AddSingleton<TimeProvider>(_fixture.TimeProvider);
        builder.Services.AddMassTransit(bus => bus.UsingInMemory((_, _) => { }));

        builder.Services.AddJwtAuthentication(config);
        builder.Services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            options.RequireHttpsMetadata = false;
        });
        builder.Services.AddAuthorizationPolicies();

        builder.Services.AddControllers()
            .AddApplicationPart(typeof(AuthController).Assembly)
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        await using var app = builder.Build();

        app.UseMiddleware<GlobalExceptionMiddleware>();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.MapHub<Masarak.API.Hubs.NotificationHub>("/hubs/notifications");

        var fileProvider = new PhysicalFileProvider(fullBrowserDist);

        app.UseDefaultFiles(new DefaultFilesOptions
        {
            FileProvider = fileProvider
        });
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = fileProvider
        });

        app.MapFallback(async context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }

            context.Response.ContentType = "text/html; charset=utf-8";
            await context.Response.SendFileAsync(Path.Combine(fullBrowserDist, "index.html"));
        });

        await app.StartAsync();

        var addresses = app.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()?.Addresses;
        var baseUrl = addresses?.FirstOrDefault()
            ?? throw new InvalidOperationException("Kestrel failed to bind a loopback address.");

        var studentPassword = $"Exm!{Guid.NewGuid():N}";
        var teacherPassword = $"Exm!{Guid.NewGuid():N}";
        var foreignTeacherPassword = $"Exm!{Guid.NewGuid():N}";
        string studentEmail;
        string teacherEmail;
        string foreignTeacherEmail;
        int disallowedExamId;
        int gradingAttempt1Id;
        int gradingAttempt2Id;
        const string gradingStudent1Name = "Grading Entry Student One";
        const string gradingStudent2Name = "Grading Entry Student Two";
        const string gradingAnswer1Text = "Grading entry answer alpha";
        const string gradingAnswer2Text = "Grading entry answer beta";

        var (teacherStudentExamId, teacherAnswerId, _) =
            await _fixture.SeedLegacyStudentAnswerAttachmentAsync("exm-browser-manual.pdf");

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<Context>();
            var passwordService = scope.ServiceProvider.GetRequiredService<IPasswordService>();

            var studentUser = await db.Users.FirstAsync(u => u.UserId == _fixture.SeededStudentUserId);
            studentUser.PasswordHash = passwordService.HashPassword(studentPassword);
            studentEmail = studentUser.Email;

            var teacherUser = await db.Users.FirstAsync(u => u.UserId == _fixture.SeededTeacherUserId);
            teacherUser.PasswordHash = passwordService.HashPassword(teacherPassword);
            teacherEmail = teacherUser.Email;

            var manualAnswer = await db.StudentAnswers
                .Include(a => a.Question)
                .SingleAsync(a => a.AnswerId == teacherAnswerId);
            manualAnswer.Question.Type = QuestionType.Essay;

            var seededTa = await db.TeachingAssignments
                .Include(ta => ta.Subject)
                .SingleAsync(ta => ta.AssignmentId == _fixture.SeededTeachingAssignmentId);

            var studentClass = await db.StudentClasses
                .Include(sc => sc.StudentClassSubjects)
                .SingleAsync(sc => sc.StudentId == _fixture.SeededStudentId && sc.AcademicYear == seededTa.AcademicYear);
            studentClass.EnrollmentType = EnrollmentType.PerSubject;
            if (!studentClass.StudentClassSubjects.Any(scs => scs.SubjectId == seededTa.SubjectId))
            {
                studentClass.StudentClassSubjects.Add(new StudentClassSubject
                {
                    StudentClassId = studentClass.StudentClassId,
                    SubjectId = seededTa.SubjectId
                });
            }

            var activeSubscription = await db.Subscriptions
                .Include(s => s.Plan)
                .Include(s => s.SubscriptionSubjects)
                .FirstAsync(s => s.UserId == _fixture.SeededStudentUserId && s.Status == SubscriptionStatus.Active);
            activeSubscription.Plan.Type = PlanType.PerSubject;
            if (!activeSubscription.SubscriptionSubjects.Any(ss => ss.SubjectId == seededTa.SubjectId))
            {
                activeSubscription.SubscriptionSubjects.Add(new SubscriptionSubject
                {
                    SubscriptionId = activeSubscription.SubscriptionId,
                    SubjectId = seededTa.SubjectId
                });
            }

            var disallowedSubject = Subject.Create(
                seededTa.Subject.GradeId,
                seededTa.Subject.SubjectCategoryId,
                "Physics",
                null,
                $"PHYS-G10-{Guid.NewGuid():N}"[..16]);
            db.Subjects.Add(disallowedSubject);
            await db.SaveChangesAsync();

            var disallowedTa = TeachingAssignment.Create(
                seededTa.TeacherId,
                seededTa.ClassId,
                disallowedSubject.SubjectId,
                seededTa.AcademicYear);
            db.TeachingAssignments.Add(disallowedTa);
            await db.SaveChangesAsync();

            var disallowedExam = Exam.Create(
                disallowedTa.AssignmentId,
                lessonId: null,
                title: DisallowedExamTitle,
                instructions: "Answer all questions.",
                startTime: _fixture.FixedUtcNow.AddMinutes(-15),
                endTime: _fixture.FixedUtcNow.AddMinutes(45),
                durationMinutes: 60);

            var disallowedMcq = new Question
            {
                Type = QuestionType.MCQ,
                QuestionText = "What is 3 + 3?",
                Marks = 10m,
                Difficulty = DifficultyLevel.Easy,
                OrderNum = 1,
                CorrectAns = "A"
            };
            disallowedMcq.Options.Add(new QuestionOption { Label = 'A', Text = "6" });
            disallowedMcq.Options.Add(new QuestionOption { Label = 'B', Text = "7" });
            disallowedExam.Questions.Add(disallowedMcq);
            disallowedExam.Publish();

            db.Exams.Add(disallowedExam);
            await db.SaveChangesAsync();
            disallowedExamId = disallowedExam.ExamId;

            // Seed separate read-only grading-entry exam with two pending Essay attempts and a foreign teacher
            var studentRole = await db.Roles.SingleAsync(r => r.Name == Masarak.Domain.Constants.AppRoles.Student);
            var teacherRole = await db.Roles.SingleAsync(r => r.Name == Masarak.Domain.Constants.AppRoles.Teacher);

            var foreignTeacherUser = new User
            {
                RoleId = teacherRole.RoleId,
                FullName = "Foreign Grading Teacher",
                Email = $"foreign.teacher.{Guid.NewGuid():N}@masarak.test",
                PasswordHash = passwordService.HashPassword(foreignTeacherPassword),
                IsActive = true,
                EmailConfirmed = true,
                CreatedAt = _fixture.FixedUtcNow
            };
            var gradingStudentUser1 = new User
            {
                RoleId = studentRole.RoleId,
                FullName = gradingStudent1Name,
                Email = $"grading.student1.{Guid.NewGuid():N}@masarak.test",
                PasswordHash = passwordService.HashPassword($"Exm!{Guid.NewGuid():N}"),
                IsActive = true,
                EmailConfirmed = true,
                CreatedAt = _fixture.FixedUtcNow
            };
            var gradingStudentUser2 = new User
            {
                RoleId = studentRole.RoleId,
                FullName = gradingStudent2Name,
                Email = $"grading.student2.{Guid.NewGuid():N}@masarak.test",
                PasswordHash = passwordService.HashPassword($"Exm!{Guid.NewGuid():N}"),
                IsActive = true,
                EmailConfirmed = true,
                CreatedAt = _fixture.FixedUtcNow
            };
            db.Users.AddRange(foreignTeacherUser, gradingStudentUser1, gradingStudentUser2);
            await db.SaveChangesAsync();
            foreignTeacherEmail = foreignTeacherUser.Email;

            var foreignTeacher = new Teacher
            {
                UserId = foreignTeacherUser.UserId,
                Specialization = "History",
                HiringDate = _fixture.FixedUtcNow.AddYears(-1)
            };
            var gradingStudent1 = new Student
            {
                UserId = gradingStudentUser1.UserId,
                GradeId = seededTa.Subject.GradeId,
                EnrollmentDate = _fixture.FixedUtcNow.AddMonths(-2),
                AcademicStatus = "Active"
            };
            var gradingStudent2 = new Student
            {
                UserId = gradingStudentUser2.UserId,
                GradeId = seededTa.Subject.GradeId,
                EnrollmentDate = _fixture.FixedUtcNow.AddMonths(-2),
                AcademicStatus = "Active"
            };
            db.Teachers.Add(foreignTeacher);
            db.Students.AddRange(gradingStudent1, gradingStudent2);
            await db.SaveChangesAsync();

            var gradingEntryExam = Exam.Create(
                seededTa.AssignmentId,
                lessonId: null,
                title: GradingEntryExamTitle,
                instructions: "Answer the essay question.",
                startTime: _fixture.FixedUtcNow.AddMinutes(-30),
                endTime: _fixture.FixedUtcNow.AddMinutes(30),
                durationMinutes: 60);

            var gradingEssayQuestion = new Question
            {
                Type = QuestionType.Essay,
                QuestionText = "Explain the grading entry workflow.",
                Marks = 10m,
                Difficulty = DifficultyLevel.Medium,
                OrderNum = 1
            };
            gradingEntryExam.Questions.Add(gradingEssayQuestion);
            gradingEntryExam.Publish();
            db.Exams.Add(gradingEntryExam);
            await db.SaveChangesAsync();

            var attempt1 = new StudentExam
            {
                ExamId = gradingEntryExam.ExamId,
                StudentId = gradingStudent1.StudentId,
                StartedAt = _fixture.FixedUtcNow.AddMinutes(-20),
                SubmittedAt = _fixture.FixedUtcNow.AddMinutes(-5),
                Status = StudentExamStatus.Submitted,
                HasPendingManualGrading = true
            };
            var attempt2 = new StudentExam
            {
                ExamId = gradingEntryExam.ExamId,
                StudentId = gradingStudent2.StudentId,
                StartedAt = _fixture.FixedUtcNow.AddMinutes(-18),
                SubmittedAt = _fixture.FixedUtcNow.AddMinutes(-3),
                Status = StudentExamStatus.Submitted,
                HasPendingManualGrading = true
            };
            db.StudentExams.AddRange(attempt1, attempt2);
            await db.SaveChangesAsync();

            gradingAttempt1Id = attempt1.StudentExamId;
            gradingAttempt2Id = attempt2.StudentExamId;

            db.StudentAnswers.AddRange(
                new StudentAnswer
                {
                    StudentExamId = gradingAttempt1Id,
                    QuestionId = gradingEssayQuestion.QuestionId,
                    AnswerText = gradingAnswer1Text
                },
                new StudentAnswer
                {
                    StudentExamId = gradingAttempt2Id,
                    QuestionId = gradingEssayQuestion.QuestionId,
                    AnswerText = gradingAnswer2Text
                });
            await db.SaveChangesAsync();
        }

        await _fixture.SeedPublishedExamAsync(
            title: OpenExamTitle,
            startTimeUtc: _fixture.FixedUtcNow.AddMinutes(-15),
            endTimeUtc: _fixture.FixedUtcNow.AddMinutes(45),
            durationMinutes: 60,
            includeTrueFalseQuestion: true);

        using (var openExamScope = app.Services.CreateScope())
        {
            var openExamDb = openExamScope.ServiceProvider.GetRequiredService<Context>();
            var openExam = await openExamDb.Exams
                .Include(e => e.Questions)
                .SingleAsync(e => e.Title == OpenExamTitle);
            var secondQuestion = openExam.Questions
                .OrderBy(q => q.OrderNum)
                .Skip(1)
                .Single();
            secondQuestion.Type = QuestionType.FillInBlank;
            secondQuestion.QuestionText = "Complete the blank: Water freezes at ____ degrees Celsius.";
            secondQuestion.CorrectAns = "0";
            await openExamDb.SaveChangesAsync();
        }

        int wrongTargetExamId;
        using (var wrongTargetScope = app.Services.CreateScope())
        {
            var wrongTargetDb = wrongTargetScope.ServiceProvider.GetRequiredService<Context>();
            Exam wrongTargetExam;
            do
            {
                wrongTargetExam = Exam.Create(
                    _fixture.SeededTeachingAssignmentId,
                    null,
                    "EXM-Connected-Wrong-Target",
                    null,
                    _fixture.FixedUtcNow,
                    _fixture.FixedUtcNow.AddMinutes(30),
                    30);
                wrongTargetDb.Exams.Add(wrongTargetExam);
                await wrongTargetDb.SaveChangesAsync();
            } while (wrongTargetExam.ExamId <= gradingAttempt2Id + 1);

            wrongTargetExamId = wrongTargetExam.ExamId;
            Assert.True(wrongTargetExamId > gradingAttempt2Id + 1);
            Assert.False(await wrongTargetDb.StudentExams.AnyAsync(se => se.StudentExamId == wrongTargetExamId));
        }

        var frontendRoot = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..", "MasarkFront", "MasarkFront-main"));

        var playwrightCli = Path.Combine(frontendRoot, "node_modules", "@playwright", "test", "cli.js");
        if (!File.Exists(playwrightCli))
        {
            throw new FileNotFoundException($"Playwright CLI not found at '{playwrightCli}'.");
        }

        var psi = new ProcessStartInfo
        {
            FileName = "node",
            Arguments = $"\"{playwrightCli}\" test -c playwright.connected.config.ts",
            WorkingDirectory = frontendRoot,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        psi.Environment["EXM_BROWSER_BASE_URL"] = baseUrl;
        psi.Environment["EXM_STUDENT_EMAIL"] = studentEmail;
        psi.Environment["EXM_STUDENT_PASSWORD"] = studentPassword;
        psi.Environment["EXM_OPEN_EXAM_TITLE"] = OpenExamTitle;
        psi.Environment["EXM_DISALLOWED_EXAM_TITLE"] = DisallowedExamTitle;
        psi.Environment["EXM_DISALLOWED_EXAM_ID"] = disallowedExamId.ToString();
        psi.Environment["EXM_TEACHER_EMAIL"] = teacherEmail;
        psi.Environment["EXM_TEACHER_PASSWORD"] = teacherPassword;
        psi.Environment["EXM_TEACHER_STUDENT_EXAM_ID"] = teacherStudentExamId.ToString();
        psi.Environment["EXM_TEACHER_ANSWER_ID"] = teacherAnswerId.ToString();
        psi.Environment["EXM_GRD_ENTRY_EXAM_TITLE"] = GradingEntryExamTitle;
        psi.Environment["EXM_GRD_ENTRY_ATTEMPT1_ID"] = gradingAttempt1Id.ToString();
        psi.Environment["EXM_GRD_ENTRY_STUDENT1_NAME"] = gradingStudent1Name;
        psi.Environment["EXM_GRD_ENTRY_ANSWER1_TEXT"] = gradingAnswer1Text;
        psi.Environment["EXM_GRD_ENTRY_ATTEMPT2_ID"] = gradingAttempt2Id.ToString();
        psi.Environment["EXM_GRD_ENTRY_STUDENT2_NAME"] = gradingStudent2Name;
        psi.Environment["EXM_GRD_ENTRY_ANSWER2_TEXT"] = gradingAnswer2Text;
        psi.Environment["EXM_GRD_ENTRY_FOREIGN_TEACHER_EMAIL"] = foreignTeacherEmail;
        psi.Environment["EXM_GRD_ENTRY_FOREIGN_TEACHER_PASSWORD"] = foreignTeacherPassword;
        psi.Environment["EXM_GRD_ENTRY_WRONG_ATTEMPT_ID"] = wrongTargetExamId.ToString();

        if (Environment.GetEnvironmentVariable("EXM_BROWSER_REVIEW_DIR") is { Length: > 0 } reviewDirectory)
        {
            await WaitForBrowserReviewAsync(reviewDirectory, psi.Environment);
            return;
        }

        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException("Failed to start Node Playwright process.");

        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(180));
        try
        {
            await process.WaitForExitAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }

            throw;
        }

        var stdout = await stdoutTask;
        var stderr = await stderrTask;

        Assert.True(
            process.ExitCode == 0,
            $"Playwright connected smoke failed with exit code {process.ExitCode}.{Environment.NewLine}STDOUT:{Environment.NewLine}{stdout}{Environment.NewLine}STDERR:{Environment.NewLine}{stderr}");

        using (var verifyScope = app.Services.CreateScope())
        {
            var verifyDb = verifyScope.ServiceProvider.GetRequiredService<Context>();
            var attempts = await verifyDb.StudentExams
                .Include(se => se.StudentAnswers)
                .Where(se => se.StudentExamId == gradingAttempt1Id || se.StudentExamId == gradingAttempt2Id)
                .ToListAsync();

            Assert.Equal(2, attempts.Count);
            foreach (var attempt in attempts)
            {
                Assert.True(attempt.HasPendingManualGrading);
                Assert.Null(attempt.TotalScore);
                var answer = Assert.Single(attempt.StudentAnswers);
                Assert.Null(answer.MarksAwarded);
                var expectedText = attempt.StudentExamId == gradingAttempt1Id ? gradingAnswer1Text : gradingAnswer2Text;
                Assert.Equal(expectedText, answer.AnswerText);
            }
        }
    }

    private static async Task WaitForBrowserReviewAsync(
        string reviewDirectory,
        IDictionary<string, string?> environment)
    {
        var directory = Path.GetFullPath(reviewDirectory);
        var ready = Path.Combine(directory, "fixture.json");
        var finished = Path.Combine(directory, "finished");
        string[] fixtureKeys =
        [
            "EXM_BROWSER_BASE_URL", "EXM_STUDENT_EMAIL", "EXM_STUDENT_PASSWORD",
            "EXM_OPEN_EXAM_TITLE", "EXM_DISALLOWED_EXAM_TITLE", "EXM_DISALLOWED_EXAM_ID",
            "EXM_TEACHER_EMAIL", "EXM_TEACHER_PASSWORD", "EXM_TEACHER_STUDENT_EXAM_ID", "EXM_TEACHER_ANSWER_ID",
            "EXM_GRD_ENTRY_ATTEMPT1_ID", "EXM_GRD_ENTRY_ATTEMPT2_ID", "EXM_GRD_ENTRY_WRONG_ATTEMPT_ID",
            "EXM_GRD_ENTRY_FOREIGN_TEACHER_EMAIL", "EXM_GRD_ENTRY_FOREIGN_TEACHER_PASSWORD"
        ];
        var fixture = fixtureKeys.ToDictionary(key => key, key => environment[key]);

        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(12));
        try
        {
            await File.WriteAllTextAsync(ready, JsonSerializer.Serialize(fixture), timeout.Token);
            while (!File.Exists(finished))
                await Task.Delay(TimeSpan.FromSeconds(1), timeout.Token);
        }
        finally
        {
            File.Delete(ready);
        }
    }
}

internal sealed class BrowserConnectedFactAttribute : FactAttribute
{
    public BrowserConnectedFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(ExmBrowserConnectedSmokeTests.BrowserDistEnvVar))
            || string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(ExamLifecycleFixture.SqlConnectionEnvVar)))
        {
            Skip = $"Set {ExmBrowserConnectedSmokeTests.BrowserDistEnvVar} and {ExamLifecycleFixture.SqlConnectionEnvVar} to run browser-connected smoke tests.";
        }
    }
}
