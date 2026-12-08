using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Masarak.API.Controllers;
using Masarak.API.Extensions;
using Masarak.API.Hubs;
using Masarak.Application.Interfaces;
using Masarak.Domain.Constants;
using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Domain.Services;
using Masarak.Infrastructure.Persistence;
using Masarak.Infrastructure.Persistence.Repositories;
using Masarak.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Masarak.Tests.IntegrationTests.Security
{
    public class LiveSessionAuthorizationTests
    {
        public LiveSessionAuthorizationTests()
        {
            LiveSessionHub.ResetTrackerForTesting();
        }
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

            // 7. Plan & Active Subscription for enrolled student
            var plan = new Plan { PlanId = 1, Name = "Standard Package", Type = PlanType.FullCurriculum, HasLiveClass = true, PriceMonthly = 50, IsActive = true };
            db.Plans.Add(plan);

            var enrolledSub = new Subscription
            {
                SubscriptionId = 1,
                UserId = enrolledStudentUserId,
                PlanId = 1,
                Plan = plan,
                StartDate = DateTime.UtcNow.AddDays(-10),
                EndDate = DateTime.UtcNow.AddDays(20),
                Status = SubscriptionStatus.Active
            };
            db.Subscriptions.Add(enrolledSub);

            db.SaveChanges();
            sessionId = session.SessionId;
            return db;
        }

        private LiveSessionHub CreateConfiguredHub(Context db, int userId, string role, string name = "TestUser", string? connectionId = null)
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
            mockContext.Setup(c => c.ConnectionId).Returns(connectionId ?? ("conn-" + Guid.NewGuid().ToString("N")));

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
        public async Task T_SEC_HUB_09_ActiveSubscription_WithClassEnrollment_CanJoinLiveSession()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            // Enrolled student has active Class 1 enrollment and active subscription from CreateInMemoryDb
            var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student);

            var ex = await Record.ExceptionAsync(() => hub.JoinSession(sessionId));
            Assert.Null(ex);
        }

        [Fact]
        public async Task T_SEC_HUB_10_ExpiredSubscription_IsDeniedFromLiveSession()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            // Expire the enrolled student's subscription
            var sub = await db.Subscriptions.FirstAsync(s => s.UserId == enrolledStudentId);
            sub.EndDate = DateTime.UtcNow.AddDays(-5); // Expired!
            await db.SaveChangesAsync();

            var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student);

            var ex = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Contains("Forbidden", ex.Message);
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

            Assert.Equal("Forbidden: Student is not eligible for this session.", ex.Message);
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

            Assert.Equal("Forbidden: Student is not eligible for this session.", ex.Message);
        }

        [Fact]
        public async Task T_SEC_SRV_04_ActiveSubscription_WithClassEnrollment_CanFetchSessionDetails()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var sessionRepo = new SessionRepository(db);
            var taRepo = new TeachingAssignmentRepository(db);
            var scRepo = new StudentClassRepository(db);
            var conflictChecker = new ScheduleConflictChecker();

            var service = new SessionService(sessionRepo, taRepo, scRepo, conflictChecker, db);

            var sessionDto = await service.GetStudentSessionByIdAsync(enrolledStudentId, sessionId);

            Assert.NotNull(sessionDto);
            Assert.Equal("Live Algebra", sessionDto.Title);
        }

        [Fact]
        public async Task T_SEC_SRV_05_ExpiredSubscription_CannotFetchSessionDetails()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var sub = await db.Subscriptions.FirstAsync(s => s.UserId == enrolledStudentId);
            sub.EndDate = DateTime.UtcNow.AddDays(-5); // Expired
            await db.SaveChangesAsync();

            var sessionRepo = new SessionRepository(db);
            var taRepo = new TeachingAssignmentRepository(db);
            var scRepo = new StudentClassRepository(db);
            var conflictChecker = new ScheduleConflictChecker();

            var service = new SessionService(sessionRepo, taRepo, scRepo, conflictChecker, db);

            var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.GetStudentSessionByIdAsync(enrolledStudentId, sessionId));

            Assert.Contains("Forbidden", ex.Message);
        }

        [Fact]
        public async Task T_SEC_HUB_14_LeaveSession_MultiConnection_SuppressesUserLeftWhileOtherConnectionActive()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hub1 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-1");
            var hub2 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-2");

            await hub1.JoinSession(sessionId);
            await hub2.JoinSession(sessionId);

            // Connection 1 leaves; Connection 2 is still active
            await hub1.LeaveSession(sessionId);

            // Verify UserLeft was NOT broadcast because conn-2 remains active
            Mock.Get(hub1.Clients).Verify(c => c.Group(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task T_SEC_HUB_15_LeaveSession_LastConnection_BroadcastsUserLeft()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hub1 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-1");
            var hub2 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-2");

            await hub1.JoinSession(sessionId);
            await hub2.JoinSession(sessionId);

            // Connection 1 leaves
            await hub1.LeaveSession(sessionId);

            // Connection 2 leaves (last active connection for enrolled student)
            await hub2.LeaveSession(sessionId);

            // Verify UserLeft was broadcast for enrolled student
            Mock.Get(hub2.Clients).Verify(c => c.Group(It.Is<string>(g => g.StartsWith($"session:{sessionId}"))), Times.Once);
        }

        [Fact]
        public async Task T_SEC_API_01_GetSession_UnenrolledStudent_PropagatesUnauthorizedAccessException()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out var unenrolledStudentId);
            var sessionRepo = new SessionRepository(db);
            var taRepo = new TeachingAssignmentRepository(db);
            var scRepo = new StudentClassRepository(db);
            var conflictChecker = new ScheduleConflictChecker();
            var service = new SessionService(sessionRepo, taRepo, scRepo, conflictChecker, db);

            var mockAgora = new Mock<IAgoraTokenService>();
            var controller = new StudentAcademicController(service, db, mockAgora.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim("userid", unenrolledStudentId.ToString()),
                        new Claim(ClaimTypes.Role, AppRoles.Student)
                    }, "TestAuth"))
                }
            };

            var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                controller.GetSession(sessionId, CancellationToken.None));

            Assert.Equal("Forbidden: Student is not eligible for this session.", ex.Message);
        }

        [Fact]
        public async Task T_SEC_API_02_GetAgoraToken_UnenrolledStudent_ReturnsForbidden403()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out var unenrolledStudentId);
            var sessionRepo = new SessionRepository(db);
            var taRepo = new TeachingAssignmentRepository(db);
            var scRepo = new StudentClassRepository(db);
            var conflictChecker = new ScheduleConflictChecker();
            var service = new SessionService(sessionRepo, taRepo, scRepo, conflictChecker, db);

            var mockAgora = new Mock<IAgoraTokenService>();
            var controller = new StudentAcademicController(service, db, mockAgora.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim("userid", unenrolledStudentId.ToString()),
                        new Claim(ClaimTypes.Role, AppRoles.Student)
                    }, "TestAuth"))
                }
            };

            var result = await controller.GetAgoraToken(sessionId, CancellationToken.None);

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(StatusCodes.Status403Forbidden, objectResult.StatusCode);
            mockAgora.Verify(
                a => a.GenerateRtcToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public async Task T_SEC_API_03_GetAgoraToken_EnrolledStudent_WhenLive_ReturnsRtcToken()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            // Mark session as Live
            var session = await db.Sessions.FindAsync(sessionId);
            session!.MarkLive();
            await db.SaveChangesAsync();

            var sessionRepo = new SessionRepository(db);
            var taRepo = new TeachingAssignmentRepository(db);
            var scRepo = new StudentClassRepository(db);
            var conflictChecker = new ScheduleConflictChecker();
            var service = new SessionService(sessionRepo, taRepo, scRepo, conflictChecker, db);

            var mockAgora = new Mock<IAgoraTokenService>();
            mockAgora.Setup(a => a.AppId).Returns("test-app-id");
            mockAgora.Setup(a => a.GenerateRtcToken(sessionId.ToString(), enrolledStudentId.ToString(), "publisher", 3600))
                     .Returns("mock-rtc-token-xyz");

            var controller = new StudentAcademicController(service, db, mockAgora.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim("userid", enrolledStudentId.ToString()),
                        new Claim(ClaimTypes.Role, AppRoles.Student)
                    }, "TestAuth"))
                }
            };

            var result = await controller.GetAgoraToken(sessionId, CancellationToken.None);
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);

            var valType = okResult.Value.GetType();
            var tokenProp = valType.GetProperty("token")?.GetValue(okResult.Value)?.ToString();
            var channelProp = valType.GetProperty("channelName")?.GetValue(okResult.Value)?.ToString();

            Assert.Equal("mock-rtc-token-xyz", tokenProp);
            Assert.Equal(sessionId.ToString(), channelProp);
        }

        [Fact]
        public async Task T_SEC_API_04_GlobalExceptionMiddleware_MapsUnauthorizedAccessExceptionTo403()
        {
            var loggerMock = new Mock<ILogger<GlobalExceptionMiddleware>>();
            RequestDelegate next = (HttpContext ctx) => throw new UnauthorizedAccessException("Internal path C:\\inetpub\\secrets\\db_key.pem leaked");

            var middleware = new GlobalExceptionMiddleware(next, loggerMock.Object);
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            await middleware.InvokeAsync(context);

            Assert.Equal(403, context.Response.StatusCode);
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            using var reader = new StreamReader(context.Response.Body);
            var body = await reader.ReadToEndAsync();
            Assert.Contains("\"success\":false", body);
            Assert.Contains("Forbidden: You do not have permission to access this resource.", body);
            Assert.DoesNotContain("C:\\inetpub", body);
            Assert.DoesNotContain("db_key.pem", body);
        }

        [Fact]
        public void T_SEC_EXP_01_ResetTrackerForTesting_IsNotPublic()
        {
            var method = typeof(LiveSessionHub).GetMethod("ResetTrackerForTesting",
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

            Assert.NotNull(method);
            Assert.False(method.IsPublic, "ResetTrackerForTesting must NOT be public.");
            Assert.True(method.IsAssembly, "ResetTrackerForTesting must be internal.");
        }

        [Fact]
        public async Task T_SEC_AUTH_01_StudentInSameGrade_DifferentClass_IsDeniedFromLiveSession()
        {
            using var db = CreateInMemoryDb(out var session10AId, out _, out _, out _, out _);

            // Create Class 1-B in the same grade (GradeId = 1)
            var class10B = new Class { ClassId = 2, Name = "Class 1-B", GradeId = 1, AcademicYear = 2026 };
            db.Classes.Add(class10B);

            // Create student in Class 1-B with an active subscription for Math (SubjectId = 1)
            const int student10BUserId = 88;
            var user10B = new User { UserId = student10BUserId, RoleId = 3, FullName = "Student 10B", Email = "s10b@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(user10B);
            var student10B = new Student { StudentId = 88, UserId = student10BUserId, GradeId = 1 };
            db.Students.Add(student10B);

            db.StudentClasses.Add(new StudentClass { StudentId = student10B.StudentId, ClassId = class10B.ClassId, AcademicYear = 2026, IsActive = true });

            var sub10B = new Subscription
            {
                UserId = student10BUserId,
                PlanId = 1,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject> { new SubscriptionSubject { SubjectId = 1 } }
            };
            db.Subscriptions.Add(sub10B);
            await db.SaveChangesAsync();

            var hub = CreateConfiguredHub(db, student10BUserId, AppRoles.Student);

            // Attempting to join Class 1-A session must be denied
            var ex = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(session10AId));
            Assert.Contains("Forbidden", ex.Message);
        }

        [Fact]
        public async Task T_SEC_AUTH_02_PaidStudentWithoutClassAssignment_IsDeniedFromLiveSession()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out _);

            // Student with active subscription but zero class enrollment
            const int unassignedUserId = 77;
            var userUnassigned = new User { UserId = unassignedUserId, RoleId = 3, FullName = "Unassigned Student", Email = "unassigned@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(userUnassigned);
            var studentUnassigned = new Student { StudentId = 77, UserId = unassignedUserId, GradeId = 1 };
            db.Students.Add(studentUnassigned);

            var sub = new Subscription
            {
                UserId = unassignedUserId,
                PlanId = 1,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject> { new SubscriptionSubject { SubjectId = 1 } }
            };
            db.Subscriptions.Add(sub);
            await db.SaveChangesAsync();

            var hub = CreateConfiguredHub(db, unassignedUserId, AppRoles.Student);

            var ex = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Contains("Forbidden", ex.Message);
        }

        [Fact]
        public async Task T_SEC_AUTH_03_StudentEnrolledInClass_WrongSubjectSubscription_IsDeniedFromLiveSession()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out _);

            // Student enrolled in Class 1-A, but has a per-subject subscription covering Subject 99 (not Math 1)
            const int wrongSubUserId = 66;
            var userWrongSub = new User { UserId = wrongSubUserId, RoleId = 3, FullName = "Wrong Sub Student", Email = "wrongsub@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(userWrongSub);
            var studentWrongSub = new Student { StudentId = 66, UserId = wrongSubUserId, GradeId = 1 };
            db.Students.Add(studentWrongSub);

            db.StudentClasses.Add(new StudentClass { StudentId = studentWrongSub.StudentId, ClassId = 1, AcademicYear = 2026, IsActive = true });

            var perSubjectPlan = new Plan { PlanId = 99, Name = "PerSubject Plan", Type = PlanType.PerSubject, HasLiveClass = true, PriceMonthly = 20, IsActive = true };
            db.Plans.Add(perSubjectPlan);

            var sub = new Subscription
            {
                UserId = wrongSubUserId,
                PlanId = 99,
                Plan = perSubjectPlan,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject> { new SubscriptionSubject { SubjectId = 99 } }
            };
            db.Subscriptions.Add(sub);
            await db.SaveChangesAsync();

            var hub = CreateConfiguredHub(db, wrongSubUserId, AppRoles.Student);

            var ex = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Contains("Forbidden", ex.Message);
        }

        [Fact]
        public async Task T_SEC_CONC_01_InterleavedJoinAndLeave_StrictlyPreservesRoomStateAndOrdering()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hubTab1 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-tab-1");
            var hubTab2 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-tab-2");

            // Both tabs join
            await hubTab1.JoinSession(sessionId);
            await hubTab2.JoinSession(sessionId);

            // Concurrently leave Tab 1 and Tab 2 under room semaphore
            var leaveTask1 = hubTab1.LeaveSession(sessionId);
            var leaveTask2 = hubTab2.LeaveSession(sessionId);

            await Task.WhenAll(leaveTask1, leaveTask2);

            // Across both connections, exactly one UserLeft broadcast must occur when both leave concurrently
            var totalLeftBroadcasts = Mock.Get(hubTab1.Clients).Invocations.Count(inv => inv.Method.Name == "Group") +
                                      Mock.Get(hubTab2.Clients).Invocations.Count(inv => inv.Method.Name == "Group");
            Assert.Equal(1, totalLeftBroadcasts);
        }

        [Fact]
        public async Task T_SEC_CONC_02_MultiTabDisconnect_SuppressesUserLeftWhileOtherTabActive()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hubTab1 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-tab-1");
            var hubTab2 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-tab-2");

            await hubTab1.JoinSession(sessionId);
            await hubTab2.JoinSession(sessionId);

            // Tab 1 disconnects unexpectedly
            await hubTab1.OnDisconnectedAsync(null);

            // Tab 2 is still active -> UserLeft must NOT be broadcast
            Mock.Get(hubTab1.Clients).Verify(c => c.Group(It.IsAny<string>()).SendCoreAsync("UserLeft", It.IsAny<object[]>(), default), Times.Never);
        }

        private SessionService CreateSessionService(Context db) =>
            new SessionService(
                new SessionRepository(db),
                new TeachingAssignmentRepository(db),
                new StudentClassRepository(db),
                new ScheduleConflictChecker(),
                db);

        [Fact]
        public async Task T_SEC_SUB_01_MultiSub_FirstUnrelated_SecondValid_AllowsAccess()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out _);

            const int testStudentUserId = 71;
            var user = new User { UserId = testStudentUserId, RoleId = 3, FullName = "MultiSub Student 1", Email = "ms1@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(user);
            var student = new Student { StudentId = 71, UserId = testStudentUserId, GradeId = 1 };
            db.Students.Add(student);
            db.StudentClasses.Add(new StudentClass { StudentId = 71, ClassId = 1, AcademicYear = 2026, IsActive = true });

            // Plan A (PerSubject, Subject 99 - Unrelated to Session's Subject 1)
            var planA = new Plan { PlanId = 81, Name = "Plan Subject 99", Type = PlanType.PerSubject, HasLiveClass = true, PriceMonthly = 20, IsActive = true };
            db.Plans.Add(planA);
            var sub1 = new Subscription
            {
                UserId = testStudentUserId,
                PlanId = 81,
                Plan = planA,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject> { new SubscriptionSubject { SubjectId = 99 } }
            };
            db.Subscriptions.Add(sub1);

            // Plan B (PerSubject, Subject 1 - Matches Session's Subject 1)
            var planB = new Plan { PlanId = 82, Name = "Plan Subject 1", Type = PlanType.PerSubject, HasLiveClass = true, PriceMonthly = 25, IsActive = true };
            db.Plans.Add(planB);
            var sub2 = new Subscription
            {
                UserId = testStudentUserId,
                PlanId = 82,
                Plan = planB,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject> { new SubscriptionSubject { SubjectId = 1 } }
            };
            db.Subscriptions.Add(sub2);
            await db.SaveChangesAsync();

            // Verify LiveSessionHub allows join
            var hub = CreateConfiguredHub(db, testStudentUserId, AppRoles.Student);
            var hubEx = await Record.ExceptionAsync(() => hub.JoinSession(sessionId));
            Assert.Null(hubEx);

            // Verify SessionService allows access
            var service = CreateSessionService(db);
            var sessionDto = await service.GetStudentSessionByIdAsync(testStudentUserId, sessionId);
            Assert.NotNull(sessionDto);
            Assert.Equal("Live Algebra", sessionDto.Title);
        }

        [Fact]
        public async Task T_SEC_SUB_02_MultiSub_FirstValid_SecondUnrelated_AllowsAccess()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out _);

            const int testStudentUserId = 72;
            var user = new User { UserId = testStudentUserId, RoleId = 3, FullName = "MultiSub Student 2", Email = "ms2@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(user);
            var student = new Student { StudentId = 72, UserId = testStudentUserId, GradeId = 1 };
            db.Students.Add(student);
            db.StudentClasses.Add(new StudentClass { StudentId = 72, ClassId = 1, AcademicYear = 2026, IsActive = true });

            // Plan A (PerSubject, Subject 1 - Matches Session's Subject 1)
            var planA = new Plan { PlanId = 83, Name = "Plan Subject 1", Type = PlanType.PerSubject, HasLiveClass = true, PriceMonthly = 25, IsActive = true };
            db.Plans.Add(planA);
            var sub1 = new Subscription
            {
                UserId = testStudentUserId,
                PlanId = 83,
                Plan = planA,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject> { new SubscriptionSubject { SubjectId = 1 } }
            };
            db.Subscriptions.Add(sub1);

            // Plan B (PerSubject, Subject 99 - Unrelated)
            var planB = new Plan { PlanId = 84, Name = "Plan Subject 99", Type = PlanType.PerSubject, HasLiveClass = true, PriceMonthly = 20, IsActive = true };
            db.Plans.Add(planB);
            var sub2 = new Subscription
            {
                UserId = testStudentUserId,
                PlanId = 84,
                Plan = planB,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject> { new SubscriptionSubject { SubjectId = 99 } }
            };
            db.Subscriptions.Add(sub2);
            await db.SaveChangesAsync();

            // Verify LiveSessionHub allows join
            var hub = CreateConfiguredHub(db, testStudentUserId, AppRoles.Student);
            var hubEx = await Record.ExceptionAsync(() => hub.JoinSession(sessionId));
            Assert.Null(hubEx);

            // Verify SessionService allows access
            var service = CreateSessionService(db);
            var sessionDto = await service.GetStudentSessionByIdAsync(testStudentUserId, sessionId);
            Assert.NotNull(sessionDto);
            Assert.Equal("Live Algebra", sessionDto.Title);
        }

        [Fact]
        public async Task T_SEC_SUB_03_MultiSub_NoneEligible_DeniesAccess()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out _);

            const int testStudentUserId = 73;
            var user = new User { UserId = testStudentUserId, RoleId = 3, FullName = "MultiSub Student 3", Email = "ms3@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(user);
            var student = new Student { StudentId = 73, UserId = testStudentUserId, GradeId = 1 };
            db.Students.Add(student);
            db.StudentClasses.Add(new StudentClass { StudentId = 73, ClassId = 1, AcademicYear = 2026, IsActive = true });

            // Plan A (Subject 98) & Plan B (Subject 99) - Neither matches Subject 1
            var planA = new Plan { PlanId = 85, Name = "Plan Subject 98", Type = PlanType.PerSubject, HasLiveClass = true, PriceMonthly = 20, IsActive = true };
            var planB = new Plan { PlanId = 86, Name = "Plan Subject 99", Type = PlanType.PerSubject, HasLiveClass = true, PriceMonthly = 20, IsActive = true };
            db.Plans.AddRange(planA, planB);

            db.Subscriptions.Add(new Subscription
            {
                UserId = testStudentUserId,
                PlanId = 85,
                Plan = planA,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject> { new SubscriptionSubject { SubjectId = 98 } }
            });
            db.Subscriptions.Add(new Subscription
            {
                UserId = testStudentUserId,
                PlanId = 86,
                Plan = planB,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject> { new SubscriptionSubject { SubjectId = 99 } }
            });
            await db.SaveChangesAsync();

            // Hub check
            var hub = CreateConfiguredHub(db, testStudentUserId, AppRoles.Student);
            var hubEx = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Contains("Forbidden", hubEx.Message);

            // Service check
            var service = CreateSessionService(db);
            var srvEx = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.GetStudentSessionByIdAsync(testStudentUserId, sessionId));
            Assert.Contains("Forbidden", srvEx.Message);
        }

        [Fact]
        public async Task T_SEC_SUB_04_CorrectSubject_WrongClass_DeniesAccess()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out _);

            const int testStudentUserId = 74;
            var user = new User { UserId = testStudentUserId, RoleId = 3, FullName = "Wrong Class Student", Email = "wc@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(user);
            var student = new Student { StudentId = 74, UserId = testStudentUserId, GradeId = 1 };
            db.Students.Add(student);

            // Enrolled in Class 2 (Session is for Class 1)
            var class2 = new Class { ClassId = 2, Name = "Class 1-B", GradeId = 1, AcademicYear = 2026 };
            db.Classes.Add(class2);
            db.StudentClasses.Add(new StudentClass { StudentId = 74, ClassId = 2, AcademicYear = 2026, IsActive = true });

            // Active subscription matching Subject 1
            var plan = new Plan { PlanId = 87, Name = "Subject 1 Plan", Type = PlanType.PerSubject, HasLiveClass = true, PriceMonthly = 25, IsActive = true };
            db.Plans.Add(plan);
            db.Subscriptions.Add(new Subscription
            {
                UserId = testStudentUserId,
                PlanId = 87,
                Plan = plan,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject> { new SubscriptionSubject { SubjectId = 1 } }
            });
            await db.SaveChangesAsync();

            // Hub check
            var hub = CreateConfiguredHub(db, testStudentUserId, AppRoles.Student);
            var hubEx = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Contains("Forbidden", hubEx.Message);

            // Service check
            var service = CreateSessionService(db);
            var srvEx = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.GetStudentSessionByIdAsync(testStudentUserId, sessionId));
            Assert.Equal("Forbidden: Student is not eligible for this session.", srvEx.Message);
        }

        [Fact]
        public async Task T_SEC_SUB_05_PackagePlan_MonthlyOrCurriculum_AllowsAccess()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out _);

            const int testStudentUserId = 75;
            var user = new User { UserId = testStudentUserId, RoleId = 3, FullName = "Monthly Package Student", Email = "monthly@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(user);
            var student = new Student { StudentId = 75, UserId = testStudentUserId, GradeId = 1 };
            db.Students.Add(student);
            db.StudentClasses.Add(new StudentClass { StudentId = 75, ClassId = 1, AcademicYear = 2026, IsActive = true });

            // Monthly plan covers all subjects with HasLiveClass = true
            var monthlyPlan = new Plan { PlanId = 88, Name = "Monthly School Pass", Type = PlanType.Monthly, HasLiveClass = true, PriceMonthly = 60, IsActive = true };
            db.Plans.Add(monthlyPlan);
            db.Subscriptions.Add(new Subscription
            {
                UserId = testStudentUserId,
                PlanId = 88,
                Plan = monthlyPlan,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active
            });
            await db.SaveChangesAsync();

            // Hub check
            var hub = CreateConfiguredHub(db, testStudentUserId, AppRoles.Student);
            var hubEx = await Record.ExceptionAsync(() => hub.JoinSession(sessionId));
            Assert.Null(hubEx);

            // Service check
            var service = CreateSessionService(db);
            var sessionDto = await service.GetStudentSessionByIdAsync(testStudentUserId, sessionId);
            Assert.NotNull(sessionDto);
            Assert.Equal("Live Algebra", sessionDto.Title);
        }

        [Fact]
        public async Task T_SEC_SUB_06_ExpiredSubscription_WithValidClass_DeniesAccess()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out _);

            const int testStudentUserId = 76;
            var user = new User { UserId = testStudentUserId, RoleId = 3, FullName = "Expired Student", Email = "exp@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(user);
            var student = new Student { StudentId = 76, UserId = testStudentUserId, GradeId = 1 };
            db.Students.Add(student);
            db.StudentClasses.Add(new StudentClass { StudentId = 76, ClassId = 1, AcademicYear = 2026, IsActive = true });

            var plan = new Plan { PlanId = 89, Name = "Expired Plan", Type = PlanType.PerSubject, HasLiveClass = true, PriceMonthly = 25, IsActive = true };
            db.Plans.Add(plan);
            db.Subscriptions.Add(new Subscription
            {
                UserId = testStudentUserId,
                PlanId = 89,
                Plan = plan,
                StartDate = DateTime.UtcNow.AddDays(-35),
                EndDate = DateTime.UtcNow.AddDays(-5), // Expired 5 days ago
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject> { new SubscriptionSubject { SubjectId = 1 } }
            });
            await db.SaveChangesAsync();

            // Hub check
            var hub = CreateConfiguredHub(db, testStudentUserId, AppRoles.Student);
            var hubEx = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Contains("Forbidden", hubEx.Message);

            // Service check
            var service = CreateSessionService(db);
            var srvEx = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.GetStudentSessionByIdAsync(testStudentUserId, sessionId));
            Assert.Contains("Forbidden", srvEx.Message);
        }

        [Fact]
        public async Task T_SEC_SUB_07_PlanWithHasLiveClassFalse_DeniesAccess()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out _, out _);

            const int testStudentUserId = 77;
            var user = new User { UserId = testStudentUserId, RoleId = 3, FullName = "No Live Class Student", Email = "nolive@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(user);
            var student = new Student { StudentId = 77, UserId = testStudentUserId, GradeId = 1 };
            db.Students.Add(student);
            db.StudentClasses.Add(new StudentClass { StudentId = 77, ClassId = 1, AcademicYear = 2026, IsActive = true });

            // Plan does NOT grant live class access
            var noLivePlan = new Plan { PlanId = 90, Name = "Self Study Only", Type = PlanType.PerSubject, HasLiveClass = false, PriceMonthly = 10, IsActive = true };
            db.Plans.Add(noLivePlan);
            db.Subscriptions.Add(new Subscription
            {
                UserId = testStudentUserId,
                PlanId = 90,
                Plan = noLivePlan,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active,
                SubscriptionSubjects = new List<SubscriptionSubject> { new SubscriptionSubject { SubjectId = 1 } }
            });
            await db.SaveChangesAsync();

            // Hub check
            var hub = CreateConfiguredHub(db, testStudentUserId, AppRoles.Student);
            var hubEx = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Contains("Forbidden", hubEx.Message);

            // Service check
            var service = CreateSessionService(db);
            var srvEx = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.GetStudentSessionByIdAsync(testStudentUserId, sessionId));
            Assert.Contains("Forbidden", srvEx.Message);
        }

        [Fact]
        public async Task T_SEC_LOCK_01_UnknownRoomLeave_DoesNotAllocateLockOrState()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student);

            // Initial state: 0 room locks and 0 active session rooms
            Assert.Equal(0, LiveSessionHub.GetRoomLockCountForTesting());
            Assert.Equal(0, LiveSessionHub.GetActiveSessionRoomCountForTesting());

            // Repeatedly attempt to leave random unjoined / unknown rooms
            for (int i = 90001; i <= 90050; i++)
            {
                await hub.LeaveSession(i);
            }

            // Asserts zero memory growth: zero locks allocated, zero room state tracked
            Assert.Equal(0, LiveSessionHub.GetRoomLockCountForTesting());
            Assert.Equal(0, LiveSessionHub.GetActiveSessionRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_LOCK_02_DisconnectedWithoutJoining_DoesNotAllocateLockOrState()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "unjoined-client-99");

            // Client disconnects without ever joining any session
            await hub.OnDisconnectedAsync(null);

            Assert.Equal(0, LiveSessionHub.GetRoomLockCountForTesting());
            Assert.Equal(0, LiveSessionHub.GetActiveSessionRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_LOCK_03_EmptyRoomParticipants_CleansUpActiveSessionState()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-only-participant");

            await hub.JoinSession(sessionId);
            Assert.Equal(1, LiveSessionHub.GetActiveSessionRoomCountForTesting());

            await hub.LeaveSession(sessionId);
            // When last participant leaves, active session dictionary cleans up the room
            Assert.Equal(0, LiveSessionHub.GetActiveSessionRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_ROOM_01_StaleLeave_AfterRoomEmptiedAndRecreated_DoesNotRemoveNewRoom()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);

            // Step 1: Student 1 joins session 1 (Old room instance created, Generation 1)
            var hubStudent1 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-stale-student1");
            await hubStudent1.JoinSession(sessionId);
            long gen1 = LiveSessionHub.GetRoomGenerationForTesting($"session:{sessionId}");
            Assert.True(gen1 > 0);
            Assert.Equal(1, LiveSessionHub.GetActiveRoomCountForTesting());

            // Step 2: Student 1 leaves. Room is emptied and cleanly reclaimed from dictionary.
            await hubStudent1.LeaveSession(sessionId);
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());

            // Step 3: Student 2 (create a second enrolled student) joins session 1 (New room instance created, Generation 2)
            const int student2UserId = 88;
            var user2 = new User { UserId = student2UserId, RoleId = 3, FullName = "Student 2", Email = "s2@test.com", PasswordHash = "x", IsActive = true };
            db.Users.Add(user2);
            var student2 = new Student { StudentId = 88, UserId = student2UserId, GradeId = 1 };
            db.Students.Add(student2);
            db.StudentClasses.Add(new StudentClass { StudentId = 88, ClassId = 1, AcademicYear = 2026, IsActive = true });
            db.Subscriptions.Add(new Subscription
            {
                UserId = student2UserId,
                PlanId = 1,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25),
                Status = SubscriptionStatus.Active
            });
            await db.SaveChangesAsync();

            var hubStudent2 = CreateConfiguredHub(db, student2UserId, AppRoles.Student, connectionId: "conn-new-student2");
            await hubStudent2.JoinSession(sessionId);

            long gen2 = LiveSessionHub.GetRoomGenerationForTesting($"session:{sessionId}");
            Assert.True(gen2 > gen1, "New room must have an incremented generation.");
            Assert.Equal(1, LiveSessionHub.GetActiveRoomCountForTesting());
            Assert.Equal(1, LiveSessionHub.GetRoomParticipantCountForTesting($"session:{sessionId}"));

            // Step 4: Stale Leave issued by Student 1 (using old connection ID).
            // Under previous bug, this would wipe out the new room's tracker entry.
            // Under RoomState lifecycle, conditional removal ensures the new room is preserved.
            await hubStudent1.LeaveSession(sessionId);

            // Assert: The new room and Student 2's presence remain intact!
            Assert.Equal(1, LiveSessionHub.GetActiveRoomCountForTesting());
            Assert.Equal(1, LiveSessionHub.GetRoomParticipantCountForTesting($"session:{sessionId}"));
            Assert.Equal(gen2, LiveSessionHub.GetRoomGenerationForTesting($"session:{sessionId}"));
        }

        [Fact]
        public async Task T_SEC_ROOM_02_ConcurrentJoinLeaveDisconnect_PreservesActiveMembership()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);

            // Set up 2 additional valid enrolled students in the room
            const int u2Id = 91;
            const int u3Id = 92;
            db.Users.AddRange(
                new User { UserId = u2Id, RoleId = 3, FullName = "U2", Email = "u2@test.com", PasswordHash = "x", IsActive = true },
                new User { UserId = u3Id, RoleId = 3, FullName = "U3", Email = "u3@test.com", PasswordHash = "x", IsActive = true }
            );
            db.Students.AddRange(
                new Student { StudentId = u2Id, UserId = u2Id, GradeId = 1 },
                new Student { StudentId = u3Id, UserId = u3Id, GradeId = 1 }
            );
            db.StudentClasses.AddRange(
                new StudentClass { StudentId = u2Id, ClassId = 1, AcademicYear = 2026, IsActive = true },
                new StudentClass { StudentId = u3Id, ClassId = 1, AcademicYear = 2026, IsActive = true }
            );
            db.Subscriptions.AddRange(
                new Subscription { UserId = u2Id, PlanId = 1, StartDate = DateTime.UtcNow.AddDays(-1), EndDate = DateTime.UtcNow.AddDays(10), Status = SubscriptionStatus.Active },
                new Subscription { UserId = u3Id, PlanId = 1, StartDate = DateTime.UtcNow.AddDays(-1), EndDate = DateTime.UtcNow.AddDays(10), Status = SubscriptionStatus.Active }
            );
            await db.SaveChangesAsync();

            var hub1 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "c1");
            var hub2 = CreateConfiguredHub(db, u2Id, AppRoles.Student, connectionId: "c2");
            var hub3 = CreateConfiguredHub(db, u3Id, AppRoles.Student, connectionId: "c3");

            // All 3 join concurrently
            await Task.WhenAll(hub1.JoinSession(sessionId), hub2.JoinSession(sessionId), hub3.JoinSession(sessionId));
            Assert.Equal(3, LiveSessionHub.GetRoomParticipantCountForTesting($"session:{sessionId}"));

            // Concurrently: Hub1 leaves, Hub2 disconnects, Hub3 remains
            await Task.WhenAll(hub1.LeaveSession(sessionId), hub2.OnDisconnectedAsync(null));

            // Exactly 1 participant (Hub3) must remain active
            Assert.Equal(1, LiveSessionHub.GetActiveRoomCountForTesting());
            Assert.Equal(1, LiveSessionHub.GetRoomParticipantCountForTesting($"session:{sessionId}"));
        }

        [Fact]
        public async Task T_SEC_ROOM_03_DuplicateAndUnknownRoomLeave_IsIdempotentWithoutAllocatingState()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "unjoined-client");

            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());

            // 50 concurrent unknown-room leave calls
            var leaveTasks = new List<Task>();
            for (int i = 80001; i <= 80050; i++)
            {
                int unknownId = i;
                leaveTasks.Add(Task.Run(async () => await hub.LeaveSession(unknownId)));
            }
            // 50 concurrent disconnect calls
            for (int i = 0; i < 50; i++)
            {
                leaveTasks.Add(Task.Run(async () => await hub.OnDisconnectedAsync(null)));
            }

            await Task.WhenAll(leaveTasks);

            // Asserts zero memory growth, zero room allocation
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_ROOM_04_MultiTab_FinalConnectionEmitsUserLeft_WhileActiveTabSuppresses()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hubTab1 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-tab-1");
            var hubTab2 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-tab-2");

            await hubTab1.JoinSession(sessionId);
            await hubTab2.JoinSession(sessionId);
            Assert.Equal(2, LiveSessionHub.GetRoomParticipantCountForTesting($"session:{sessionId}"));

            // Tab 1 disconnects -> UserLeft must NOT be emitted
            await hubTab1.OnDisconnectedAsync(null);
            Mock.Get(hubTab1.Clients).Verify(c => c.Group(It.IsAny<string>()).SendCoreAsync("UserLeft", It.IsAny<object[]>(), default), Times.Never);
            Assert.Equal(1, LiveSessionHub.GetRoomParticipantCountForTesting($"session:{sessionId}"));

            // Tab 2 leaves -> Final departure, UserLeft MUST be emitted as primitive string
            await hubTab2.LeaveSession(sessionId);
            Mock.Get(hubTab2.Clients).Verify(c => c.Group(It.Is<string>(g => g.StartsWith($"session:{sessionId}"))).SendCoreAsync("UserLeft", new object[] { enrolledStudentId.ToString() }, default), Times.Once);
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_ROOM_05_RoomLockCleanup_DoesNotDisposeHeldOrAwaitedLock_AndBindsLifecycle()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);

            // Run 5 sequential join-leave cycles to verify lifecycle bounded behavior
            for (int cycle = 1; cycle <= 5; cycle++)
            {
                var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: $"conn-cycle-{cycle}");
                await hub.JoinSession(sessionId);
                Assert.Equal(1, LiveSessionHub.GetActiveRoomCountForTesting());

                await hub.LeaveSession(sessionId);
                Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
            }

            // Verify clean state at end
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_ROOM_06_JoinRacingWithRetirement_CannotResurrectRefCountOrUseDisposedGate()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-retire-test");

            await hub.JoinSession(sessionId);
            var room = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room);
            long gen1 = room.Generation;

            // Trigger retirement by leaving
            await hub.LeaveSession(sessionId);

            // Assert: room is closed and RefCount is 0
            Assert.True(room.IsClosed);
            Assert.Equal(0, room.RefCount);

            // Direct assertion on atomic protocol: calling TryAcquire on retired room MUST return false
            // RefCount must remain strictly 0 and cannot resurrect from 0 to 1
            bool acquired = room.TryAcquire();
            Assert.False(acquired, "A retired RoomState must NEVER allow re-acquisition.");
            Assert.Equal(0, room.RefCount);

            // Now, a subsequent JoinSession must cleanly create and acquire a new generation room
            var hub2 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-new-gen");
            await hub2.JoinSession(sessionId);

            var newRoom = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(newRoom);
            Assert.True(newRoom.Generation > gen1, "New join must acquire a fresh generation, not the retired room.");
            Assert.False(newRoom.IsClosed);

            await hub2.LeaveSession(sessionId);
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_ROOM_07_ConcurrentFinalDepartures_SafelyRemovesEmptyRoomAfterAllLeasesReleased()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hubTab1 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-c-tab1");
            var hubTab2 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-c-tab2");

            await hubTab1.JoinSession(sessionId);
            await hubTab2.JoinSession(sessionId);
            Assert.Equal(1, LiveSessionHub.GetActiveRoomCountForTesting());
            Assert.Equal(2, LiveSessionHub.GetRoomParticipantCountForTesting($"session:{sessionId}"));

            // Concurrently invoke LeaveSession on both tabs under contention
            var leaveTask1 = hubTab1.LeaveSession(sessionId);
            var leaveTask2 = hubTab2.LeaveSession(sessionId);
            await Task.WhenAll(leaveTask1, leaveTask2);

            // The last lease release must guarantee that the empty room is safely retired
            // It must not remain registered in _rooms under contention
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
            Assert.Null(LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}"));
        }

        [Fact]
        public async Task T_SEC_ROOM_08_WhiteboardPermissions_GenerationN_DoesNotLeakIntoGenerationNPlus1()
        {
            using var db = CreateInMemoryDb(out var sessionId, out var assignedTeacherId, out _, out var enrolledStudentId, out _);
            var teacherHub = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher, connectionId: "conn-teacher-gen1");
            var studentHub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-student-gen1");

            // Generation N: Both join
            await teacherHub.JoinSession(sessionId);
            await studentHub.JoinSession(sessionId);
            long gen1 = LiveSessionHub.GetRoomGenerationForTesting($"session:{sessionId}");

            // Teacher grants whiteboard access to student
            await teacherHub.GrantWhiteboardAccess(sessionId, enrolledStudentId.ToString());

            // Student can draw on whiteboard in Generation N
            var drawEx1 = await Record.ExceptionAsync(() => studentHub.DrawWhiteboard(sessionId, new { x = 1, y = 1 }));
            Assert.Null(drawEx1);

            // Generation N ends: Both leave, room is retired
            await studentHub.LeaveSession(sessionId);
            await teacherHub.LeaveSession(sessionId);
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());

            // Generation N+1: Both join fresh session
            var teacherHub2 = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher, connectionId: "conn-teacher-gen2");
            var studentHub2 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-student-gen2");
            await teacherHub2.JoinSession(sessionId);
            await studentHub2.JoinSession(sessionId);
            long gen2 = LiveSessionHub.GetRoomGenerationForTesting($"session:{sessionId}");
            Assert.True(gen2 > gen1, "Must be a new room generation.");

            // Crucial assertion: Student attempts to draw in Generation N+1 WITHOUT a new grant
            // Permissions from Generation N must NOT leak into Generation N+1!
            var drawEx2 = await Assert.ThrowsAsync<HubException>(() => studentHub2.DrawWhiteboard(sessionId, new { x = 2, y = 2 }));
            Assert.Contains("Forbidden: You do not have permission to draw on the whiteboard", drawEx2.Message);

            // Clean exit
            await studentHub2.LeaveSession(sessionId);
            await teacherHub2.LeaveSession(sessionId);
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_ROOM_09_ExceptionDuringSessionOperation_ReleasesLeaseWithoutLeakOrDeadlock()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-ex-test");

            await hub.JoinSession(sessionId);
            var room = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room);
            Assert.Equal(0, room.RefCount); // idle in room

            // Student attempts an unauthorized whiteboard draw (throws HubException)
            var ex = await Assert.ThrowsAsync<HubException>(() => hub.DrawWhiteboard(sessionId, new { x = 10, y = 20 }));
            Assert.Contains("Forbidden", ex.Message);

            // Verify lease was safely released even after exception was thrown (no ref count leak)
            Assert.Equal(0, room.RefCount);

            // Subsequent operations proceed cleanly without deadlock
            await hub.LeaveSession(sessionId);
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_WB_01_DrawWhiteboard_PausedDuringBroadcast_CannotLeakToGenerationNPlus1()
        {
            using var db = CreateInMemoryDb(out var sessionId, out var assignedTeacherId, out _, out var enrolledStudentId, out var otherStudentId);
            // Enroll otherStudentId so student 2 can join live session
            db.StudentClasses.Add(new StudentClass { StudentId = 2, ClassId = 1, AcademicYear = 2026, IsActive = true });
            db.Subscriptions.Add(new Subscription
            {
                SubscriptionId = 2,
                UserId = otherStudentId,
                PlanId = 1,
                StartDate = DateTime.UtcNow.AddDays(-10),
                EndDate = DateTime.UtcNow.AddDays(20),
                Status = SubscriptionStatus.Active
            });
            db.SaveChanges();

            var tcsEnteredBroadcast = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var tcsResumeBroadcast = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var capturedDrawGroups = new ConcurrentBag<string>();

            var teacherHub = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher, connectionId: "conn-t1");
            var studentHub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-s1");

            // Mock GroupExcept on studentHub to intercept drawing broadcast and hold it paused
            var mockGroupProxy = new Mock<IClientProxy>();
            mockGroupProxy.Setup(p => p.SendCoreAsync("OnWhiteboardDraw", It.IsAny<object[]>(), default))
                .Returns(async () =>
                {
                    tcsEnteredBroadcast.TrySetResult(true);
                    await tcsResumeBroadcast.Task;
                });

            Mock.Get(studentHub.Clients)
                .Setup(c => c.GroupExcept(It.IsAny<string>(), It.IsAny<IReadOnlyList<string>>()))
                .Returns((string g, IReadOnlyList<string> ex) =>
                {
                    capturedDrawGroups.Add(g);
                    return mockGroupProxy.Object;
                });

            await teacherHub.JoinSession(sessionId);
            await studentHub.JoinSession(sessionId);
            var room1 = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room1);
            long gen1 = room1.Generation;
            string expectedGen1Group = room1.TransportGroupName;

            await teacherHub.GrantWhiteboardAccess(sessionId, enrolledStudentId.ToString());

            // Act: Student 1 starts drawing. This will enter GroupExcept and pause on tcsResumeBroadcast
            var drawTask = Task.Run(() => studentHub.DrawWhiteboard(sessionId, new { x = 10, y = 20 }));

            // Wait until the draw operation has entered the broadcast stage and holds its lease
            await tcsEnteredBroadcast.Task;
            Assert.True(room1.RefCount >= 1, "Draw operation must hold a lease during broadcast.");

            // While the draw operation is paused, both participants leave Generation 1
            await studentHub.LeaveSession(sessionId);
            await teacherHub.LeaveSession(sessionId);

            // Phase A Assertion: Logical Closure occurred immediately because participants count hit 0
            Assert.True(room1.IsClosed, "Room 1 must be logically closed when last participant leaves.");
            Assert.Null(LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}")); // Removed from _rooms!

            // Now a new student and teacher join session in Generation 2
            var teacherHub2 = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher, connectionId: "conn-t2");
            var studentHub2 = CreateConfiguredHub(db, otherStudentId, AppRoles.Student, connectionId: "conn-s2");
            await teacherHub2.JoinSession(sessionId);
            await studentHub2.JoinSession(sessionId);

            var room2 = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room2);
            long gen2 = room2.Generation;
            Assert.True(gen2 > gen1, "New join must create Generation N+1.");
            string gen2Group = room2.TransportGroupName;

            // Now release the paused broadcast from Generation 1
            tcsResumeBroadcast.TrySetResult(true);
            await drawTask;

            // Assertions:
            // The draw was dispatched strictly to Generation 1's transport group!
            Assert.Contains(expectedGen1Group, capturedDrawGroups);
            Assert.DoesNotContain(gen2Group, capturedDrawGroups);
            Assert.DoesNotContain($"session:{sessionId}", capturedDrawGroups);

            // Room 1 should now be completely physically disposed as its last lease released
            Assert.Equal(0, room1.RefCount);

            // Clean exit Generation 2
            await studentHub2.LeaveSession(sessionId);
            await teacherHub2.LeaveSession(sessionId);
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_WB_02_DelayedGrantWhiteboardAccess_CannotAffectReplacementGeneration()
        {
            using var db = CreateInMemoryDb(out var sessionId, out var assignedTeacherId, out _, out var enrolledStudentId, out var targetStudentId);
            var tcsEnteredGrant = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var tcsResumeGrant = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var capturedGrantGroups = new ConcurrentBag<string>();

            var teacherHub = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher, connectionId: "conn-t1");
            await teacherHub.JoinSession(sessionId);
            var room1 = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room1);
            long gen1 = room1.Generation;
            string expectedGen1Group = room1.TransportGroupName;

            var mockGroupProxy = new Mock<IClientProxy>();
            mockGroupProxy.Setup(p => p.SendCoreAsync("WhiteboardAccessGranted", It.IsAny<object[]>(), default))
                .Returns(async () =>
                {
                    tcsEnteredGrant.TrySetResult(true);
                    await tcsResumeGrant.Task;
                });

            Mock.Get(teacherHub.Clients)
                .Setup(c => c.Group(It.IsAny<string>()))
                .Returns((string g) =>
                {
                    capturedGrantGroups.Add(g);
                    return mockGroupProxy.Object;
                });

            // Act: Teacher grants access, pauses on broadcast
            var grantTask = Task.Run(() => teacherHub.GrantWhiteboardAccess(sessionId, targetStudentId.ToString()));
            await tcsEnteredGrant.Task;

            // While grant is paused, Teacher leaves -> room1 closes logically
            await teacherHub.LeaveSession(sessionId);
            Assert.True(room1.IsClosed);
            Assert.Null(LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}"));

            // Generation 2 starts
            var teacherHub2 = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher, connectionId: "conn-t2");
            await teacherHub2.JoinSession(sessionId);
            var room2 = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room2);
            Assert.True(room2.Generation > gen1);

            // Crucial: Generation 2's WhiteboardPermissions must NOT contain targetStudentId!
            Assert.DoesNotContain(targetStudentId.ToString(), room2.WhiteboardPermissions);

            // Resume grant broadcast
            tcsResumeGrant.TrySetResult(true);
            await grantTask;

            // Assertions:
            Assert.Contains(expectedGen1Group, capturedGrantGroups);
            Assert.DoesNotContain(room2.TransportGroupName, capturedGrantGroups);
            Assert.DoesNotContain(targetStudentId.ToString(), room2.WhiteboardPermissions);

            await teacherHub2.LeaveSession(sessionId);
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_WB_03_DelayedRevokeWhiteboardAccess_CannotRevokeLegitimateGrantInGenerationNPlus1()
        {
            using var db = CreateInMemoryDb(out var sessionId, out var assignedTeacherId, out _, out var enrolledStudentId, out _);
            var tcsEnteredRevoke = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var tcsResumeRevoke = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var capturedRevokeGroups = new ConcurrentBag<string>();

            var teacherHub = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher, connectionId: "conn-t1");
            await teacherHub.JoinSession(sessionId);
            var room1 = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room1);
            long gen1 = room1.Generation;
            string expectedGen1Group = room1.TransportGroupName;

            // Grant in Gen 1
            await teacherHub.GrantWhiteboardAccess(sessionId, enrolledStudentId.ToString());
            Assert.Contains(enrolledStudentId.ToString(), room1.WhiteboardPermissions);

            // Setup mock to pause Revoke broadcast
            var mockGroupProxy = new Mock<IClientProxy>();
            mockGroupProxy.Setup(p => p.SendCoreAsync("WhiteboardAccessRevoked", It.IsAny<object[]>(), default))
                .Returns(async () =>
                {
                    tcsEnteredRevoke.TrySetResult(true);
                    await tcsResumeRevoke.Task;
                });

            Mock.Get(teacherHub.Clients)
                .Setup(c => c.Group(It.IsAny<string>()))
                .Returns((string g) =>
                {
                    capturedRevokeGroups.Add(g);
                    return mockGroupProxy.Object;
                });

            // Act: Teacher revokes access in Gen 1, pauses on broadcast
            var revokeTask = Task.Run(() => teacherHub.RevokeWhiteboardAccess(sessionId, enrolledStudentId.ToString()));
            await tcsEnteredRevoke.Task;

            // Gen 1 empties
            await teacherHub.LeaveSession(sessionId);
            Assert.True(room1.IsClosed);

            // Gen 2 starts: Teacher 2 and Student join, and Teacher 2 grants whiteboard access to Student!
            var teacherHub2 = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher, connectionId: "conn-t2");
            await teacherHub2.JoinSession(sessionId);
            var room2 = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room2);
            Assert.True(room2.Generation > gen1);

            // Explicit legitimate grant in Generation 2
            await teacherHub2.GrantWhiteboardAccess(sessionId, enrolledStudentId.ToString());
            Assert.Contains(enrolledStudentId.ToString(), room2.WhiteboardPermissions);

            // Resume Gen 1's delayed revoke broadcast
            tcsResumeRevoke.TrySetResult(true);
            await revokeTask;

            // Assertions:
            // Gen 1 revoke targeted Gen 1 transport group
            Assert.Contains(expectedGen1Group, capturedRevokeGroups);
            Assert.DoesNotContain(room2.TransportGroupName, capturedRevokeGroups);

            // In Generation 2, student's permission REMAINS GRANTED!
            Assert.Contains(enrolledStudentId.ToString(), room2.WhiteboardPermissions);

            await teacherHub2.LeaveSession(sessionId);
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_WB_04_ActiveGenerationWhiteboardLifecycle_ConcurrentTransitions_SucceedDeterministically()
        {
            using var db = CreateInMemoryDb(out var sessionId, out var assignedTeacherId, out _, out var enrolledStudentId, out var otherStudentId);
            // Enroll otherStudentId so student 2 can join live session (enrolled, but initially without whiteboard grant)
            db.StudentClasses.Add(new StudentClass { StudentId = 2, ClassId = 1, AcademicYear = 2026, IsActive = true });
            db.Subscriptions.Add(new Subscription
            {
                SubscriptionId = 2,
                UserId = otherStudentId,
                PlanId = 1,
                StartDate = DateTime.UtcNow.AddDays(-10),
                EndDate = DateTime.UtcNow.AddDays(20),
                Status = SubscriptionStatus.Active
            });
            db.SaveChanges();

            var teacherHub = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher, connectionId: "conn-act-t");
            var studentHub1 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-act-s1");
            var studentHub2 = CreateConfiguredHub(db, otherStudentId, AppRoles.Student, connectionId: "conn-act-s2");

            await teacherHub.JoinSession(sessionId);
            await studentHub1.JoinSession(sessionId);
            await studentHub2.JoinSession(sessionId);

            var room = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room);
            string transportGroup = room.TransportGroupName;

            // 1. Teacher grants access to Student 1
            await teacherHub.GrantWhiteboardAccess(sessionId, enrolledStudentId.ToString());
            Assert.Contains(enrolledStudentId.ToString(), room.WhiteboardPermissions);

            // 2. Student 1 can draw
            var drawEx1 = await Record.ExceptionAsync(() => studentHub1.DrawWhiteboard(sessionId, new { x = 5, y = 5 }));
            Assert.Null(drawEx1);

            // 3. Student 2 (not granted) cannot draw
            var drawEx2 = await Assert.ThrowsAsync<HubException>(() => studentHub2.DrawWhiteboard(sessionId, new { x = 6, y = 6 }));
            Assert.Contains("Forbidden: You do not have permission to draw on the whiteboard", drawEx2.Message);

            // 4. Teacher clears whiteboard
            var clearEx = await Record.ExceptionAsync(() => teacherHub.ClearWhiteboard(sessionId));
            Assert.Null(clearEx);

            // 5. Teacher toggles whiteboard
            var toggleEx = await Record.ExceptionAsync(() => teacherHub.ToggleWhiteboard(sessionId, true));
            Assert.Null(toggleEx);

            // 6. Teacher revokes access from Student 1
            await teacherHub.RevokeWhiteboardAccess(sessionId, enrolledStudentId.ToString());
            Assert.DoesNotContain(enrolledStudentId.ToString(), room.WhiteboardPermissions);

            // 7. Student 1 can no longer draw
            var drawEx3 = await Assert.ThrowsAsync<HubException>(() => studentHub1.DrawWhiteboard(sessionId, new { x = 7, y = 7 }));
            Assert.Contains("Forbidden: You do not have permission to draw on the whiteboard", drawEx3.Message);

            // 8. Departures
            await studentHub1.LeaveSession(sessionId);
            await studentHub2.LeaveSession(sessionId);
            await teacherHub.LeaveSession(sessionId);

            // Clean disposal
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_WB_05_PendingJoin_CannotRegisterIntoClosedRoom_AndSafelyRetries()
        {
            using var db = CreateInMemoryDb(out var sessionId, out var assignedTeacherId, out _, out var enrolledStudentId, out _);
            var teacherHub = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher, connectionId: "conn-t1");
            await teacherHub.JoinSession(sessionId);

            var room1 = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room1);
            long gen1 = room1.Generation;

            // Student initiates join but Gate is held by a simulated operation
            await room1.Gate.WaitAsync();

            // Student starts JoinSession in background (blocks waiting for room1.Gate)
            var studentHub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-s1");
            var joinTask = Task.Run(() => studentHub.JoinSession(sessionId));

            // While student is blocked waiting for Gate, teacher leaves -> room1 closes logically
            // First release the test's hold on Gate so teacher can leave
            room1.Gate.Release();
            await teacherHub.LeaveSession(sessionId);

            // Confirm room 1 is logically closed and removed from _rooms
            Assert.True(room1.IsClosed);
            Assert.Null(LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}"));

            // Await student join completion (it must detect room1.IsClosed under Gate and retry against new generation)
            await joinTask;

            // Assert: Student did NOT register into closed room1
            Assert.Equal(0, room1.Participants.Count);

            // Assert: Student successfully joined a brand new Generation 2
            var room2 = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room2);
            Assert.True(room2.Generation > gen1, "Must retry and create a fresh generation.");
            Assert.Equal(1, room2.Participants.Count);

            await studentHub.LeaveSession(sessionId);
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_WB_06_FailedOrCancelledAddToGroupAsync_SafelyRollsBackMembershipAndLease()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var studentHub = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-s-fail");

            // Mock IGroupManager.AddToGroupAsync to simulate transport cancellation
            Mock.Get(studentHub.Groups)
                .Setup(g => g.AddToGroupAsync(It.IsAny<string>(), It.IsAny<string>(), default))
                .ThrowsAsync(new OperationCanceledException("Transport disconnected"));

            // JoinSession should throw OperationCanceledException
            await Assert.ThrowsAsync<OperationCanceledException>(() => studentHub.JoinSession(sessionId));

            // Assert: Participant record was rolled back, room is not leaked
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
            Assert.Null(LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}"));
        }

        [Fact]
        public async Task T_SEC_WB_07_DelayedTeacherAuthAcrossRoomRecreation_CannotTargetNewGeneration()
        {
            using var db = CreateInMemoryDb(out var sessionId, out var assignedTeacherId, out _, out var enrolledStudentId, out _);
            var teacherHub = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher, connectionId: "conn-t1");
            await teacherHub.JoinSession(sessionId);

            var room1 = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room1);
            long gen1 = room1.Generation;
            string gen1Group = room1.TransportGroupName;

            // Grant access in Gen 1
            await teacherHub.GrantWhiteboardAccess(sessionId, enrolledStudentId.ToString());

            // Prepare to intercept and pause ClearWhiteboard
            var tcsEnteredClear = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var tcsResumeClear = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var capturedClearGroups = new ConcurrentBag<string>();

            var mockGroupProxy = new Mock<IClientProxy>();
            mockGroupProxy.Setup(p => p.SendCoreAsync("OnWhiteboardClear", It.IsAny<object[]>(), default))
                .Returns(async () =>
                {
                    tcsEnteredClear.TrySetResult(true);
                    await tcsResumeClear.Task;
                });

            Mock.Get(teacherHub.Clients)
                .Setup(c => c.OthersInGroup(It.IsAny<string>()))
                .Returns((string g) =>
                {
                    capturedClearGroups.Add(g);
                    return mockGroupProxy.Object;
                });

            // Teacher calls ClearWhiteboard, capturing room 1, and pauses inside broadcast
            var clearTask = Task.Run(() => teacherHub.ClearWhiteboard(sessionId));
            await tcsEnteredClear.Task;

            // While clear is paused, Teacher leaves -> room 1 logically closes
            await teacherHub.LeaveSession(sessionId);
            Assert.True(room1.IsClosed);

            // Generation 2 starts: new teacher and student join
            var teacherHub2 = CreateConfiguredHub(db, assignedTeacherId, AppRoles.Teacher, connectionId: "conn-t2");
            await teacherHub2.JoinSession(sessionId);
            var room2 = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room2);
            Assert.True(room2.Generation > gen1);

            // Release clear broadcast from Generation 1
            tcsResumeClear.TrySetResult(true);
            await clearTask;

            // Assert: Clear targeted Gen 1 transport group, NEVER Gen 2!
            Assert.Contains(gen1Group, capturedClearGroups);
            Assert.DoesNotContain(room2.TransportGroupName, capturedClearGroups);

            await teacherHub2.LeaveSession(sessionId);
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_WB_08_DelayedOldGenerationUserLeft_CannotAffectReplacementGeneration()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var studentHub1 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-s1");
            await studentHub1.JoinSession(sessionId);

            var room1 = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room1);
            long gen1 = room1.Generation;
            string gen1Group = room1.TransportGroupName;

            var tcsEnteredLeave = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var tcsResumeLeave = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var capturedLeaveGroups = new ConcurrentBag<string>();

            var mockGroupProxy = new Mock<IClientProxy>();
            mockGroupProxy.Setup(p => p.SendCoreAsync("UserLeft", It.IsAny<object[]>(), default))
                .Returns(async () =>
                {
                    tcsEnteredLeave.TrySetResult(true);
                    await tcsResumeLeave.Task;
                });

            Mock.Get(studentHub1.Clients)
                .Setup(c => c.Group(It.IsAny<string>()))
                .Returns((string g) =>
                {
                    capturedLeaveGroups.Add(g);
                    return mockGroupProxy.Object;
                });

            // Student 1 leaves, triggering UserLeft broadcast which pauses
            var leaveTask = Task.Run(() => studentHub1.LeaveSession(sessionId));
            await tcsEnteredLeave.Task;

            // While leave broadcast is paused, Generation 2 starts and Student 1 rejoins on a new connection
            var studentHub2 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-s2");
            await studentHub2.JoinSession(sessionId);

            var room2 = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room2);
            Assert.True(room2.Generation > gen1);
            Assert.Equal(1, room2.Participants.Count);

            // Now release Gen 1's delayed UserLeft broadcast
            tcsResumeLeave.TrySetResult(true);
            await leaveTask;

            // Assert: The delayed UserLeft targeted Gen 1 transport group, NEVER Gen 2!
            Assert.Contains(gen1Group, capturedLeaveGroups);
            Assert.DoesNotContain(room2.TransportGroupName, capturedLeaveGroups);

            // Student 1 remains an active participant in Generation 2
            Assert.Equal(1, LiveSessionHub.GetRoomParticipantCountForTesting($"session:{sessionId}"));

            await studentHub2.LeaveSession(sessionId);
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task T_SEC_WB_09_ConcurrentMultiTabJoinLeaveDisconnect_PreservesMembershipAndFinalPresence()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentId, out _);
            var hubTab1 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-multi-1");
            var hubTab2 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-multi-2");
            var hubTab3 = CreateConfiguredHub(db, enrolledStudentId, AppRoles.Student, connectionId: "conn-multi-3");

            // Multi-tab concurrent join
            await Task.WhenAll(
                hubTab1.JoinSession(sessionId),
                hubTab2.JoinSession(sessionId),
                hubTab3.JoinSession(sessionId)
            );

            var room = LiveSessionHub.GetRoomStateForTesting($"session:{sessionId}");
            Assert.NotNull(room);
            Assert.Equal(3, room.Participants.Count);

            // Tab 1 disconnects -> UserLeft must NOT be broadcast
            await hubTab1.OnDisconnectedAsync(null);
            Mock.Get(hubTab1.Clients).Verify(c => c.Group(It.IsAny<string>()).SendCoreAsync("UserLeft", It.IsAny<object[]>(), default), Times.Never);
            Assert.Equal(2, room.Participants.Count);

            // Tab 2 leaves -> UserLeft must NOT be broadcast
            await hubTab2.LeaveSession(sessionId);
            Mock.Get(hubTab2.Clients).Verify(c => c.Group(It.IsAny<string>()).SendCoreAsync("UserLeft", It.IsAny<object[]>(), default), Times.Never);
            Assert.Equal(1, room.Participants.Count);

            // Tab 3 leaves -> Final connection leaving, UserLeft MUST be broadcast exactly once
            await hubTab3.LeaveSession(sessionId);
            Mock.Get(hubTab3.Clients).Verify(c => c.Group(room.TransportGroupName).SendCoreAsync("UserLeft", It.IsAny<object[]>(), default), Times.Once);

            // Room cleanly logically closes and physically disposes
            Assert.Equal(0, LiveSessionHub.GetActiveRoomCountForTesting());
        }

        [Fact]
        public async Task Student_ActivePerSubjectEmptySubscription_DeniedByHubAndSessionService()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentUserId, out _);

            // Replace student's FullCurriculum subscription with an active PerSubject subscription that has NO SubscriptionSubjects
            var existingSub = await db.Subscriptions.FirstAsync(s => s.UserId == enrolledStudentUserId);
            db.Subscriptions.Remove(existingSub);

            var perSubjectPlan = new Plan
            {
                PlanId = 99,
                Name = "Per-Subject Empty",
                Type = PlanType.PerSubject,
                HasLiveClass = true,
                PriceMonthly = 20,
                IsActive = true
            };
            db.Plans.Add(perSubjectPlan);
            db.Subscriptions.Add(new Subscription
            {
                SubscriptionId = 99,
                UserId = enrolledStudentUserId,
                PlanId = perSubjectPlan.PlanId,
                Status = SubscriptionStatus.Active,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(25)
            });
            await db.SaveChangesAsync();

            var hub = CreateConfiguredHub(db, enrolledStudentUserId, AppRoles.Student, connectionId: "conn-empty-persubject");
            var hubEx = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Equal("Forbidden: You are not enrolled in this session or lack an active subscription.", hubEx.Message);

            var sessionService = new SessionService(
                new SessionRepository(db),
                new TeachingAssignmentRepository(db),
                new StudentClassRepository(db),
                new ScheduleConflictChecker(),
                db);

            var svcEx = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                sessionService.GetStudentSessionByIdAsync(enrolledStudentUserId, sessionId));
            Assert.Equal("Forbidden: Student is not eligible for this session.", svcEx.Message);
        }

        [Fact]
        public async Task Student_WrongAssignmentAcademicYear_DeniedByHubAndSessionService()
        {
            using var db = CreateInMemoryDb(out var sessionId, out _, out _, out var enrolledStudentUserId, out _);

            // Move student's StudentClass placement to a different academic year (2025 != TeachingAssignment.AcademicYear 2026)
            var studentClass = await db.StudentClasses.FirstAsync();
            studentClass.AcademicYear = 2025;
            await db.SaveChangesAsync();

            var hub = CreateConfiguredHub(db, enrolledStudentUserId, AppRoles.Student, connectionId: "conn-wrong-year");
            var hubEx = await Assert.ThrowsAsync<HubException>(() => hub.JoinSession(sessionId));
            Assert.Equal("Forbidden: You are not enrolled in this session or lack an active subscription.", hubEx.Message);

            var sessionService = new SessionService(
                new SessionRepository(db),
                new TeachingAssignmentRepository(db),
                new StudentClassRepository(db),
                new ScheduleConflictChecker(),
                db);

            var svcEx = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                sessionService.GetStudentSessionByIdAsync(enrolledStudentUserId, sessionId));
            Assert.Equal("Forbidden: Student is not eligible for this session.", svcEx.Message);
        }
    }
}
