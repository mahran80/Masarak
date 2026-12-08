using Masarak.Application.Interfaces;
using Masarak.Domain.Entities;
using Masarak.Domain.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Masarak.Infrastructure.Messaging
{
    /// <summary>
    /// Shared logic for recalculating student performance.
    /// </summary>
    internal static class PerformanceRecalculator
    {
        private const int ProjectionLockTimeoutMs = 10_000;

        internal static string NormalizeAcademicYear(string? academicYear)
        {
            if (string.IsNullOrWhiteSpace(academicYear))
                return string.Empty;

            var trimmed = academicYear.Trim();
            if (int.TryParse(trimmed, out var singleYear))
                return singleYear.ToString();

            var dashIndex = trimmed.IndexOf('-');
            if (dashIndex > 0)
            {
                var startPart = trimmed[..dashIndex].Trim();
                var endPart = trimmed[(dashIndex + 1)..].Trim();
                if (int.TryParse(startPart, out var startYear) &&
                    int.TryParse(endPart, out var endYear) &&
                    endYear == startYear + 1)
                {
                    return startYear.ToString();
                }
            }

            return trimmed;
        }

        public static async Task RecalculateForStudentAsync(
            Persistence.Context context,
            IStudentPerformanceRepository performanceRepo,
            int studentUserId, int subjectId, int classId, string academicYear, CancellationToken ct)
        {
            if (context.Database.IsSqlServer())
            {
                await Persistence.SqlLockTimeoutExecutor.ExecuteWithBoundedLockTimeoutAsync(
                    context,
                    async tx =>
                    {
                        var student = await context.Students
                            .FromSqlInterpolated(
                                $"SELECT * FROM students WITH (UPDLOCK, ROWLOCK) WHERE UserId = {studentUserId}")
                            .FirstOrDefaultAsync(ct);

                        if (student == null || student.UserId != studentUserId)
                        {
                            await tx.RollbackAsync(ct);
                            return true;
                        }

                        await RecalculateCoreAsync(
                            context, performanceRepo, student, subjectId, classId, academicYear, ct);
                        await tx.CommitAsync(ct);
                        return true;
                    },
                    ct,
                    lockTimeoutMs: ProjectionLockTimeoutMs);
                return;
            }

            var nonSqlStudent = await context.Students
                .FirstOrDefaultAsync(s => s.UserId == studentUserId, ct);
            if (nonSqlStudent == null) return;

            await RecalculateCoreAsync(
                context, performanceRepo, nonSqlStudent, subjectId, classId, academicYear, ct);
        }

        private static async Task RecalculateCoreAsync(
            Persistence.Context context,
            IStudentPerformanceRepository performanceRepo,
            Student student,
            int subjectId,
            int classId,
            string academicYear,
            CancellationToken ct)
        {

            var normalizedYear = NormalizeAcademicYear(academicYear);
            var hasTargetYear = int.TryParse(normalizedYear, out var targetYear);
            var nowUtc = DateTime.UtcNow;

            var examsQuery = context.StudentExams
                .Include(se => se.Exam).ThenInclude(e => e.TeachingAssignment)
                .Where(se => se.StudentId == student.StudentId &&
                             se.Exam.TeachingAssignment.SubjectId == subjectId &&
                             se.Exam.TeachingAssignment.ClassId == classId &&
                             se.Exam.EndTime <= nowUtc &&
                             se.Status == Masarak.Domain.Enums.StudentExamStatus.Graded);

            if (hasTargetYear)
            {
                examsQuery = examsQuery.Where(se => se.Exam.TeachingAssignment.AcademicYear == targetYear);
            }

            var exams = await examsQuery.ToListAsync(ct);

            var submissionsQuery = context.Submissions
                .Include(s => s.Assignment).ThenInclude(a => a.TeachingAssignment)
                .Where(s => s.StudentId == student.StudentId &&
                            s.Assignment.TeachingAssignment.SubjectId == subjectId &&
                            s.Assignment.TeachingAssignment.ClassId == classId &&
                            s.Status == Masarak.Domain.Enums.SubmissionStatus.Graded);

            if (hasTargetYear)
            {
                submissionsQuery = submissionsQuery.Where(s => s.Assignment.TeachingAssignment.AcademicYear == targetYear);
            }

            var submissions = await submissionsQuery.ToListAsync(ct);

            var performance = await performanceRepo.GetByStudentSubjectClassAsync(student.StudentId, subjectId, normalizedYear, ct);
            if (performance == null)
            {
                performance = new StudentPerformance
                {
                    StudentId = student.StudentId,
                    SubjectId = subjectId,
                    ClassId = classId,
                    AcademicYear = normalizedYear
                };
            }

            var assignmentsQuery = context.Assignments
                .Where(a => a.TeachingAssignment.SubjectId == subjectId &&
                            a.TeachingAssignment.ClassId == classId &&
                            a.Status == Masarak.Domain.Enums.AssignmentStatus.Published);

            if (hasTargetYear)
            {
                assignmentsQuery = assignmentsQuery.Where(a => a.TeachingAssignment.AcademicYear == targetYear);
            }

            var totalAssignments = await assignmentsQuery.CountAsync(ct);

            performance.Recalculate(exams, submissions, totalAssignments);
            await performanceRepo.UpsertAsync(performance, ct);
        }
    }

    /// <summary>
    /// Consumes ExamFullyGradedEvent to recalculate student performance.
    /// </summary>
    public class ExamGradedConsumer : IConsumer<ExamFullyGradedEvent>
    {
        private readonly IStudentPerformanceRepository _performanceRepo;
        private readonly Persistence.Context _context;
        private readonly ILogger<ExamGradedConsumer> _logger;

        public ExamGradedConsumer(
            IStudentPerformanceRepository performanceRepo,
            Persistence.Context context,
            ILogger<ExamGradedConsumer> logger)
        {
            _performanceRepo = performanceRepo;
            _context = context;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<ExamFullyGradedEvent> context)
        {
            _logger.LogInformation("Recalculating performance for Student {StudentUserId} after StudentExam {StudentExamId} graded.",
                context.Message.StudentUserId, context.Message.StudentExamId);

            var studentExam = await _context.StudentExams
                .Include(se => se.Exam).ThenInclude(e => e.TeachingAssignment)
                .FirstOrDefaultAsync(se => se.StudentExamId == context.Message.StudentExamId, context.CancellationToken);

            var teachingAssignment = studentExam?.Exam?.TeachingAssignment;
            if (teachingAssignment == null)
            {
                _logger.LogWarning("Cannot recalculate performance for StudentExam {StudentExamId}: TeachingAssignment not found.",
                    context.Message.StudentExamId);
                return;
            }

            await PerformanceRecalculator.RecalculateForStudentAsync(
                _context, _performanceRepo,
                context.Message.StudentUserId,
                teachingAssignment.SubjectId,
                teachingAssignment.ClassId,
                teachingAssignment.AcademicYear.ToString(),
                context.CancellationToken);
        }
    }

    /// <summary>
    /// Consumes AssignmentGradedEvent to recalculate student performance.
    /// </summary>
    public class AssignmentGradedConsumer : IConsumer<AssignmentGradedEvent>
    {
        private readonly IStudentPerformanceRepository _performanceRepo;
        private readonly Persistence.Context _context;
        private readonly ILogger<AssignmentGradedConsumer> _logger;

        public AssignmentGradedConsumer(
            IStudentPerformanceRepository performanceRepo,
            Persistence.Context context,
            ILogger<AssignmentGradedConsumer> logger)
        {
            _performanceRepo = performanceRepo;
            _context = context;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<AssignmentGradedEvent> context)
        {
            _logger.LogInformation("Recalculating performance for Student {StudentUserId} after Submission {SubmissionId} graded.",
                context.Message.StudentUserId, context.Message.SubmissionId);

            var submission = await _context.Submissions
                .Include(s => s.Assignment).ThenInclude(a => a.TeachingAssignment)
                .FirstOrDefaultAsync(s => s.SubmissionId == context.Message.SubmissionId, context.CancellationToken);

            var teachingAssignment = submission?.Assignment?.TeachingAssignment;
            if (teachingAssignment == null)
            {
                _logger.LogWarning("Cannot recalculate performance for Submission {SubmissionId}: TeachingAssignment not found.",
                    context.Message.SubmissionId);
                return;
            }

            await PerformanceRecalculator.RecalculateForStudentAsync(
                _context, _performanceRepo,
                context.Message.StudentUserId,
                teachingAssignment.SubjectId,
                teachingAssignment.ClassId,
                teachingAssignment.AcademicYear.ToString(),
                context.CancellationToken);
        }
    }
}
