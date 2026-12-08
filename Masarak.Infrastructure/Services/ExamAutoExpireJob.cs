using Masarak.Application.Interfaces;
using Masarak.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Masarak.Infrastructure.Services
{
    /// <summary>
    /// Background service that periodically sweeps for StudentExam attempts 
    /// where ExpiresAt has passed but Status is still InProgress.
    /// It auto-submits them and triggers grading.
    /// </summary>
    public class ExamAutoExpireJob : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ExamAutoExpireJob> _logger;
        private readonly TimeProvider _timeProvider;

        public ExamAutoExpireJob(
            IServiceProvider serviceProvider,
            ILogger<ExamAutoExpireJob> logger,
            TimeProvider? timeProvider = null)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _timeProvider = timeProvider ?? TimeProvider.System;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ExamAutoExpireJob is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessExpiredExamsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred executing ExamAutoExpireJob.");
                }

                // Wait 5 minutes before next sweep (spec requirement)
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }

            _logger.LogInformation("ExamAutoExpireJob is stopping.");
        }

        public async Task ProcessExpiredExamsAsync(CancellationToken ct = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<Masarak.Infrastructure.Persistence.Context>();
            
            var now = _timeProvider.GetUtcNow().UtcDateTime;

            // 1. Auto-close published Exams whose EndTime has passed
            var expiredParentExams = await dbContext.Exams
                .Where(e => e.Status == ExamStatus.Published && e.EndTime < now)
                .ToListAsync(ct);
            foreach (var exam in expiredParentExams)
            {
                exam.Close();
                _logger.LogInformation($"Auto-closed Exam {exam.ExamId} as its deadline has passed.");
            }

            // 2. Auto-close published Assignments whose DueDate has passed
            var expiredAssignments = await dbContext.Assignments
                .Where(a => a.Status == AssignmentStatus.Published && a.DueDate < now)
                .ToListAsync(ct);
            foreach (var assignment in expiredAssignments)
            {
                assignment.Close();
                _logger.LogInformation($"Auto-closed Assignment {assignment.AssignmentId} as its deadline has passed.");
            }

            if (expiredParentExams.Count + expiredAssignments.Count > 0)
            {
                await dbContext.SaveChangesAsync(ct);
            }

            // 3. Auto-expire Student Exam Attempts (deterministic up-to-100 due IDs, fresh scope per ID)
            var dueAttemptIds = await dbContext.StudentExams
                .Where(se => se.Status == StudentExamStatus.InProgress && se.ExpiresAt <= now)
                .OrderBy(se => se.ExpiresAt)
                .ThenBy(se => se.StudentExamId)
                .Select(se => se.StudentExamId)
                .Take(100)
                .ToListAsync(ct);

            if (dueAttemptIds.Count == 0) return;

            _logger.LogInformation($"Found {dueAttemptIds.Count} expired student exam attempts to auto-submit.");

            foreach (var studentExamId in dueAttemptIds)
            {
                try
                {
                    using var attemptScope = _serviceProvider.CreateScope();
                    var assessmentService = attemptScope.ServiceProvider.GetRequiredService<IAssessmentService>();
                    await assessmentService.ExpireExamAttemptAsync(studentExamId, ct);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error auto-expiring StudentExam {StudentExamId}.", studentExamId);
                }
            }
        }
    }
}
