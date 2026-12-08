using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Masarak.Application.Interfaces;
using Masarak.Domain.Constants;
using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Infrastructure.Persistence;
using Masarak.Infrastructure.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Moq;

namespace Masarak.Tests.HybridEnrollment
{
    public class HybridEnrollmentFixture : IDisposable
    {
        public Context Db { get; }
        public Mock<IStripeService> MockStripeService { get; }
        public Mock<ISubscriptionAccessService> MockAccessService { get; }
        public Mock<ILogger<HybridEnrollmentService>> MockLogger { get; }
        public HybridEnrollmentService HybridService { get; }

        public int CurrentYear => DateTime.UtcNow.Year;

        public HybridEnrollmentFixture()
        {
            var options = new DbContextOptionsBuilder<Context>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            Db = new Context(options);
            MockStripeService = new Mock<IStripeService>();
            MockAccessService = new Mock<ISubscriptionAccessService>();
            MockLogger = new Mock<ILogger<HybridEnrollmentService>>();

            HybridService = new HybridEnrollmentService(
                Db,
                MockStripeService.Object,
                MockAccessService.Object,
                MockLogger.Object);

            SeedData();
        }

        private void SeedData()
        {
            // Roles
            var studentRole = new Role { RoleId = 1, Name = AppRoles.Student };
            var parentRole = new Role { RoleId = 2, Name = AppRoles.Parent };
            var adminRole = new Role { RoleId = 3, Name = AppRoles.Admin };
            var teacherRole = new Role { RoleId = 4, Name = AppRoles.Teacher };
            Db.Roles.AddRange(studentRole, parentRole, adminRole, teacherRole);

            // Grade
            var grade10 = new Grade { GradeId = 1, Name = "Grade 10", Stage = GradeStage.Secondary, Order = 1 };
            Db.Grades.Add(grade10);

            // Category
            var cat = new SubjectCategory { SubjectCategoryId = 1, Name = "General" };
            Db.SubjectCategories.Add(cat);

            // Subjects
            var math = new Subject { SubjectId = 1, GradeId = 1, SubjectCategoryId = 1, Name = "Mathematics", NameAr = "رياضيات", Code = "MATH-10", IsActive = true };
            var physics = new Subject { SubjectId = 2, GradeId = 1, SubjectCategoryId = 1, Name = "Physics", NameAr = "فيزياء", Code = "PHYS-10", IsActive = true };
            var chemistry = new Subject { SubjectId = 3, GradeId = 1, SubjectCategoryId = 1, Name = "Chemistry", NameAr = "كيمياء", Code = "CHEM-10", IsActive = true };
            Db.Subjects.AddRange(math, physics, chemistry);

            // Plans
            var hybridPlan = new Plan
            {
                PlanId = 1,
                Name = "Hybrid Per Subject",
                Type = PlanType.PerSubject,
                PriceMonthly = 200m,
                Currency = "EGP",
                DurationDays = 30,
                MaxSubjects = 2,
                IsActive = true
            };
            Db.Plans.Add(hybridPlan);

            // Users
            var teacherUser1 = new User { UserId = 10, RoleId = 4, FullName = "Teacher Math", Email = "t1@masarak.com", PasswordHash = "hash" };
            var teacherUser2 = new User { UserId = 11, RoleId = 4, FullName = "Teacher Science", Email = "t2@masarak.com", PasswordHash = "hash" };
            var studentUser1 = new User { UserId = 100, RoleId = 1, FullName = "Student One", Email = "s1@masarak.com", PasswordHash = "hash" };
            var studentUser2 = new User { UserId = 101, RoleId = 1, FullName = "Student Two", Email = "s2@masarak.com", PasswordHash = "hash" };
            var parentUser1 = new User { UserId = 200, RoleId = 2, FullName = "Parent Linked", Email = "p1@masarak.com", PasswordHash = "hash" };
            var parentUser2 = new User { UserId = 201, RoleId = 2, FullName = "Parent Unlinked", Email = "p2@masarak.com", PasswordHash = "hash" };
            var adminUser = new User { UserId = 300, RoleId = 3, FullName = "Admin User", Email = "admin@masarak.com", PasswordHash = "hash" };
            Db.Users.AddRange(teacherUser1, teacherUser2, studentUser1, studentUser2, parentUser1, parentUser2, adminUser);

            // Teacher profiles
            var teacher1 = new Teacher { TeacherId = 1, UserId = 10 };
            var teacher2 = new Teacher { TeacherId = 2, UserId = 11 };
            Db.Teachers.AddRange(teacher1, teacher2);

            // Student profiles
            var student1 = new Student { StudentId = 1, UserId = 100, GradeId = 1, AcademicStatus = "Active" };
            var student2 = new Student { StudentId = 2, UserId = 101, GradeId = 1, AcademicStatus = "Active" };
            Db.Students.AddRange(student1, student2);

            // Parent profiles
            var parent1 = new Parent { ParentId = 1, UserId = 200 };
            var parent2 = new Parent { ParentId = 2, UserId = 201 };
            Db.Parents.AddRange(parent1, parent2);

            // ParentStudentLinks: parentUser1 is linked to studentUser1
            var link = new ParentStudentLink
            {
                ParentStudentLinkId = 1,
                ParentUserId = 200,
                StudentUserId = 100,
                LinkedAt = DateTime.UtcNow
            };
            Db.ParentStudentLinks.Add(link);

            // Classes:
            // Class 1 (10-A): Cap = 2, covers Math & Physics
            var classA = new Class
            {
                ClassId = 1,
                GradeId = 1,
                Name = "10-A",
                MaxCapacity = 2,
                AcademicYear = CurrentYear,
                IsActive = true
            };
            // Class 2 (10-B): Cap = 1, covers Math & Chemistry
            var classB = new Class
            {
                ClassId = 2,
                GradeId = 1,
                Name = "10-B",
                MaxCapacity = 1,
                AcademicYear = CurrentYear,
                IsActive = true
            };
            Db.Classes.AddRange(classA, classB);

            // Teaching assignments
            var ta1 = new TeachingAssignment { AssignmentId = 1, ClassId = 1, TeacherId = 1, SubjectId = 1, AcademicYear = CurrentYear, IsActive = true }; // Math in 10-A
            var ta2 = new TeachingAssignment { AssignmentId = 2, ClassId = 1, TeacherId = 2, SubjectId = 2, AcademicYear = CurrentYear, IsActive = true }; // Physics in 10-A
            var ta3 = new TeachingAssignment { AssignmentId = 3, ClassId = 2, TeacherId = 1, SubjectId = 1, AcademicYear = CurrentYear, IsActive = true }; // Math in 10-B
            var ta4 = new TeachingAssignment { AssignmentId = 4, ClassId = 2, TeacherId = 2, SubjectId = 3, AcademicYear = CurrentYear, IsActive = true }; // Chemistry in 10-B
            Db.TeachingAssignments.AddRange(ta1, ta2, ta3, ta4);

            Db.SaveChanges();
        }

