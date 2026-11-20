using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Masarak.API.Hubs;
using Masarak.Application.Interfaces;
using Masarak.Domain.Constants;
using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Domain.Services;
using Masarak.Infrastructure.Persistence;
using Masarak.Infrastructure.Persistence.Repositories;
using Masarak.Infrastructure.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Masarak.Tests.IntegrationTests.Security
{
    public class LiveSessionAuthorizationTests
    {
        private Context CreateInMemoryDb(out int sessionId, out int assignedTeacherUserId, out int unassignedTeacherUserId, out int enrolledStudentUserId, out int unenrolledStudentUserId)
        {
            var options = new DbContextOptionsBuilder<Context>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var db = new Context(options);

            // 1. Roles
            db.Roles.Add(new Role { RoleId = 1, Name = AppRoles.Admin });
            db.Roles.Add(new Role { RoleId = 2, Name = AppRoles.Teacher });
            db.Roles.Add(new Role { RoleId = 3, Name = AppRoles.Student });

            // 2. Academic Core: Grade, Subject, Class
            var grade = Grade.Create("Primary 1", "الصف الأول الابتدائي", GradeStage.Primary, 1);
            db.Grades.Add(grade);

            var subject = new Subject { SubjectId = 1, Name = "Mathematics", Code = "MATH101", GradeId = grade.GradeId };
            db.Subjects.Add(subject);

            var schoolClass = new Class { ClassId = 1, Name = "Class 1-A", GradeId = grade.GradeId, AcademicYear = 2026 };
            db.Classes.Add(schoolClass);

            // 3. Users: Teachers
            assignedTeacherUserId = 10;
            var assignedUser = new User { UserId = assignedTeacherUserId, RoleId = 2, FullName = "Assigned Teacher", Email = "t1@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(assignedUser);
            var assignedTeacher = new Teacher { TeacherId = 1, UserId = assignedTeacherUserId, Specialization = "Math" };
            db.Teachers.Add(assignedTeacher);

            unassignedTeacherUserId = 20;
            var unassignedUser = new User { UserId = unassignedTeacherUserId, RoleId = 2, FullName = "Unassigned Teacher", Email = "t2@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(unassignedUser);
            var unassignedTeacher = new Teacher { TeacherId = 2, UserId = unassignedTeacherUserId, Specialization = "Science" };
            db.Teachers.Add(unassignedTeacher);

            // 4. Users: Students
            enrolledStudentUserId = 30;
            var enrolledUser = new User { UserId = enrolledStudentUserId, RoleId = 3, FullName = "Enrolled Student", Email = "s1@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(enrolledUser);
            var enrolledStudent = new Student { StudentId = 1, UserId = enrolledStudentUserId, GradeId = grade.GradeId };
            db.Students.Add(enrolledStudent);

            unenrolledStudentUserId = 40;
            var unenrolledUser = new User { UserId = unenrolledStudentUserId, RoleId = 3, FullName = "Unenrolled Student", Email = "s2@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(unenrolledUser);
            var unenrolledStudent = new Student { StudentId = 2, UserId = unenrolledStudentUserId, GradeId = grade.GradeId };
            db.Students.Add(unenrolledStudent);

            // 5. Enrollment: Student 1 in Class 1
            db.StudentClasses.Add(new StudentClass { StudentId = enrolledStudent.StudentId, ClassId = schoolClass.ClassId, AcademicYear = 2026 });

            // 6. TeachingAssignment & Session
            var ta = new TeachingAssignment { AssignmentId = 1, TeacherId = assignedTeacher.TeacherId, SubjectId = subject.SubjectId, ClassId = schoolClass.ClassId, AcademicYear = 2026 };
            db.TeachingAssignments.Add(ta);

            var session = Session.Schedule(ta.AssignmentId, schoolClass.ClassId, "Live Algebra", "Description", DateTime.UtcNow.AddHours(1), 60, "https://live.test/meet/1");
            db.Sessions.Add(session);

            db.SaveChanges();
            sessionId = session.SessionId;
            return db;
        }

        private LiveSessionHub CreateConfiguredHub(Context db, int userId, string role, string name = "TestUser")
        {
            var hub = new LiveSessionHub(db);

            var claims = new List<Claim>
            {
                new Claim("userid", userId.ToString()),
                new Claim(ClaimTypes.Role, role),
                new Claim("name", name)
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);

            var mockContext = new Mock<HubCallerContext>();
            mockContext.Setup(c => c.User).Returns(principal);
            mockContext.Setup(c => c.ConnectionId).Returns("conn-" + Guid.NewGuid().ToString("N"));

            var mockClients = new Mock<IHubCallerClients>();
            var mockSingle = new Mock<ISingleClientProxy>();
            var mockGroup = new Mock<IClientProxy>();
            mockClients.Setup(c => c.Caller).Returns(mockSingle.Object);
            mockClients.Setup(c => c.OthersInGroup(It.IsAny<string>())).Returns(mockGroup.Object);
            mockClients.Setup(c => c.Group(It.IsAny<string>())).Returns(mockGroup.Object);
            mockClients.Setup(c => c.GroupExcept(It.IsAny<string>(), It.IsAny<IReadOnlyList<string>>())).Returns(mockGroup.Object);

            var mockGroups = new Mock<IGroupManager>();

            hub.Context = mockContext.Object;
            hub.Clients = mockClients.Object;
            hub.Groups = mockGroups.Object;

            return hub;
        }

        [Fact]
        public async Task T_SEC_HUB_01_AssignedTeacher_CanJoinLiveSession()
        {
            using var db = CreateInMemoryDb(out var sessionId, out var assignedTeacherId, out _, out _, out _);
            var hub = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher);

            // Act & Assert (Should not throw)
            var ex = await Record.ExceptionAsync(() => hub.JoinSession(sessionId));
            Assert.Null(ex);
        }

        [Fact]
        public async Task T_SEC_HUB_02_UnassignedTeacher_IsDeniedFromLiveSession()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out var unassignedTeacherId, out _, out _);
            var hub = CreateConfiguredHub(db, unassignedTeacherId, AppRoles.Teacher);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Contains("Forbidden: You are not assigned", ex.Message);
        }

        [Fact]
        public async Task T_SEC_HUB_03_EnrolledStudent_CanJoinLiveSession()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student);

            // Act & Assert (Should not throw)
            var ex = await Record.ExceptionAsync(() => hub.JoinSession(sessionId));
            Assert.Null(ex);
        }

        [Fact]
        public async Task T_SEC_HUB_04_UnenrolledStudent_IsDeniedFromLiveSession()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out var unenrolledStudentId);
            var hub = CreateConfiguredHub(db, unenrolledStudentId, AppRoles.Student);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Contains("Forbidden: You are not enrolled", ex.Message);
        }

        [Fact]
        public async Task T_SEC_HUB_05_Student_CannotClearWhiteboard()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<HubException>(() => hub.ClearWhiteboard(sessionId));
            Assert.Contains("Only the assigned instructor may clear the whiteboard", ex.Message);
        }

        [Fact]
        public async Task T_SEC_HUB_06_Student_CannotToggleWhiteboard()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<HubException>(() => hub.ToggleWhiteboard(sessionId, true));
            Assert.Contains("Only the assigned instructor may toggle the whiteboard", ex.Message);
        }

        [Fact]
        public async Task T_SEC_HUB_07_UnassignedTeacher_CannotGrantWhiteboardAccess()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out var unassignedTeacherId, out _, out _);
            var hub = CreateConfiguredHub(db, unassignedTeacherId, AppRoles.Teacher);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<HubException>(() => hub.GrantWhiteboardAccess(sessionId, "target-id"));
            Assert.Contains("Only the assigned instructor may grant whiteboard access", ex.Message);
        }

        [Fact]
        public async Task T_SEC_HUB_08_InactiveEnrollment_IsDeniedFromLiveSession()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            // Mark enrollment as inactive
            var sc = await db.StudentClasses.FirstAsync(c => c.Student.UserId == enrolledStudentId);
            sc.IsActive = false;
            await db.SaveChangesAsync();

            var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student);

            var ex = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Contains("Forbidden: You are not enrolled", ex.Message);
        }

        [Fact]
        public async Task T_SEC_HUB_09_ActiveSubscription_CanJoinLiveSession()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out var unenrolledStudentId);
            // Add active subscription with future end date covering subject 1
            var sub = new Subscription
            {
                UserId = unenrolledStudentId,
                PlanId = 1,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject>
                {
                    new SubscriptionSubject { SubjectId = 1 }
                }
            };
            db.Subscriptions.Add(sub);
            await db.SaveChangesAsync();

            var hub = CreateConfiguredHub(db, unenrolledStudentId, AppRoles.Student);

            var ex = await Record.ExceptionAsync(() => hub.JoinSession(sessionId));
            Assert.Null(ex);
        }

        [Fact]
        public async Task T_SEC_HUB_10_ExpiredSubscription_IsDeniedFromLiveSession()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out var unenrolledStudentId);
            // Add expired subscription (past end date)
            var sub = new Subscription
            {
                UserId = unenrolledStudentId,
                PlanId = 1,
                StartDate = DateTime.UtcNow.AddDays(-35),
                EndDate = DateTime.UtcNow.AddDays(-5), // Expired!
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject>
                {
                    new SubscriptionSubject { SubjectId = 1 }
                }
            };
            db.Subscriptions.Add(sub);
            await db.SaveChangesAsync();

            var hub = CreateConfiguredHub(db, unenrolledStudentId, AppRoles.Student);

            var ex = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Contains("Forbidden: You are not enrolled", ex.Message);
        }

        [Fact]
        public async Task T_SEC_HUB_11_Admin_CannotClearOrToggleWhiteboard()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out _);
            const int adminUserId = 999;
            var adminUser = new User { UserId = adminUserId, RoleId = 1, FullName = "Platform Admin", Email = "admin@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(adminUser);
            await db.SaveChangesAsync();

            var hub = CreateConfiguredHub(db, adminUserId, AppRoles.Admin);

            // Admin is not the assigned instructor -> whiteboard control denied
            var ex1 = await Assert.ThrowsAsync<HubException>(() => hub.ClearWhiteboard(sessionId));
            Assert.Contains("Only the assigned instructor may clear the whiteboard", ex1.Message);

            var ex2 = await Assert.ThrowsAsync<HubException>(() => hub.ToggleWhiteboard(sessionId, true));
            Assert.Contains("Only the assigned instructor may toggle the whiteboard", ex2.Message);
        }

        [Fact]
        public async Task T_SEC_HUB_12_GrantedStudent_IfNotEnrolled_CannotDrawWhiteboard()
        {
            using var db = CreateInMemoryDb(out var sessionId, out var assignedTeacherId, out _, out _, out var unenrolledStudentId);
            var teacherHub = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher);
            // Grant access to unenrolled student
            await teacherHub.GrantWhiteboardAccess(sessionId, unenrolledStudentId.ToString());

            // Unenrolled student attempts to draw
            var studentHub = CreateConfiguredHub(db, unenrolledStudentId, AppRoles.Student);
            var ex = await Assert.ThrowsAsync<HubException>(() => studentHub.DrawWhiteboard(sessionId, new { x = 10, y = 20 }));
            Assert.Contains("Forbidden: You do not have permission to draw on the whiteboard", ex.Message);
        }

        [Fact]
        public async Task T_SEC_HUB_13_LeaveSession_WhenNotJoined_DoesNotBroadcastUserLeft()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out var unenrolledStudentId);
            var hub = CreateConfiguredHub(db, unenrolledStudentId, AppRoles.Student);

            // User never joined session
            await hub.LeaveSession(sessionId);

            // Verify Group(groupName).SendAsync("UserLeft", ...) was never invoked
            Mock.Get(hub.Clients).Verify(c => c.Group(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task T_SEC_SRV_01_EnrolledStudent_CanFetchSessionDetails()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var sessionRepo = new SessionRepository(db);
            var taRepo = new TeachingAssignmentRepository(db);
            var scRepo = new StudentClassRepository(db);
            var conflictChecker = new ScheduleConflictChecker();

            var service = new SessionService(sessionRepo, taRepo, scRepo, conflictChecker, db);

            // Act
            var sessionDto = await service.GetStudentSessionByIdAsync(enrolledStudentId, sessionId);

            // Assert
            Assert.NotNull(sessionDto);
            Assert.Equal("Live Algebra", sessionDto.Title);
            Assert.Equal("https://live.test/meet/1", sessionDto.EmbedUrl);
        }

        [Fact]
        public async Task T_SEC_SRV_02_UnenrolledStudent_CannotFetchSessionDetails()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out var unenrolledStudentId);
            var sessionRepo = new SessionRepository(db);
            var taRepo = new TeachingAssignmentRepository(db);
            var scRepo = new StudentClassRepository(db);
            var conflictChecker = new ScheduleConflictChecker();

            var service = new SessionService(sessionRepo, taRepo, scRepo, conflictChecker, db);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.GetStudentSessionByIdAsync(unenrolledStudentId, sessionId));

            Assert.Contains("Forbidden: Student is not enrolled", ex.Message);
        }

        [Fact]
        public async Task T_SEC_SRV_03_InactiveEnrollment_CannotFetchSessionDetails()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var sc = await db.StudentClasses.FirstAsync(c => c.Student.UserId == enrolledStudentId);
            sc.IsActive = false;
            await db.SaveChangesAsync();

            var sessionRepo = new SessionRepository(db);
            var taRepo = new TeachingAssignmentRepository(db);
            var scRepo = new StudentClassRepository(db);
            var conflictChecker = new ScheduleConflictChecker();

            var service = new SessionService(sessionRepo, taRepo, scRepo, conflictChecker, db);

            var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.GetStudentSessionByIdAsync(enrolledStudentId, sessionId));

            Assert.Contains("Forbidden: Student is not enrolled", ex.Message);
        }

        [Fact]
        public async Task T_SEC_SRV_04_ActiveSubscription_CanFetchSessionDetails()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out var unenrolledStudentId);
            var sub = new Subscription
            {
                UserId = unenrolledStudentId,
                PlanId = 1,
                StartDate = DateTime.UtcNow.AddDays(-2),
                EndDate = DateTime.UtcNow.AddDays(28),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject>
                {
                    new SubscriptionSubject { SubjectId = 1 }
                }
            };
            db.Subscriptions.Add(sub);
            await db.SaveChangesAsync();

            var sessionRepo = new SessionRepository(db);
            var taRepo = new TeachingAssignmentRepository(db);
            var scRepo = new StudentClassRepository(db);
            var conflictChecker = new ScheduleConflictChecker();

            var service = new SessionService(sessionRepo, taRepo, scRepo, conflictChecker, db);

            var sessionDto = await service.GetStudentSessionByIdAsync(unenrolledStudentId, sessionId);

            Assert.NotNull(sessionDto);
            Assert.Equal("Live Algebra", sessionDto.Title);
        }

        [Fact]
        public async Task T_SEC_SRV_05_ExpiredSubscription_CannotFetchSessionDetails()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out var unenrolledStudentId);
            var sub = new Subscription
            {
                UserId = unenrolledStudentId,
                PlanId = 1,
                StartDate = DateTime.UtcNow.AddDays(-35),
                EndDate = DateTime.UtcNow.AddDays(-5), // Expired
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject>
                {
                    new SubscriptionSubject { SubjectId = 1 }
                }
            };
            db.Subscriptions.Add(sub);
            await db.SaveChangesAsync();

            var sessionRepo = new SessionRepository(db);
            var taRepo = new TeachingAssignmentRepository(db);
            var scRepo = new StudentClassRepository(db);
            var conflictChecker = new ScheduleConflictChecker();

            var service = new SessionService(sessionRepo, taRepo, scRepo, conflictChecker, db);

            var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.GetStudentSessionByIdAsync(unenrolledStudentId, sessionId));

            Assert.Contains("Forbidden: Student is not enrolled", ex.Message);
        }
    }
}
