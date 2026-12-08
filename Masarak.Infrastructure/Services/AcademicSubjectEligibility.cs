using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Masarak.Infrastructure.Services
{
    public static class AcademicSubjectEligibility
    {
        private static IQueryable<TeachingAssignment> BuildEligibleQuery(
            IQueryable<TeachingAssignment> source,
            Context context,
            int studentUserId,
            int studentId,
            int academicYear,
            DateTime utcNow,
            bool requireLiveClass)
        {
            return source
                .AsNoTracking()
                .Where(ta => ta.AcademicYear == academicYear &&
                             context.StudentClasses.Any(sc =>
                                 sc.StudentId == studentId &&
                                 sc.Student.UserId == studentUserId &&
                                 sc.ClassId == ta.ClassId &&
                                 sc.AcademicYear == academicYear &&
                                 sc.IsActive &&
                                 (sc.EnrollmentType != EnrollmentType.PerSubject ||
                                  sc.StudentClassSubjects.Any(scs => scs.SubjectId == ta.SubjectId))) &&
                             context.Subscriptions.Any(s =>
                                 s.UserId == studentUserId &&
                                 s.Status == SubscriptionStatus.Active &&
                                 s.StartDate <= utcNow &&
                                 s.EndDate >= utcNow &&
                                 s.Plan.IsActive &&
                                 (!requireLiveClass || s.Plan.HasLiveClass) &&
                                 (s.Plan.Type == PlanType.FullCurriculum ||
                                  s.Plan.Type == PlanType.Monthly ||
                                  (s.Plan.Type == PlanType.PerSubject &&
                                   s.SubscriptionSubjects.Any(ss => ss.SubjectId == ta.SubjectId)))));
        }

        public static IQueryable<TeachingAssignment> EligibleTeachingAssignments(
            Context context,
            int studentUserId,
            int studentId,
            int academicYear,
            DateTime utcNow,
            bool requireLiveClass = false)
        {
            return BuildEligibleQuery(
                context.TeachingAssignments.Where(ta => ta.IsActive),
                context,
                studentUserId,
                studentId,
                academicYear,
                utcNow,
                requireLiveClass);
        }

        public static Task<bool> HasEligibilityAsync(
            Context context,
            int studentUserId,
            int studentId,
            int classId,
            int subjectId,
            int academicYear,
            DateTime utcNow,
            bool requireLiveClass = false,
            CancellationToken ct = default)
        {
            return BuildEligibleQuery(
                    context.TeachingAssignments.Where(ta => ta.ClassId == classId && ta.SubjectId == subjectId),
                    context,
                    studentUserId,
                    studentId,
                    academicYear,
                    utcNow,
                    requireLiveClass)
                .AnyAsync(ct);
        }
    }
}