        public SessionService CreateSessionService()
        {
            var sessionRepo = new Masarak.Infrastructure.Persistence.Repositories.SessionRepository(Db);
            var taRepo = new Masarak.Infrastructure.Persistence.Repositories.TeachingAssignmentRepository(Db);
            var studentClassRepo = new Masarak.Infrastructure.Persistence.Repositories.StudentClassRepository(Db);
            var conflictChecker = new Masarak.Domain.Services.ScheduleConflictChecker();
            return new SessionService(sessionRepo, taRepo, studentClassRepo, conflictChecker, Db);
        }

        public static string TestSqlServerConnectionString(string dbName, int? connectTimeoutSeconds = null)
        {
            if (string.IsNullOrWhiteSpace(dbName))
            {
                throw new ArgumentException("Database name must be provided.", nameof(dbName));
            }

            var baseConnectionString = Environment.GetEnvironmentVariable("ENR_TEST_SQL_CONNECTION");
            var builder = string.IsNullOrWhiteSpace(baseConnectionString)
                ? new SqlConnectionStringBuilder
                {
                    DataSource = @".\SQLEXPRESS",
                    IntegratedSecurity = true,
                    TrustServerCertificate = true,
                    ConnectTimeout = 15
                }
                : new SqlConnectionStringBuilder(baseConnectionString);

            builder.InitialCatalog = dbName;
            if (connectTimeoutSeconds.HasValue)
            {
                builder.ConnectTimeout = connectTimeoutSeconds.Value;
            }

            return builder.ConnectionString;
        }

