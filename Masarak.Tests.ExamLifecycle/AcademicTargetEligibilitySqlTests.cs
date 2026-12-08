using System.Security.Claims;
using System.Text.Json;
using Masarak.API.Controllers;
using Masarak.Application.Interfaces;
using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Domain.Services;
using Masarak.Infrastructure.Persistence;
using Masarak.Infrastructure.Persistence.Repositories;
using Masarak.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Masarak.Tests.ExamLifecycle;

public sealed class AcademicTargetEligibilitySqlTests : IClassFixture<ExamLifecycleFixture>
{
    private readonly ExamLifecycleFixture _fixture;

    public AcademicTargetEligibilitySqlTests(ExamLifecycleFixture fixture)
    {
        _fixture = fixture;
    }

    private static SessionService CreateSessionService(Context context, TimeProvider timeProvider)
    {
        return new SessionService(
            new SessionRepository(context),
            new TeachingAssignmentRepository(context),
            new StudentClassRepository(context),
            new ScheduleConflictChecker(),
            context,
            timeProvider);
    }

    private static StudentAcademicController CreateController(
        Context context,
        SessionService sessionService,
        int userId,
        TimeProvider timeProvider)
    {
        return new StudentAcademicController(
            sessionService,
            context,
            Mock.Of<IAgoraTokenService>(),
            timeProvider)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim("userid", userId.ToString()) },
                        "TestAuth"))
                }
            }
        };
    }

    private static List<int> ExtractSubjectIds(IActionResult actionResult)
    {
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var json = JsonSerializer.Serialize(okResult.Value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.EnumerateArray()
            .Select(item => item.GetProperty("subjectId").GetInt32())
            .ToList();
    }

    [SqlConnectedFact]
    public async Task PerSubject_And_HasLiveClass_Gate_Courses_And_Schedule()
    {
        using var scope = _fixture.CreateServiceScope();
        var context = scope.ServiceProvider.GetRequiredService<Context>();

        var seededTa = await context.TeachingAssignments
            .Include(ta => ta.Subject)
            .FirstAsync(ta => ta.AssignmentId == _fixture.SeededTeachingAssignmentId);

        var academicYear = seededTa.AcademicYear;
        var mathSubjectId = seededTa.SubjectId;

        var physicsSubject = Subject.Create(
            seededTa.Subject.GradeId,
            seededTa.Subject.SubjectCategoryId,
            "Physics",
            null,
            $"PHYS-{Guid.NewGuid():N}"[..12]);
        context.Subjects.Add(physicsSubject);
        await context.SaveChangesAsync();

        var physicsTa = TeachingAssignment.Create(
            seededTa.TeacherId,
            seededTa.ClassId,
            physicsSubject.SubjectId,
            academicYear);
        context.TeachingAssignments.Add(physicsTa);
        await context.SaveChangesAsync();

        var weekStart = _fixture.FixedUtcNow.Date;
        var mathSession = Session.Schedule(
            seededTa.AssignmentId,
            seededTa.ClassId,
            "Math Live",
            "Algebra",
            weekStart.AddDays(1).AddHours(10),
            60,
            null);
        var physicsSession = Session.Schedule(
            physicsTa.AssignmentId,
            physicsTa.ClassId,
            "Physics Live",
            "Mechanics",
            weekStart.AddDays(2).AddHours(10),
            60,
            null);
        context.Sessions.AddRange(mathSession, physicsSession);

        var subscription = await context.Subscriptions
            .Include(s => s.Plan)
            .FirstAsync(s => s.UserId == _fixture.SeededStudentUserId && s.Status == SubscriptionStatus.Active);

        subscription.Plan.Type = PlanType.PerSubject;
        await context.SaveChangesAsync();

        var sessionService = CreateSessionService(context, _fixture.TimeProvider);
        var controller = CreateController(context, sessionService, _fixture.SeededStudentUserId, _fixture.TimeProvider);

        // Stage 1: PerSubject with no SubscriptionSubject => empty courses and empty schedule
        var emptyCourses = ExtractSubjectIds(await controller.GetCourses(academicYear, CancellationToken.None));
        Assert.Empty(emptyCourses);

        var emptySchedule = await sessionService.GetStudentScheduleAsync(
            _fixture.SeededStudentUserId, academicYear, weekStart, CancellationToken.None);
        Assert.Empty(emptySchedule.Sessions);

        // Stage 2: Add SubscriptionSubject for Math => Math course and Math session only
        context.SubscriptionSubjects.Add(new SubscriptionSubject
        {
            SubscriptionId = subscription.SubscriptionId,
            SubjectId = mathSubjectId
        });
        await context.SaveChangesAsync();

        var mathCourses = ExtractSubjectIds(await controller.GetCourses(academicYear, CancellationToken.None));
        Assert.Equal(new[] { mathSubjectId }, mathCourses);

        var mathSchedule = await sessionService.GetStudentScheduleAsync(
            _fixture.SeededStudentUserId, academicYear, weekStart, CancellationToken.None);
        var sessions = mathSchedule.Sessions.ToList();
        Assert.Single(sessions);
        Assert.Equal(seededTa.AssignmentId, sessions[0].AssignmentId);

        // Stage 3: Set HasLiveClass = false => Math course remains, schedule becomes empty
        subscription.Plan.HasLiveClass = false;
        await context.SaveChangesAsync();

        var coursesWithoutLive = ExtractSubjectIds(await controller.GetCourses(academicYear, CancellationToken.None));
        Assert.Equal(new[] { mathSubjectId }, coursesWithoutLive);

        var scheduleWithoutLive = await sessionService.GetStudentScheduleAsync(
            _fixture.SeededStudentUserId, academicYear, weekStart, CancellationToken.None);
        Assert.Empty(scheduleWithoutLive.Sessions);
    }
}
