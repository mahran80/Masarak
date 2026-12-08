using Masarak.Application.Interfaces;
using Masarak.Domain.Enums;
using Masarak.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Masarak.Tests.ExamLifecycle;

public class ExamEligibilitySqlTests : IClassFixture<ExamLifecycleFixture>
{
    private readonly ExamLifecycleFixture _fixture;

    public ExamEligibilitySqlTests(ExamLifecycleFixture fixture)
    {
        _fixture = fixture;
    }

    [SqlConnectedFact]
    public async Task Eligibility_Enforces_PlanType_PlacementType_And_AcademicYear_Against_Sql()
    {
        using var scope = _fixture.CreateServiceScope();
        var db = scope.ServiceProvider.GetRequiredService<Context>();
        using var serviceScope = _fixture.CreateServiceScope();
        var assessmentService = serviceScope.ServiceProvider.GetRequiredService<IAssessmentService>();

        var subjectId = await db.TeachingAssignments
            .Where(ta => ta.AssignmentId == _fixture.SeededTeachingAssignmentId)
            .Select(ta => ta.SubjectId)
            .SingleAsync();

        var subscription = await db.Subscriptions
            .Include(s => s.Plan)
            .Where(s => s.UserId == _fixture.SeededStudentUserId && s.Status == SubscriptionStatus.Active)
            .SingleAsync();

        var studentClass = await db.StudentClasses
            .Where(sc => sc.StudentId == _fixture.SeededStudentId && sc.IsActive)
            .SingleAsync();

        var originalPlanType = subscription.Plan.Type;
        var originalHasLiveClass = subscription.Plan.HasLiveClass;
        var originalEnrollmentType = studentClass.EnrollmentType;
        var originalAcademicYear = studentClass.AcademicYear;

        try
        {
            // 1. Active FullCurriculum subscription with HasLiveClass=false allows open exams & starting attempt
            subscription.Plan.Type = PlanType.FullCurriculum;
            subscription.Plan.HasLiveClass = false;
            await db.SaveChangesAsync();

            var (exam1, _) = await _fixture.SeedPublishedExamAsync(
                title: "EXM Eligibility Allowed",
                startTimeUtc: _fixture.FixedUtcNow.AddMinutes(-10),
                endTimeUtc: _fixture.FixedUtcNow.AddMinutes(50),
                durationMinutes: 60);

            var openExamsAllowed = await assessmentService.GetOpenExamsForStudentAsync(_fixture.SeededStudentUserId, subjectId);
            Assert.Contains(openExamsAllowed, e => e.ExamId == exam1.ExamId);

            var attempt = await assessmentService.StartExamAttemptAsync(_fixture.SeededStudentUserId, exam1.ExamId);
            Assert.Equal(exam1.ExamId, attempt.ExamId);

            // 2. Empty active PerSubject subscription is denied on a second seeded exam
            var (exam2, _) = await _fixture.SeedPublishedExamAsync(
                title: "EXM Eligibility Denied",
                startTimeUtc: _fixture.FixedUtcNow.AddMinutes(-10),
                endTimeUtc: _fixture.FixedUtcNow.AddMinutes(50),
                durationMinutes: 60);

            subscription.Plan.Type = PlanType.PerSubject;
            await db.SaveChangesAsync();

            var openExamsPerSubjectSub = await assessmentService.GetOpenExamsForStudentAsync(_fixture.SeededStudentUserId, subjectId);
            Assert.DoesNotContain(openExamsPerSubjectSub, e => e.ExamId == exam2.ExamId);
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                assessmentService.StartExamAttemptAsync(_fixture.SeededStudentUserId, exam2.ExamId));

            // 3. Restore broad plan, set PerSubject placement without subjects -> denied
            subscription.Plan.Type = PlanType.FullCurriculum;
            studentClass.EnrollmentType = EnrollmentType.PerSubject;
            await db.SaveChangesAsync();

            var openExamsPerSubjectPlacement = await assessmentService.GetOpenExamsForStudentAsync(_fixture.SeededStudentUserId, subjectId);
            Assert.DoesNotContain(openExamsPerSubjectPlacement, e => e.ExamId == exam2.ExamId);
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                assessmentService.StartExamAttemptAsync(_fixture.SeededStudentUserId, exam2.ExamId));

            // 4. Restore FullClass placement, shift to wrong academic year -> denied
            studentClass.EnrollmentType = EnrollmentType.FullClass;
            studentClass.AcademicYear = originalAcademicYear - 1;
            await db.SaveChangesAsync();

            var openExamsWrongYear = await assessmentService.GetOpenExamsForStudentAsync(_fixture.SeededStudentUserId, subjectId);
            Assert.DoesNotContain(openExamsWrongYear, e => e.ExamId == exam2.ExamId);
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                assessmentService.StartExamAttemptAsync(_fixture.SeededStudentUserId, exam2.ExamId));
        }
        finally
        {
            subscription.Plan.Type = originalPlanType;
            subscription.Plan.HasLiveClass = originalHasLiveClass;
            studentClass.EnrollmentType = originalEnrollmentType;
            studentClass.AcademicYear = originalAcademicYear;
            await db.SaveChangesAsync();
        }
    }
}