        public static async Task<(Context Context, string DbName, Func<Task> Cleanup)> CreateIsolatedSqlServerDatabaseAsync()
        {
            var dbName = "Masarak_Test_ENR01_" + Guid.NewGuid().ToString("N").Substring(0, 8);
            if (!dbName.StartsWith("Masarak_Test_ENR01_", StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"Refusing to create non-run-owned catalog '{dbName}'.");
            }

            var masterCs = TestSqlServerConnectionString("master", connectTimeoutSeconds: 5);

            await using (var masterConn = new SqlConnection(masterCs))
            {
                await masterConn.OpenAsync();
                await using var cmd = masterConn.CreateCommand();
                cmd.CommandText = $"CREATE DATABASE [{dbName}]";
                await cmd.ExecuteNonQueryAsync();
            }

            Context? ctx = null;
            Func<Task> cleanup = async () =>
            {
                if (!dbName.StartsWith("Masarak_Test_ENR01_", StringComparison.Ordinal))
                {
                    return;
                }

                try
                {
                    ctx?.Dispose();
                    await using var masterConn = new SqlConnection(masterCs);
                    await masterConn.OpenAsync();
                    await using var cmd = masterConn.CreateCommand();
                    cmd.CommandText = $"IF DB_ID(N'{dbName}') IS NOT NULL BEGIN ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{dbName}]; END";
                    await cmd.ExecuteNonQueryAsync();
                }
                catch { }
            };

            try
            {
                var connStr = TestSqlServerConnectionString(dbName, connectTimeoutSeconds: 15);
                var options = new DbContextOptionsBuilder<Context>()
                    .UseSqlServer(connStr)
                    .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
                    .Options;

                ctx = new Context(options);
                await ctx.Database.MigrateAsync();
            }
            catch
            {
                await cleanup();
                throw;
            }

            return (ctx, dbName, cleanup);
        }

        public static async Task SeedSqlServerFixturesAsync(Context db, int currentYear)
        {
            await db.Database.ExecuteSqlRawAsync(@"
IF NOT EXISTS (SELECT 1 FROM roles WHERE RoleId = 1)
BEGIN
    SET IDENTITY_INSERT roles ON;
    INSERT INTO roles (RoleId, Name) VALUES (1, 'Student'), (2, 'Parent'), (3, 'Admin'), (4, 'Teacher');
    SET IDENTITY_INSERT roles OFF;
END;

IF NOT EXISTS (SELECT 1 FROM grades WHERE GradeId = 1)
BEGIN
    SET IDENTITY_INSERT grades ON;
    INSERT INTO grades (GradeId, Name, Stage, [Order]) VALUES (1, 'Grade 10', 3, 1);
    SET IDENTITY_INSERT grades OFF;
END;

IF NOT EXISTS (SELECT 1 FROM subject_categories WHERE SubjectCategoryId = 1)
BEGIN
    SET IDENTITY_INSERT subject_categories ON;
    INSERT INTO subject_categories (SubjectCategoryId, Name, IsActive) VALUES (1, 'General', 1);
    SET IDENTITY_INSERT subject_categories OFF;
END;

IF NOT EXISTS (SELECT 1 FROM subjects WHERE SubjectId = 1)
BEGIN
    SET IDENTITY_INSERT subjects ON;
    INSERT INTO subjects (SubjectId, GradeId, SubjectCategoryId, Name, NameAr, Code, IsActive) 
    VALUES (1, 1, 1, 'Mathematics', N'رياضيات', 'MATH-10', 1),
           (2, 1, 1, 'Physics', N'فيزياء', 'PHYS-10', 1),
           (3, 1, 1, 'Chemistry', N'كيمياء', 'CHEM-10', 1);
    SET IDENTITY_INSERT subjects OFF;
END;

IF NOT EXISTS (SELECT 1 FROM plans WHERE PlanId = 1)
BEGIN
    SET IDENTITY_INSERT plans ON;
    INSERT INTO plans (PlanId, Name, Type, PriceMonthly, Currency, DurationDays, MaxSubjects, IsActive, HasLiveClass)
    VALUES (1, 'Hybrid Per Subject', 3, 200, 'EGP', 30, 2, 1, 1);
    SET IDENTITY_INSERT plans OFF;
END;

IF NOT EXISTS (SELECT 1 FROM users WHERE UserId = 10)
BEGIN
    SET IDENTITY_INSERT users ON;
    INSERT INTO users (UserId, RoleId, FullName, Email, PasswordHash, CreatedAt)
    VALUES (10, 4, 'Teacher Math', 't1@masarak.com', 'hash', GETUTCDATE()),
           (11, 4, 'Teacher Science', 't2@masarak.com', 'hash', GETUTCDATE()),
           (100, 1, 'Student One', 's1@masarak.com', 'hash', GETUTCDATE()),
           (101, 1, 'Student Two', 's2@masarak.com', 'hash', GETUTCDATE()),
           (200, 2, 'Parent Linked One', 'p1@masarak.com', 'hash', GETUTCDATE()),
           (201, 2, 'Parent Linked Two', 'p2@masarak.com', 'hash', GETUTCDATE()),
           (300, 3, 'Admin User', 'admin@masarak.com', 'hash', GETUTCDATE());
    SET IDENTITY_INSERT users OFF;
END;

IF NOT EXISTS (SELECT 1 FROM teachers WHERE TeacherId = 1)
BEGIN
    SET IDENTITY_INSERT teachers ON;
    INSERT INTO teachers (TeacherId, UserId, HiringDate) VALUES (1, 10, GETUTCDATE()), (2, 11, GETUTCDATE());
    SET IDENTITY_INSERT teachers OFF;
END;

IF NOT EXISTS (SELECT 1 FROM students WHERE StudentId = 1)
BEGIN
    SET IDENTITY_INSERT students ON;
    INSERT INTO students (StudentId, UserId, GradeId, AcademicStatus, EnrollmentDate) VALUES (1, 100, 1, 'Active', GETUTCDATE()), (2, 101, 1, 'Active', GETUTCDATE());
    SET IDENTITY_INSERT students OFF;
END;

IF NOT EXISTS (SELECT 1 FROM parents WHERE ParentId = 1)
BEGIN
    SET IDENTITY_INSERT parents ON;
    INSERT INTO parents (ParentId, UserId) VALUES (1, 200), (2, 201);
    SET IDENTITY_INSERT parents OFF;
END;

IF NOT EXISTS (SELECT 1 FROM parent_student_links WHERE ParentStudentLinkId = 1)
BEGIN
    SET IDENTITY_INSERT parent_student_links ON;
    INSERT INTO parent_student_links (ParentStudentLinkId, ParentUserId, StudentUserId, LinkedAt)
    VALUES (1, 200, 100, GETUTCDATE()), (2, 201, 101, GETUTCDATE());
    SET IDENTITY_INSERT parent_student_links OFF;
END;
");

            await db.Database.ExecuteSqlRawAsync($@"
IF NOT EXISTS (SELECT 1 FROM classes WHERE ClassId = 1)
BEGIN
    SET IDENTITY_INSERT classes ON;
    INSERT INTO classes (ClassId, GradeId, Name, MaxCapacity, AcademicYear, IsActive)
    VALUES (1, 1, '10-A', 1, {currentYear}, 1),
           (2, 1, '10-B', 2, {currentYear}, 1);
    SET IDENTITY_INSERT classes OFF;
END;

IF NOT EXISTS (SELECT 1 FROM teaching_assignments WHERE AssignmentId = 1)
BEGIN
    SET IDENTITY_INSERT teaching_assignments ON;
    INSERT INTO teaching_assignments (AssignmentId, ClassId, TeacherId, SubjectId, AcademicYear, IsActive)
    VALUES (1, 1, 1, 1, {currentYear}, 1),
           (2, 1, 2, 2, {currentYear}, 1),
           (3, 2, 1, 1, {currentYear}, 1),
           (4, 2, 2, 3, {currentYear}, 1);
    SET IDENTITY_INSERT teaching_assignments OFF;
END;
");
        }

        public void Dispose()
        {
            Db.Dispose();
        }
    }
}
