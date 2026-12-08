using System.Globalization;
using Masarak.Application.DTOs;
using Masarak.Application.Exceptions;
using Masarak.Application.Interfaces;
using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Domain.Services;
using Masarak.Domain.Events;
using Masarak.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MassTransit;

namespace Masarak.Infrastructure.Services
{
    public class AssessmentService : IAssessmentService
    {
        private readonly IAssignmentRepository _assignmentRepo;
        private readonly IExamRepository _examRepo;
        private readonly IStudentExamRepository _studentExamRepo;
        private readonly ISubmissionRepository _submissionRepo;
        private readonly IStudentPerformanceRepository _performanceRepo;
        private readonly ITeachingAssignmentRepository _teachingAssignmentRepo;
        private readonly IStudentClassRepository _studentClassRepo;
        private readonly IFileStorageService _fileStorage;
        private readonly IParentStudentLinkRepository _parentLinkRepo;
        private readonly ISubscriptionAccessService _accessService;
        private readonly Context _context;
        private readonly AutoGradingService _autoGradingService;
        private readonly ExamTimerEnforcer _timerEnforcer;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly TimeProvider _timeProvider;
        private readonly IServiceScopeFactory? _scopeFactory;

        public AssessmentService(
            IAssignmentRepository assignmentRepo,
            IExamRepository examRepo,
            IStudentExamRepository studentExamRepo,
            ISubmissionRepository submissionRepo,
            IStudentPerformanceRepository performanceRepo,
            ITeachingAssignmentRepository teachingAssignmentRepo,
            IStudentClassRepository studentClassRepo,
            IFileStorageService fileStorage,
            IParentStudentLinkRepository parentLinkRepo,
            ISubscriptionAccessService accessService,
            Context context,
            IPublishEndpoint publishEndpoint,
            TimeProvider? timeProvider = null,
            IServiceScopeFactory? scopeFactory = null)
        {
            _assignmentRepo = assignmentRepo;
            _examRepo = examRepo;
            _studentExamRepo = studentExamRepo;
            _submissionRepo = submissionRepo;
            _performanceRepo = performanceRepo;
            _teachingAssignmentRepo = teachingAssignmentRepo;
            _studentClassRepo = studentClassRepo;
            _fileStorage = fileStorage;
            _parentLinkRepo = parentLinkRepo;
            _accessService = accessService;
            _context = context;
            _publishEndpoint = publishEndpoint;
            _timeProvider = timeProvider ?? TimeProvider.System;
            _scopeFactory = scopeFactory;
            _autoGradingService = new AutoGradingService();
            _timerEnforcer = new ExamTimerEnforcer();
        }

        private DateTime UtcNow => _timeProvider.GetUtcNow().UtcDateTime;

        private async Task<T> ExecuteWithExamLockAsync<T>(int examId, Func<Task<T>> action, CancellationToken ct)
        {
            return await SqlLockTimeoutExecutor.ExecuteWithBoundedLockTimeoutAsync(_context, async tx =>
            {
                await _context.Exams
                    .FromSqlInterpolated($"SELECT * FROM [exams] WITH (UPDLOCK, ROWLOCK) WHERE [ExamId] = {examId}")
                    .FirstOrDefaultAsync(ct);

                var result = await action();
                await SqlLockTimeoutExecutor.CommitTransactionAsync(tx, ct);
                return result;
            }, ct);
        }

        private Task ExecuteWithExamLockAsync(int examId, Func<Task> action, CancellationToken ct)
            => ExecuteWithExamLockAsync<object?>(examId, async () =>
            {
                await action();
                return null;
            }, ct);

        // ── Helper ──────────────────────────────────────────────────────────
        private async Task ValidateTeacherOwnsTeachingAssignmentAsync(int teacherUserId, int teachingAssignmentId)
        {
            var ta = await _teachingAssignmentRepo.GetByIdWithDetailsAsync(teachingAssignmentId);
            if (ta == null) throw new KeyNotFoundException("Teaching assignment not found.");
            if (ta.Teacher.UserId != teacherUserId)
                throw new UnauthorizedAccessException("You do not have access to this teaching assignment.");
        }

        private async Task ValidateTeacherOwnsAssignmentAsync(int teacherUserId, int assignmentId)
        {
            var assignment = await _assignmentRepo.GetByIdAsync(assignmentId);
            if (assignment == null) throw new KeyNotFoundException("Assignment not found.");
            
            // To safely check teacher, we need the TeachingAssignment loaded. Let's make sure it's loaded.
            var ta = await _teachingAssignmentRepo.GetByIdWithDetailsAsync(assignment.AssignmentRef);
            if (ta == null || ta.Teacher.UserId != teacherUserId)
                throw new UnauthorizedAccessException("You do not have access to this assignment.");
        }

        private async Task ValidateTeacherOwnsExamAsync(int teacherUserId, int examId)
        {
            var exam = await _examRepo.GetByIdWithQuestionsAsync(examId);
            if (exam == null) throw new KeyNotFoundException("Exam not found.");
            
            var ta = await _teachingAssignmentRepo.GetByIdWithDetailsAsync(exam.AssignmentId);
            if (ta == null || ta.Teacher.UserId != teacherUserId)
                throw new UnauthorizedAccessException("You do not have access to this exam.");
        }

        private async Task<int> GetStudentIdAsync(int userId, CancellationToken ct)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId, ct);
            if (student == null) throw new KeyNotFoundException("Student not found.");
            return student.StudentId;
        }

        private Task<bool> HasExamEligibilityAsync(int studentUserId, int studentId, int classId, int subjectId, int academicYear, CancellationToken ct)
            => AcademicSubjectEligibility.HasEligibilityAsync(
                _context,
                studentUserId,
                studentId,
                classId,
                subjectId,
                academicYear,
                UtcNow,
                requireLiveClass: false,
                ct);

        private async Task EnsureExamEligibilityAsync(int studentUserId, int studentId, Exam? exam, CancellationToken ct)
        {
            if (exam == null)
                throw new UnauthorizedAccessException("Forbidden: Exam not found.");

            var ta = exam.TeachingAssignment ?? await _teachingAssignmentRepo.GetByIdWithDetailsAsync(exam.AssignmentId, ct);
            if (ta == null)
                throw new UnauthorizedAccessException("Forbidden: Exam is missing a valid teaching assignment.");

            if (!await HasExamEligibilityAsync(studentUserId, studentId, ta.ClassId, ta.SubjectId, ta.AcademicYear, ct))
                throw new UnauthorizedAccessException("Forbidden: Student is not eligible for this exam.");
        }

        // ── Teacher: Assignments ──────────────────────────────────────────────

        public async Task<AssignmentDto> CreateAssignmentAsync(int teacherUserId, CreateAssignmentRequest request, CancellationToken ct = default)
        {
            await ValidateTeacherOwnsTeachingAssignmentAsync(teacherUserId, request.TeachingAssignmentId);

            var assignment = Assignment.Create(
                request.TeachingAssignmentId,
                request.LessonId,
                request.Title,
                request.Instructions,
                request.DueDate,
                request.MaxScore
            );

            await _assignmentRepo.AddAsync(assignment, ct);

            var saved = await _assignmentRepo.GetByIdAsync(assignment.AssignmentId, ct);
            return MapToAssignmentDto(saved!);
        }

        public async Task PublishAssignmentAsync(int teacherUserId, int assignmentId, CancellationToken ct = default)
        {
            await ValidateTeacherOwnsAssignmentAsync(teacherUserId, assignmentId);
            var assignment = await _assignmentRepo.GetByIdAsync(assignmentId, ct);
            assignment!.Publish();
            await _assignmentRepo.UpdateAsync(assignment, ct);
        }

        public async Task CloseAssignmentAsync(int teacherUserId, int assignmentId, CancellationToken ct = default)
        {
            await ValidateTeacherOwnsAssignmentAsync(teacherUserId, assignmentId);
            var assignment = await _assignmentRepo.GetByIdAsync(assignmentId, ct);
            assignment!.Close();
            await _assignmentRepo.UpdateAsync(assignment, ct);
        }

        public async Task<IEnumerable<AssignmentDto>> GetTeacherAssignmentsAsync(int teacherUserId, int teachingAssignmentId, CancellationToken ct = default)
        {
            await ValidateTeacherOwnsTeachingAssignmentAsync(teacherUserId, teachingAssignmentId);
            var assignments = await _assignmentRepo.GetByTeachingAssignmentIdAsync(teachingAssignmentId, ct);
            return assignments.Select(MapToAssignmentDto);
        }

        public async Task<IEnumerable<SubmissionDetailDto>> GetSubmissionsForAssignmentAsync(int teacherUserId, int assignmentId, CancellationToken ct = default)
        {
            await ValidateTeacherOwnsAssignmentAsync(teacherUserId, assignmentId);
            var submissions = await _submissionRepo.GetByAssignmentIdAsync(assignmentId, ct);
            var assignment = await _assignmentRepo.GetByIdAsync(assignmentId, ct);
            var maxScore = assignment?.MaxScore ?? 100;
            
            return submissions.Select(s => new SubmissionDetailDto(
                s.SubmissionId,
                s.StudentId,
                $"{s.Student.User?.FullName ?? "Unknown"}",
                s.Status,
                s.Score,
                s.SubmittedAt,
                s.FileBlobName != null,
                maxScore
            ));
        }

        public async Task<SubmissionDto> GradeSubmissionAsync(int teacherUserId, int submissionId, GradeSubmissionRequest request, CancellationToken ct = default)
        {
            var submission = await _submissionRepo.GetByIdAsync(submissionId, ct);
            if (submission == null) throw new KeyNotFoundException("Submission not found.");
            await ValidateTeacherOwnsAssignmentAsync(teacherUserId, submission.AssignmentId);

            if (request.MarksAwarded > submission.Assignment.MaxScore)
                throw new InvalidOperationException("Marks awarded cannot exceed maximum score.");

            submission.Grade(request.MarksAwarded, request.Feedback);
            await _submissionRepo.UpdateAsync(submission, ct);

            // Fetch missing info for event
            var assignment = await _assignmentRepo.GetByIdAsync(submission.AssignmentId, ct);
            
            await _publishEndpoint.Publish(new AssignmentGradedEvent(
                submission.SubmissionId, 
                submission.Student.UserId, 
                assignment!.TeachingAssignment.SubjectId, 
                assignment!.TeachingAssignment.ClassId), ct);

            return new SubmissionDto(
                submission.SubmissionId,
                submission.AssignmentId,
                submission.Status,
                submission.SubmittedAt,
                submission.Score,
                submission.Feedback,
                null
            );
        }

        public async Task<string> GetSubmissionFileDownloadUrlAsync(int teacherUserId, int submissionId, CancellationToken ct = default)
        {
            var submission = await _submissionRepo.GetByIdAsync(submissionId, ct);
            if (submission == null) throw new KeyNotFoundException("Submission not found.");
            await ValidateTeacherOwnsAssignmentAsync(teacherUserId, submission.AssignmentId);

            if (string.IsNullOrEmpty(submission.FileBlobName))
                throw new InvalidOperationException("No file attached to this submission.");

            return await _fileStorage.GenerateSignedDownloadUrlAsync(submission.FileBlobName, "assignments", TimeSpan.FromMinutes(60), ct);
        }

        // ── Teacher: Exams ────────────────────────────────────────────────────

        private static DateTime NormalizeToUtc(DateTime value, string paramName)
        {
            if (value.Kind == DateTimeKind.Unspecified)
                throw new ArgumentException($"{paramName} must include a timezone offset or UTC 'Z' suffix.", paramName);

            return value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime();
        }

        private static void EnsureSupportedQuestionType(QuestionType type)
        {
            if (type == QuestionType.FileUpload)
                throw new InvalidOperationException("FileUpload questions are not supported.");
        }

        public async Task<ExamDto> CreateExamAsync(int teacherUserId, CreateExamRequest request, CancellationToken ct = default)
        {
            await ValidateTeacherOwnsTeachingAssignmentAsync(teacherUserId, request.TeachingAssignmentId);

            var startTimeUtc = NormalizeToUtc(request.StartTime, nameof(request.StartTime));
            var endTimeUtc = NormalizeToUtc(request.EndTime, nameof(request.EndTime));

            var exam = Exam.Create(
                request.TeachingAssignmentId,
                request.LessonId,
                request.Title,
                request.Instructions,
                startTimeUtc,
                endTimeUtc,
                request.DurationMinutes
            );

            await _examRepo.AddAsync(exam, ct);
            return MapToExamDto(exam);
        }

        public async Task<QuestionDto> AddQuestionToExamAsync(int teacherUserId, int examId, AddQuestionRequest request, CancellationToken ct = default)
        {
            return await ExecuteWithExamLockAsync(examId, async () =>
            {
                var exam = await _examRepo.GetByIdWithQuestionsAsync(examId, ct);
                if (exam == null) throw new KeyNotFoundException("Exam not found.");
                if (exam.TeachingAssignment.Teacher.UserId != teacherUserId)
                    throw new UnauthorizedAccessException();
                if (exam.Status == ExamStatus.Closed)
                    throw new InvalidOperationException("Cannot add questions to a closed exam.");
                if (await _context.StudentExams.AnyAsync(se => se.ExamId == examId, ct))
                    throw new InvalidOperationException("Cannot modify exam questions once a student attempt exists.");
                EnsureSupportedQuestionType(request.Type);

                var question = new Question
                {
                    ExamId = examId,
                    Type = request.Type,
                    QuestionText = request.Text,
                    Marks = request.Marks,
                    Difficulty = request.Difficulty,
                    OrderNum = request.Order,
                    CorrectAns = request.CorrectAnswer,
                    ImageUrl = request.ImageUrl
                };

                if (request.Options != null)
                {
                    foreach (var opt in request.Options)
                    {
                        question.Options.Add(new QuestionOption
                        {
                            Label = opt.Label.Length > 0 ? opt.Label[0] : 'A',
                            Text = opt.Text
                        });
                    }
                }

                exam.Questions.Add(question);
                exam.RecalculateTotalMarks();
                await _examRepo.UpdateAsync(exam, ct);

                return MapToQuestionDto(question, includeCorrectAnswer: true);
            }, ct);
        }

        public async Task<QuestionDto> UpdateQuestionAsync(int teacherUserId, int questionId, UpdateQuestionRequest request, CancellationToken ct = default, int? expectedExamId = null)
        {
            var examId = await _context.Questions
                .Where(q => q.QuestionId == questionId && q.ExamId != null)
                .Select(q => q.ExamId!.Value)
                .FirstOrDefaultAsync(ct);
            if (examId == 0) throw new KeyNotFoundException("Question or Exam not found.");

            return await ExecuteWithExamLockAsync(examId, async () =>
            {
                var exam = await _context.Exams.Include(e => e.TeachingAssignment).ThenInclude(ta => ta.Teacher)
                                               .Include(e => e.Questions).ThenInclude(q => q.Options)
                                               .FirstOrDefaultAsync(e => e.ExamId == examId && e.Questions.Any(q => q.QuestionId == questionId), ct);
                if (exam == null) throw new KeyNotFoundException("Question or Exam not found.");
                if (exam.TeachingAssignment.Teacher.UserId != teacherUserId) throw new UnauthorizedAccessException();
                if (expectedExamId.HasValue && exam.ExamId != expectedExamId.Value)
                    throw new KeyNotFoundException("Question or Exam not found.");
                if (exam.Status == ExamStatus.Closed) throw new InvalidOperationException("Cannot modify closed exam.");
                if (await _context.StudentExams.AnyAsync(se => se.ExamId == exam.ExamId, ct))
                    throw new InvalidOperationException("Cannot modify exam questions once a student attempt exists.");
                EnsureSupportedQuestionType(request.Type);

                var question = exam.Questions.First(q => q.QuestionId == questionId);
                question.Type = request.Type;
                question.QuestionText = request.Text;
                question.Marks = request.Marks;
                question.Difficulty = request.Difficulty;
                question.OrderNum = request.Order;
                question.CorrectAns = request.CorrectAnswer;
                question.ImageUrl = request.ImageUrl;

                question.Options.Clear();
                if (request.Options != null)
                {
                    foreach (var opt in request.Options)
                    {
                        question.Options.Add(new QuestionOption { Label = opt.Label.Length > 0 ? opt.Label[0] : 'A', Text = opt.Text });
                    }
                }
                exam.RecalculateTotalMarks();
                await _examRepo.UpdateAsync(exam, ct);
                return MapToQuestionDto(question, true);
            }, ct);
        }

        public async Task RemoveQuestionAsync(int teacherUserId, int questionId, CancellationToken ct = default, int? expectedExamId = null)
        {
            var examId = await _context.Questions
                .Where(q => q.QuestionId == questionId && q.ExamId != null)
                .Select(q => q.ExamId!.Value)
                .FirstOrDefaultAsync(ct);
            if (examId == 0) throw new KeyNotFoundException("Question or Exam not found.");

            await ExecuteWithExamLockAsync(examId, async () =>
            {
                var exam = await _context.Exams.Include(e => e.TeachingAssignment).ThenInclude(ta => ta.Teacher)
                                               .Include(e => e.Questions)
                                               .FirstOrDefaultAsync(e => e.ExamId == examId && e.Questions.Any(q => q.QuestionId == questionId), ct);
                if (exam == null) throw new KeyNotFoundException("Question or Exam not found.");
                if (exam.TeachingAssignment.Teacher.UserId != teacherUserId) throw new UnauthorizedAccessException();
                if (expectedExamId.HasValue && exam.ExamId != expectedExamId.Value)
                    throw new KeyNotFoundException("Question or Exam not found.");
                if (exam.Status == ExamStatus.Closed) throw new InvalidOperationException("Cannot modify closed exam.");
                if (await _context.StudentExams.AnyAsync(se => se.ExamId == exam.ExamId, ct))
                    throw new InvalidOperationException("Cannot modify exam questions once a student attempt exists.");

                var question = exam.Questions.First(q => q.QuestionId == questionId);
                exam.Questions.Remove(question);
                exam.RecalculateTotalMarks();
                await _examRepo.UpdateAsync(exam, ct);
            }, ct);
        }

        public async Task PublishExamAsync(int teacherUserId, int examId, CancellationToken ct = default)
        {
            await ExecuteWithExamLockAsync(examId, async () =>
            {
                var exam = await _examRepo.GetByIdWithQuestionsAsync(examId, ct);
                if (exam == null) throw new KeyNotFoundException("Exam not found.");
                if (exam.TeachingAssignment.Teacher.UserId != teacherUserId)
                    throw new UnauthorizedAccessException();
                if (exam.Questions.Any(q => q.Type == QuestionType.FileUpload))
                    throw new InvalidOperationException("Cannot publish an exam containing unsupported FileUpload questions.");

                exam.Publish();
                await _examRepo.UpdateAsync(exam, ct);
            }, ct);
        }

        public async Task CloseExamAsync(int teacherUserId, int examId, CancellationToken ct = default)
        {
            await ExecuteWithExamLockAsync(examId, async () =>
            {
                var exam = await _examRepo.GetByIdWithQuestionsAsync(examId, ct);
                if (exam == null) throw new KeyNotFoundException("Exam not found.");
                if (exam.TeachingAssignment.Teacher.UserId != teacherUserId)
                    throw new UnauthorizedAccessException();

                exam.Close();
                await _examRepo.UpdateAsync(exam, ct);
            }, ct);
        }

        public async Task<IEnumerable<ExamDto>> GetTeacherExamsAsync(int teacherUserId, int teachingAssignmentId, CancellationToken ct = default)
        {
            await ValidateTeacherOwnsTeachingAssignmentAsync(teacherUserId, teachingAssignmentId);
            var exams = await _examRepo.GetByTeachingAssignmentIdAsync(teachingAssignmentId, ct);
            return exams.Select(MapToExamDto);
        }

        public async Task<TeacherExamDetailDto> GetTeacherExamDetailAsync(int teacherUserId, int examId, CancellationToken ct = default)
        {
            var exam = await _examRepo.GetByIdWithQuestionsAsync(examId, ct);
            if (exam == null) throw new KeyNotFoundException("Exam not found.");

            var ta = exam.TeachingAssignment ?? await _teachingAssignmentRepo.GetByIdWithDetailsAsync(exam.AssignmentId, ct);
            if (ta == null || ta.Teacher.UserId != teacherUserId)
                throw new UnauthorizedAccessException("You do not have access to this exam.");

            return MapToTeacherExamDetailDto(exam);
        }

        // ── Question Bank ─────────────────────────────────────────────────────
        
        public async Task<IEnumerable<QuestionDto>> GetQuestionBankAsync(int teacherUserId, int subjectId, CancellationToken ct = default)
        {
            // Verify teacher has at least one active assignment for this subject
            var isTeachingSubject = await _context.TeachingAssignments
                .AnyAsync(ta => ta.Teacher.UserId == teacherUserId && ta.SubjectId == subjectId && ta.IsActive, ct);
            
            if (!isTeachingSubject)
                throw new UnauthorizedAccessException("You do not teach this subject.");

            // Ignore query filters to get questions with ExamId == null
            var bankQuestions = await _context.Questions
                .IgnoreQueryFilters()
                .Include(q => q.Options)
                .Where(q => q.SubjectId == subjectId && q.ExamId == null)
                .ToListAsync(ct);

            return bankQuestions.Select(q => MapToQuestionDto(q, includeCorrectAnswer: true));
        }

        public async Task<QuestionDto> AddQuestionToBankAsync(int teacherUserId, int subjectId, AddQuestionRequest request, CancellationToken ct = default)
        {
            var isTeachingSubject = await _context.TeachingAssignments
                .AnyAsync(ta => ta.Teacher.UserId == teacherUserId && ta.SubjectId == subjectId && ta.IsActive, ct);
            
            if (!isTeachingSubject)
                throw new UnauthorizedAccessException("You do not teach this subject.");
            EnsureSupportedQuestionType(request.Type);

            var question = new Question
            {
                ExamId = null, // Indicates it's in the bank
                SubjectId = subjectId,
                Type = request.Type,
                QuestionText = request.Text,
                Marks = request.Marks,
                Difficulty = request.Difficulty,
                OrderNum = request.Order,
                CorrectAns = request.CorrectAnswer,
                ImageUrl = request.ImageUrl
            };

            if (request.Options != null)
            {
                foreach (var opt in request.Options)
                {
                    question.Options.Add(new QuestionOption
                    {
                        Label = opt.Label.Length > 0 ? opt.Label[0] : 'A',
                        Text = opt.Text
                    });
                }
            }

            _context.Questions.Add(question);
            await _context.SaveChangesAsync(ct);
            // After saving, QuestionBankId might just be QuestionId itself for root bank questions, or we leave it null.
            // For now, leaving it null is fine, or setting it: question.QuestionBankId = question.QuestionId. Let's do that.
            question.QuestionBankId = question.QuestionId;
            await _context.SaveChangesAsync(ct);

            return MapToQuestionDto(question, includeCorrectAnswer: true);
        }

        public async Task<QuestionDto> UpdateBankQuestionAsync(int teacherUserId, int questionId, UpdateQuestionRequest request, CancellationToken ct = default, int? expectedSubjectId = null)
        {
            var question = await _context.Questions
                .IgnoreQueryFilters()
                .Include(q => q.Options)
                .FirstOrDefaultAsync(q => q.QuestionId == questionId && q.ExamId == null, ct);

            if (question == null) throw new KeyNotFoundException("Question not found in the bank.");

            var isTeachingSubject = await _context.TeachingAssignments
                .AnyAsync(ta => ta.Teacher.UserId == teacherUserId && ta.SubjectId == question.SubjectId && ta.IsActive, ct);
            
            if (!isTeachingSubject)
                throw new UnauthorizedAccessException("You do not teach this subject.");
            if (expectedSubjectId.HasValue && question.SubjectId != expectedSubjectId.Value)
                throw new KeyNotFoundException("Question not found in the bank.");
            EnsureSupportedQuestionType(request.Type);

            question.Type = request.Type;
            question.QuestionText = request.Text;
            question.Marks = request.Marks;
            question.Difficulty = request.Difficulty;
            question.OrderNum = request.Order;
            question.CorrectAns = request.CorrectAnswer;
            question.ImageUrl = request.ImageUrl;

            question.Options.Clear();
            if (request.Options != null)
            {
                foreach (var opt in request.Options)
                {
                    question.Options.Add(new QuestionOption { Label = opt.Label.Length > 0 ? opt.Label[0] : 'A', Text = opt.Text });
                }
            }

            await _context.SaveChangesAsync(ct);
            return MapToQuestionDto(question, includeCorrectAnswer: true);
        }

        public async Task RemoveBankQuestionAsync(int teacherUserId, int questionId, CancellationToken ct = default, int? expectedSubjectId = null)
        {
            var question = await _context.Questions
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(q => q.QuestionId == questionId && q.ExamId == null, ct);

            if (question == null) throw new KeyNotFoundException("Question not found in the bank.");

            var isTeachingSubject = await _context.TeachingAssignments
                .AnyAsync(ta => ta.Teacher.UserId == teacherUserId && ta.SubjectId == question.SubjectId && ta.IsActive, ct);
            
            if (!isTeachingSubject)
                throw new UnauthorizedAccessException("You do not teach this subject.");
            if (expectedSubjectId.HasValue && question.SubjectId != expectedSubjectId.Value)
                throw new KeyNotFoundException("Question not found in the bank.");

            // Hard delete the bank question. It won't cascade to exams because cloned questions in exams have ExamId != null and are separate records.
            // (Cloned questions only keep QuestionBankId as a reference, which will be nullified or left pointing to a deleted ID depending on FK config.
            // In our config, it's restrict, but QuestionBankId is not currently a strict FK, just a column).
            _context.Questions.Remove(question);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<QuestionDto>> AddQuestionsFromBankToExamAsync(int teacherUserId, int examId, AddQuestionsFromBankRequest request, CancellationToken ct = default)
        {
            return await ExecuteWithExamLockAsync(examId, async () =>
            {
                await ValidateTeacherOwnsExamAsync(teacherUserId, examId);
                var exam = await _examRepo.GetByIdWithQuestionsAsync(examId, ct);
                if (exam == null || exam.Status == ExamStatus.Closed)
                    throw new InvalidOperationException("Cannot add questions to a closed exam.");
                if (await _context.StudentExams.AnyAsync(se => se.ExamId == examId, ct))
                    throw new InvalidOperationException("Cannot modify exam questions once a student attempt exists.");

                if (request.QuestionBankIds == null || !request.QuestionBankIds.Any())
                    return Enumerable.Empty<QuestionDto>();

                var distinctIds = request.QuestionBankIds.Distinct().ToList();

                // Fetch the requested questions from the bank
                var bankQuestions = await _context.Questions
                    .IgnoreQueryFilters()
                    .Include(q => q.Options)
                    .Where(q => distinctIds.Contains(q.QuestionId) && q.ExamId == null)
                    .ToListAsync(ct);

                if (bankQuestions.Count != distinctIds.Count)
                    throw new KeyNotFoundException("One or more requested question bank items were not found.");

                if (bankQuestions.Any(bq => bq.SubjectId != exam.TeachingAssignment.SubjectId))
                    throw new InvalidOperationException("All cloned questions must belong to the exam's subject.");
                if (bankQuestions.Any(bq => bq.Type == QuestionType.FileUpload))
                    throw new InvalidOperationException("FileUpload questions are not supported.");

                var addedQuestions = new List<Question>();

                foreach (var bq in bankQuestions)
                {
                    var clonedQuestion = new Question
                    {
                        ExamId = examId,
                        QuestionBankId = bq.QuestionId, // Reference the original bank question
                        SubjectId = bq.SubjectId,
                        Type = bq.Type,
                        QuestionText = bq.QuestionText,
                        Marks = bq.Marks,
                        Difficulty = bq.Difficulty,
                        OrderNum = bq.OrderNum,
                        CorrectAns = bq.CorrectAns,
                        ImageUrl = bq.ImageUrl
                    };

                    foreach (var opt in bq.Options)
                    {
                        clonedQuestion.Options.Add(new QuestionOption
                        {
                            Label = opt.Label,
                            Text = opt.Text
                        });
                    }

                    exam.Questions.Add(clonedQuestion);
                    addedQuestions.Add(clonedQuestion);
                }

                exam.RecalculateTotalMarks();
                await _examRepo.UpdateAsync(exam, ct);

                return addedQuestions.Select(q => MapToQuestionDto(q, includeCorrectAnswer: true));
            }, ct);
        }

        // ── Teacher: Grading Dashboard ────────────────────────────────────────

        private static bool HasNonBlankManualContent(StudentAnswer answer)
            => !string.IsNullOrWhiteSpace(answer.AnswerText)
               || !string.IsNullOrWhiteSpace(answer.SelectedOptionId)
               || !string.IsNullOrWhiteSpace(answer.FileBlobName)
               || !string.IsNullOrWhiteSpace(answer.FileUrl);

        public async Task<PendingGradingDashboardDto> GetPendingGradingDashboardAsync(int teacherUserId, CancellationToken ct = default)
        {
            var pendingExams = await _studentExamRepo.GetPendingManualGradingForTeacherAsync(teacherUserId, ct);
            
            int totalExams = pendingExams.Sum(e => e.StudentAnswers.Count(a => a.GradingStatus == AnswerGradingStatus.PendingReview && HasNonBlankManualContent(a)));
            var examSummaries = pendingExams
                .Select(e => new PendingExamSummaryDto(
                    e.StudentExamId, 
                    e.Exam.Title + " - " + (e.Student?.User?.FullName ?? "Student"), 
                    e.StudentAnswers.Count(a => a.GradingStatus == AnswerGradingStatus.PendingReview && HasNonBlankManualContent(a)),
                    e.StudentExamId
                ));

            // Similarly for assignments
            var pendingAssignments = await _context.Submissions
                .Include(s => s.Assignment).ThenInclude(a => a.TeachingAssignment)
                .Where(s => s.Assignment.TeachingAssignment.Teacher.UserId == teacherUserId && s.Status == SubmissionStatus.Submitted)
                .ToListAsync(ct);

            int totalSubs = pendingAssignments.Count;
            var subSummaries = pendingAssignments.GroupBy(s => s.AssignmentId)
                .Select(g => new PendingAssignmentSummaryDto(g.Key, g.First().Assignment.Title, g.Count()));

            return new PendingGradingDashboardDto(totalExams, totalSubs, examSummaries, subSummaries);
        }

        public async Task<ExamGradingReviewDto> GetStudentAnswersForReviewAsync(int teacherUserId, int studentExamId, CancellationToken ct = default)
        {
            var studentExam = await _studentExamRepo.GetByIdWithAnswersAsync(studentExamId, ct);
            if (studentExam == null) throw new KeyNotFoundException("Student Exam not found.");
            await ValidateTeacherOwnsExamAsync(teacherUserId, studentExam.ExamId);

            var pendingAnswers = studentExam.StudentAnswers
                .Where(a => a.GradingStatus == AnswerGradingStatus.PendingReview && HasNonBlankManualContent(a))
                .Select(a => new PendingAnswerDto(
                    a.AnswerId,
                    a.QuestionId,
                    a.Question.QuestionText,
                    a.Question.Marks,
                    a.AnswerText,
                    null,
                    !string.IsNullOrWhiteSpace(a.FileBlobName)
                ));

            return new ExamGradingReviewDto(
                studentExam.StudentExamId, 
                studentExam.Student.User?.FullName ?? "Unknown", 
                studentExam.Exam.Title, 
                studentExam.TotalAutoScore ?? 0, 
                pendingAnswers
            );
        }

        public async Task<ExamAnswerAttachmentDto> GetStudentAnswerAttachmentAsync(int teacherUserId, int studentExamId, int answerId, CancellationToken ct = default)
        {
            var attempt = await _context.StudentExams
                .AsNoTracking()
                .Include(se => se.Exam)
                    .ThenInclude(e => e.TeachingAssignment)
                        .ThenInclude(ta => ta.Teacher)
                .FirstOrDefaultAsync(se => se.StudentExamId == studentExamId, ct);

            if (attempt == null)
                throw new KeyNotFoundException("Student exam attempt not found.");

            if (attempt.Exam?.TeachingAssignment?.Teacher == null ||
                attempt.Exam.TeachingAssignment.Teacher.UserId != teacherUserId)
            {
                throw new UnauthorizedAccessException("You do not have access to this exam.");
            }

            if (attempt.Status != StudentExamStatus.Submitted &&
                attempt.Status != StudentExamStatus.AutoExpired &&
                attempt.Status != StudentExamStatus.Graded)
            {
                throw new InvalidOperationException("Exam attempt is not in a reviewable state.");
            }

            var answer = await _context.StudentAnswers
                .AsNoTracking()
                .Include(a => a.Question)
                .FirstOrDefaultAsync(a => a.AnswerId == answerId && a.StudentExamId == attempt.StudentExamId, ct);

            if (answer == null)
                throw new KeyNotFoundException("Student answer not found.");

            if (answer.Question == null || answer.Question.ExamId != attempt.ExamId)
                throw new KeyNotFoundException("Answer does not belong to this exam.");

            if (string.IsNullOrWhiteSpace(answer.FileBlobName))
                throw new KeyNotFoundException("No attachment found for this answer.");

            try
            {
                var stream = await _fileStorage.OpenReadAsync(answer.FileBlobName, "exam-answers", ct);
                var extension = Path.GetExtension(answer.FileBlobName);
                var downloadName = string.IsNullOrEmpty(extension)
                    ? $"answer-{answer.AnswerId}"
                    : $"answer-{answer.AnswerId}{extension}";
                return new ExamAnswerAttachmentDto(stream, downloadName);
            }
            catch (FileNotFoundException ex)
            {
                throw new KeyNotFoundException("Attachment file not found.", ex);
            }
            catch (ArgumentException ex)
            {
                throw new InvalidOperationException("Attachment reference is invalid.", ex);
            }
        }

        public async Task GradeStudentAnswerAsync(int teacherUserId, int answerId, GradeStudentAnswerRequest request, CancellationToken ct = default)
        {
            var studentExamId = await _context.StudentAnswers
                .AsNoTracking()
                .Where(a => a.AnswerId == answerId)
                .Select(a => (int?)a.StudentExamId)
                .FirstOrDefaultAsync(ct);

            if (!studentExamId.HasValue)
                throw new KeyNotFoundException("Student answer not found.");

            ExamFullyGradedEvent? gradedEvent;
            try
            {
                gradedEvent = await SqlLockTimeoutExecutor.ExecuteWithBoundedLockTimeoutAsync(_context, async tx =>
                {

                    var attempt = await _context.StudentExams
                        .FromSqlInterpolated($"SELECT * FROM [student_exams] WITH (UPDLOCK, ROWLOCK) WHERE [StudentExamId] = {studentExamId.Value}")
                        .FirstOrDefaultAsync(ct);

                    if (attempt == null)
                        throw new KeyNotFoundException("Student exam attempt not found.");

                    var exam = await _examRepo.GetByIdWithQuestionsAsync(attempt.ExamId, ct);
                    if (exam == null)
                        throw new KeyNotFoundException("Exam not found.");

                    if (exam.TeachingAssignment?.Teacher == null || exam.TeachingAssignment.Teacher.UserId != teacherUserId)
                        throw new UnauthorizedAccessException();

                    if (attempt.Status != StudentExamStatus.Submitted &&
                        attempt.Status != StudentExamStatus.AutoExpired &&
                        attempt.Status != StudentExamStatus.Graded)
                    {
                        throw new InvalidOperationException("Exam attempt is not in a reviewable state.");
                    }

                    var answer = await _context.StudentAnswers
                        .Include(a => a.Question)
                        .FirstOrDefaultAsync(a => a.AnswerId == answerId && a.StudentExamId == attempt.StudentExamId, ct);

                    if (answer == null)
                        throw new KeyNotFoundException("Student answer not found.");

                    if (answer.Question == null || answer.Question.ExamId != attempt.ExamId)
                        throw new InvalidOperationException("Answer does not belong to this exam.");

                    if (answer.Question.IsAutoGraded)
                        throw new InvalidOperationException("Auto-graded questions cannot be manually graded.");

                    if (!HasNonBlankManualContent(answer))
                        throw new InvalidOperationException("Cannot manually grade a blank answer.");

                    if (request.MarksAwarded < 0 || request.MarksAwarded > answer.Question.Marks)
                        throw new InvalidOperationException("Marks awarded must be between 0 and the question's max marks.");

                    if (answer.GradingStatus == AnswerGradingStatus.ManuallyGraded)
                    {
                        if (answer.MarksAwarded == request.MarksAwarded)
                        {
                            await tx.CommitAsync(ct);
                            return (ExamFullyGradedEvent?)null;
                        }

                        throw new InvalidOperationException("Answer has already been graded with a different mark.");
                    }

                    if (attempt.Status == StudentExamStatus.Graded)
                        throw new InvalidOperationException("Exam attempt is already graded.");

                    answer.ManualGrade(request.MarksAwarded, request.Feedback);

                    var examAnswers = await _context.StudentAnswers
                        .Where(a => a.StudentExamId == attempt.StudentExamId)
                        .ToListAsync(ct);

                    ExamFullyGradedEvent? eventToPublish = null;
                    if (!examAnswers.Any(a => a.GradingStatus == AnswerGradingStatus.PendingReview && HasNonBlankManualContent(a)))
                    {
                        var manualScore = examAnswers
                            .Where(a => a.GradingStatus == AnswerGradingStatus.ManuallyGraded)
                            .Sum(a => a.MarksAwarded ?? 0);

                        attempt.FinalizeMixedGrading(manualScore);

                        var studentUserId = await _context.Students
                            .Where(s => s.StudentId == attempt.StudentId)
                            .Select(s => s.UserId)
                            .FirstOrDefaultAsync(ct);

                        eventToPublish = new ExamFullyGradedEvent(
                            attempt.StudentExamId,
                            studentUserId,
                            exam.TeachingAssignment.SubjectId,
                            exam.TeachingAssignment.ClassId);
                    }

                    await _context.SaveChangesAsync(ct);
                    await SqlLockTimeoutExecutor.CommitTransactionAsync(tx, ct);

                    return eventToPublish;
                }, ct);
            }
            catch (IndeterminateCommitException ex)
            {
                await RecoverGradeStudentAnswerAsync(teacherUserId, answerId, request, ex, ct);
                return;
            }

            if (gradedEvent != null)
            {
                await _publishEndpoint.Publish(gradedEvent, ct);
            }
        }

        private async Task RecoverGradeStudentAnswerAsync(
            int teacherUserId,
            int answerId,
            GradeStudentAnswerRequest request,
            IndeterminateCommitException originalException,
            CancellationToken ct)
        {
            try
            {
                await ExecuteInFreshScopeAsync(async (_, freshContext) =>
                {
                    var persistedAnswer = await freshContext.StudentAnswers
                        .AsNoTracking()
                        .Include(a => a.Question)
                        .Include(a => a.StudentExam)
                            .ThenInclude(se => se.Exam)
                                .ThenInclude(e => e.TeachingAssignment)
                                    .ThenInclude(ta => ta.Teacher)
                        .FirstOrDefaultAsync(a => a.AnswerId == answerId, ct);

                    if (persistedAnswer?.StudentExam?.Exam == null ||
                        persistedAnswer.Question == null ||
                        persistedAnswer.Question.ExamId != persistedAnswer.StudentExam.ExamId)
                    {
                        throw new RetryableAssessmentException(
                            "The assessment is temporarily busy. Please try again shortly.",
                            SqlLockTimeoutExecutor.DefaultRetryAfterSeconds,
                            originalException);
                    }

                    if (persistedAnswer.StudentExam.Exam.TeachingAssignment?.Teacher == null ||
                        persistedAnswer.StudentExam.Exam.TeachingAssignment.Teacher.UserId != teacherUserId)
                    {
                        throw new UnauthorizedAccessException();
                    }

                    if (persistedAnswer.GradingStatus == AnswerGradingStatus.ManuallyGraded)
                    {
                        if (persistedAnswer.MarksAwarded == request.MarksAwarded)
                        {
                            return true;
                        }

                        throw new InvalidOperationException("Answer has already been graded with a different mark.");
                    }

                    throw new RetryableAssessmentException(
                        "The assessment is temporarily busy. Please try again shortly.",
                        SqlLockTimeoutExecutor.DefaultRetryAfterSeconds,
                        originalException);
                }, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (RetryableAssessmentException)
            {
                throw;
            }
            catch (Exception ex) when (SqlLockTimeoutExecutor.IsTransientReadFailure(ex))
            {
                throw new RetryableAssessmentException(
                    "The assessment is temporarily busy. Please try again shortly.",
                    SqlLockTimeoutExecutor.DefaultRetryAfterSeconds,
                    ex);
            }
        }

        // ── Student: Assignments ──────────────────────────────────────────────

        public async Task<IEnumerable<AssignmentDto>> GetStudentAssignmentsAsync(int studentUserId, int subjectId, CancellationToken ct = default)
        {
            var studentId = await GetStudentIdAsync(studentUserId, ct);
            var studentClass = await _context.StudentClasses.FirstOrDefaultAsync(sc => sc.StudentId == studentId && sc.IsActive, ct);
            if (studentClass == null) return Enumerable.Empty<AssignmentDto>();

            var assignments = await _assignmentRepo.GetPublishedForClassAsync(studentClass.ClassId, subjectId, ct);
            return assignments.Select(MapToAssignmentDto);
        }

        public async Task<SubmissionDto> SubmitAssignmentAsync(int studentUserId, int assignmentId, string? textContent, Stream? fileStream, string? fileName, string? contentType, CancellationToken ct = default)
        {
            var studentId = await GetStudentIdAsync(studentUserId, ct);
            var existing = await _submissionRepo.GetByStudentAndAssignmentAsync(studentId, assignmentId, ct);
            if (existing != null) throw new InvalidOperationException("Assignment already submitted.");

            var assignment = await _assignmentRepo.GetByIdAsync(assignmentId, ct);
            if (assignment == null || assignment.Status != AssignmentStatus.Published) throw new InvalidOperationException("Assignment not available.");

            string? fileUrl = null;
            string? blobName = null;
            if (fileStream != null && fileName != null)
            {
                var upload = await _fileStorage.UploadAsync(fileStream, fileName, "assignments", ct);
                fileUrl = upload.PublicUrl;
                blobName = upload.BlobName;
            }

            var submission = Submission.Create(assignmentId, studentId, textContent, fileUrl, blobName);
            await _submissionRepo.AddAsync(submission, ct);

            return new SubmissionDto(submission.SubmissionId, submission.AssignmentId, submission.Status, submission.SubmittedAt, submission.Score, submission.Feedback, fileUrl);
        }

        // ── Student: Exams ────────────────────────────────────────────────────

        public async Task<IEnumerable<ExamDto>> GetOpenExamsForStudentAsync(int studentUserId, int subjectId, CancellationToken ct = default)
        {
            var studentId = await GetStudentIdAsync(studentUserId, ct);
            var activePlacements = await _context.StudentClasses
                .Where(sc => sc.StudentId == studentId && sc.IsActive)
                .ToListAsync(ct);

            if (!activePlacements.Any()) return Enumerable.Empty<ExamDto>();

            var utcNow = UtcNow;
            var openExams = new List<Exam>();

            foreach (var placement in activePlacements)
            {
                if (!await HasExamEligibilityAsync(studentUserId, studentId, placement.ClassId, subjectId, placement.AcademicYear, ct))
                    continue;

                var exams = await _examRepo.GetOpenExamsForClassAsync(placement.ClassId, subjectId, utcNow, ct);
                openExams.AddRange(exams.Where(e =>
                    e.TeachingAssignment != null &&
                    e.TeachingAssignment.AcademicYear == placement.AcademicYear));
            }

            return openExams
                .DistinctBy(e => e.ExamId)
                .OrderBy(e => e.StartTime)
                .Select(MapToExamDto);
        }

        public async Task<ExamAttemptDto> StartExamAttemptAsync(int studentUserId, int examId, CancellationToken ct = default)
        {
            var studentId = await GetStudentIdAsync(studentUserId, ct);

            try
            {
                return await ExecuteWithExamLockAsync(examId, async () =>
                {
                    var exam = await _examRepo.GetByIdWithQuestionsAsync(examId, ct);
                    if (exam == null) throw new InvalidOperationException("Exam unavailable.");

                    await EnsureExamEligibilityAsync(studentUserId, studentId, exam, ct);

                    var utcNow = UtcNow;
                    var attempt = await _studentExamRepo.GetByStudentAndExamAsync(studentId, examId, ct);
                    if (attempt != null)
                    {
                        if (attempt.Status != StudentExamStatus.InProgress)
                            throw new InvalidOperationException("You have already submitted this exam.");

                        if (!_timerEnforcer.IsWithinTimeWindow(attempt, utcNow))
                            throw new InvalidOperationException("Exam time expired.");
                    }
                    else
                    {
                        if (!exam.IsPublishedAndOpen(utcNow))
                            throw new InvalidOperationException("Exam is not open.");

                        attempt = StudentExam.Begin(examId, studentId, exam.DurationMins, utcNow, exam.EndTime);
                        await _studentExamRepo.AddAsync(attempt, ct);
                    }

                    return MapToExamAttemptDto(attempt, exam, utcNow);
                }, ct);
            }
            catch (Exception ex) when (ex is IndeterminateCommitException ||
                                       SqlLockTimeoutExecutor.IsUniqueIndexViolation(ex, "UX_student_exams_Exam_Student"))
            {
                return await RecoverStartExamAttemptAsync(studentUserId, examId, ex, ct);
            }
        }

        public async Task<ExamAttemptDto> GetExamAttemptAsync(int studentUserId, int examId, CancellationToken ct = default)
        {
            var studentId = await GetStudentIdAsync(studentUserId, ct);
            var exam = await _examRepo.GetByIdWithQuestionsAsync(examId, ct);
            await EnsureExamEligibilityAsync(studentUserId, studentId, exam, ct);

            var attempt = await _studentExamRepo.GetByStudentAndExamAsync(studentId, examId, ct);
            if (attempt == null)
                throw new KeyNotFoundException("Exam attempt not found.");

            if (attempt.StudentId != studentId)
                throw new UnauthorizedAccessException();

            return MapToExamAttemptDto(attempt, exam!, UtcNow);
        }

        public async Task<SaveAnswerResultDto> SaveAnswerAsync(int studentUserId, int studentExamId, SaveAnswerRequest request, Stream? fileStream, string? fileName, string? contentType, CancellationToken ct = default)
        {
            if (fileStream != null || !string.IsNullOrWhiteSpace(fileName) || !string.IsNullOrWhiteSpace(contentType))
                throw new ArgumentException("File uploads are not supported for exam answers.", nameof(fileStream));

            if (string.IsNullOrWhiteSpace(request.ExpectedRevision) ||
                !long.TryParse(request.ExpectedRevision, NumberStyles.None, CultureInfo.InvariantCulture, out var expectedRevision))
            {
                throw new ArgumentException("ExpectedRevision must be a non-negative integer string.", nameof(request));
            }

            var studentId = await GetStudentIdAsync(studentUserId, ct);
            int? capturedExamId = null;

            try
            {
                return await SqlLockTimeoutExecutor.ExecuteWithBoundedLockTimeoutAsync(_context, async tx =>
                {

                    var attempt = await _context.StudentExams
                        .FromSqlInterpolated($"SELECT * FROM [student_exams] WITH (UPDLOCK, ROWLOCK) WHERE [StudentExamId] = {studentExamId}")
                        .FirstOrDefaultAsync(ct);

                    if (attempt == null || attempt.StudentId != studentId)
                        throw new UnauthorizedAccessException();

                    capturedExamId = attempt.ExamId;

                    var exam = await _examRepo.GetByIdWithQuestionsAsync(attempt.ExamId, ct);
                    await EnsureExamEligibilityAsync(studentUserId, studentId, exam, ct);

                    if (attempt.Status != StudentExamStatus.InProgress)
                        throw new InvalidOperationException("Exam attempt is already submitted or closed.");

                    var utcNow = UtcNow;
                    if (!_timerEnforcer.IsWithinTimeWindow(attempt, utcNow))
                        throw new InvalidOperationException("Exam is closed or expired.");

                    var question = exam?.Questions.FirstOrDefault(q => q.QuestionId == request.QuestionId);
                    if (question == null)
                        throw new ArgumentException("Question does not belong to this exam.", nameof(request));

                    var hasSelectedOption = !string.IsNullOrWhiteSpace(request.SelectedOptionId);
                    var hasAnswerText = !string.IsNullOrWhiteSpace(request.AnswerText);

                    if (question.Options.Count > 0)
                    {
                        if (hasAnswerText)
                            throw new ArgumentException("AnswerText is not valid for choice questions.", nameof(request));

                        if (hasSelectedOption && !question.Options.Any(o => string.Equals(o.Label.ToString(), request.SelectedOptionId, StringComparison.OrdinalIgnoreCase)))
                            throw new ArgumentException("Selected option does not belong to this question.", nameof(request));
                    }
                    else if (hasSelectedOption)
                    {
                        throw new ArgumentException("SelectedOptionId is not valid for this question type.", nameof(request));
                    }

                    var answer = await _context.StudentAnswers
                        .FirstOrDefaultAsync(a => a.StudentExamId == studentExamId && a.QuestionId == request.QuestionId, ct);

                    var currentRevision = answer?.Revision ?? 0L;
                    if (currentRevision != expectedRevision)
                        throw new AnswerRevisionConflictException();

                    if (currentRevision == long.MaxValue)
                        throw new InvalidOperationException("Answer revision limit reached.");

                    if (answer == null)
                    {
                        answer = new StudentAnswer
                        {
                            StudentExamId = studentExamId,
                            QuestionId = request.QuestionId,
                            Revision = 1L
                        };
                        _context.StudentAnswers.Add(answer);
                    }
                    else
                    {
                        answer.Revision = checked(currentRevision + 1L);
                    }

                    answer.AnswerText = request.AnswerText;
                    answer.SelectedOptionId = request.SelectedOptionId;

                    await _context.SaveChangesAsync(ct);
                    await SqlLockTimeoutExecutor.CommitTransactionAsync(tx, ct);

                    return new SaveAnswerResultDto(
                        answer.QuestionId,
                        answer.Revision.ToString(CultureInfo.InvariantCulture),
                        utcNow);
                }, ct);
            }
            catch (Exception ex) when (ex is IndeterminateCommitException ||
                                       SqlLockTimeoutExecutor.IsUniqueIndexViolation(ex, "UX_student_answers_Exam_Question"))
            {
                return await RecoverSaveAnswerAsync(studentUserId, studentExamId, capturedExamId, request, expectedRevision, ex, ct);
            }
        }

        private static ExamAttemptDto MapToExamAttemptDto(StudentExam attempt, Exam exam, DateTime utcNow)
        {
            var secondsRemaining = Math.Max(0, (int)(attempt.ExpiresAt - utcNow).TotalSeconds);
            return new ExamAttemptDto(
                attempt.StudentExamId,
                exam.ExamId,
                exam.Title,
                attempt.ExpiresAt,
                secondsRemaining,
                exam.Questions.Select(q => new QuestionDto(
                    q.QuestionId,
                    q.Type,
                    q.QuestionText,
                    q.Marks,
                    q.Difficulty,
                    q.OrderNum,
                    q.Options?.Select(o => new QuestionOptionDto(o.Label.ToString(), o.Text)))),
                attempt.StudentAnswers.Select(a => new SavedAnswerDto(
                    a.QuestionId,
                    a.AnswerText,
                    a.SelectedOptionId,
                    a.Revision.ToString(CultureInfo.InvariantCulture))),
                attempt.StartedAt,
                utcNow
            );
        }

        public async Task<ExamResultDto> SubmitExamAsync(int studentUserId, int studentExamId, CancellationToken ct = default)
        {
            var studentId = await GetStudentIdAsync(studentUserId, ct);
            (ExamResultDto result, ExamFullyGradedEvent? gradedEvent) outcome;

            try
            {
                outcome = await SqlLockTimeoutExecutor.ExecuteWithBoundedLockTimeoutAsync(_context, async tx =>
                {

                    var attempt = await _context.StudentExams
                        .FromSqlInterpolated($"SELECT * FROM [student_exams] WITH (UPDLOCK, ROWLOCK) WHERE [StudentExamId] = {studentExamId}")
                        .FirstOrDefaultAsync(ct);

                    if (attempt == null || attempt.StudentId != studentId)
                        throw new UnauthorizedAccessException();

                    var utcNow = UtcNow;
                    var exam = await _examRepo.GetByIdWithQuestionsAsync(attempt.ExamId, ct);
                    await EnsureExamEligibilityAsync(studentUserId, studentId, exam, ct);

                    var answers = await _context.StudentAnswers
                        .Include(a => a.Question)
                        .Where(a => a.StudentExamId == studentExamId)
                        .ToListAsync(ct);
                    attempt.StudentAnswers = answers;

                    if (attempt.Status != StudentExamStatus.InProgress)
                    {
                        await SqlLockTimeoutExecutor.CommitTransactionAsync(tx, ct);
                        return (MapToExamResultDto(attempt, exam!, utcNow), (ExamFullyGradedEvent?)null);
                    }

                    if (!_timerEnforcer.IsWithinTimeWindow(attempt, utcNow))
                        throw new InvalidOperationException("Exam is closed or expired.");

                    attempt.MarkSubmitted(utcNow);
                    var needsManualGrading = ScoreAndFinalizeAttempt(attempt, exam!, answers);
                    if (needsManualGrading)
                    {
                        attempt.Status = StudentExamStatus.Submitted;
                    }

                    await _context.SaveChangesAsync(ct);
                    await SqlLockTimeoutExecutor.CommitTransactionAsync(tx, ct);

                    ExamFullyGradedEvent? eventToPublish = !needsManualGrading
                        ? new ExamFullyGradedEvent(
                            attempt.StudentExamId,
                            studentUserId,
                            exam!.TeachingAssignment.SubjectId,
                            exam.TeachingAssignment.ClassId)
                        : null;

                    return (MapToExamResultDto(attempt, exam!, utcNow), eventToPublish);
                }, ct);
            }
            catch (IndeterminateCommitException ex)
            {
                return await RecoverSubmitExamAsync(studentUserId, studentExamId, ex, ct);
            }

            if (outcome.gradedEvent != null)
            {
                await _publishEndpoint.Publish(outcome.gradedEvent, ct);
            }

            return outcome.result;
        }

        private async Task<T> ExecuteInFreshScopeAsync<T>(
            Func<IAssessmentService, Context, Task<T>> action,
            CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            if (_scopeFactory == null)
            {
                throw new RetryableAssessmentException(
                    "Unable to verify committed assessment state in a fresh scope. Please retry.",
                    2);
            }

            await using var scope = _scopeFactory.CreateAsyncScope();
            var freshService = scope.ServiceProvider.GetRequiredService<IAssessmentService>();
            var freshContext = scope.ServiceProvider.GetRequiredService<Context>();
            return await action(freshService, freshContext);
        }

        private async Task<ExamAttemptDto> RecoverStartExamAttemptAsync(
            int studentUserId,
            int examId,
            Exception originalException,
            CancellationToken ct)
        {
            try
            {
                return await ExecuteInFreshScopeAsync(async (freshService, _) =>
                {
                    return await freshService.GetExamAttemptAsync(studentUserId, examId, ct);
                }, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (KeyNotFoundException)
            {
                throw new RetryableAssessmentException(
                    "The assessment is temporarily busy. Please try again shortly.",
                    SqlLockTimeoutExecutor.DefaultRetryAfterSeconds,
                    originalException);
            }
            catch (Exception ex) when (SqlLockTimeoutExecutor.IsTransientReadFailure(ex))
            {
                throw new RetryableAssessmentException(
                    "The assessment is temporarily busy. Please try again shortly.",
                    SqlLockTimeoutExecutor.DefaultRetryAfterSeconds,
                    ex);
            }
        }

        private async Task<SaveAnswerResultDto> RecoverSaveAnswerAsync(
            int studentUserId,
            int studentExamId,
            int? capturedExamId,
            SaveAnswerRequest request,
            long expectedRevision,
            Exception originalException,
            CancellationToken ct)
        {
            try
            {
                return await ExecuteInFreshScopeAsync(async (freshService, freshContext) =>
                {
                    var examId = capturedExamId ?? await freshContext.StudentExams
                        .AsNoTracking()
                        .Where(se => se.StudentExamId == studentExamId)
                        .Select(se => (int?)se.ExamId)
                        .FirstOrDefaultAsync(ct);

                    if (!examId.HasValue)
                        throw new UnauthorizedAccessException();

                    var freshAttempt = await freshService.GetExamAttemptAsync(studentUserId, examId.Value, ct);
                    if (freshAttempt.StudentExamId != studentExamId)
                        throw new UnauthorizedAccessException();

                    var persistedAnswer = freshAttempt.SavedAnswers
                        .FirstOrDefault(a => a.QuestionId == request.QuestionId);

                    var persistedRevision = 0L;
                    if (persistedAnswer != null &&
                        !long.TryParse(persistedAnswer.Revision, NumberStyles.None, CultureInfo.InvariantCulture, out persistedRevision))
                    {
                        persistedRevision = 0L;
                    }

                    if (persistedRevision <= expectedRevision)
                    {
                        throw new RetryableAssessmentException(
                            "The assessment is temporarily busy. Please try again shortly.",
                            SqlLockTimeoutExecutor.DefaultRetryAfterSeconds,
                            originalException);
                    }

                    var matchesRequest = persistedAnswer != null &&
                        persistedRevision == expectedRevision + 1L &&
                        string.Equals(NormalizeScalarAnswer(persistedAnswer.AnswerText), NormalizeScalarAnswer(request.AnswerText), StringComparison.Ordinal) &&
                        string.Equals(NormalizeScalarAnswer(persistedAnswer.SelectedOptionId), NormalizeScalarAnswer(request.SelectedOptionId), StringComparison.Ordinal);

                    if (!matchesRequest)
                    {
                        throw new AnswerRevisionConflictException();
                    }

                    return new SaveAnswerResultDto(
                        request.QuestionId,
                        persistedRevision.ToString(CultureInfo.InvariantCulture),
                        freshAttempt.ServerNowUtc ?? UtcNow);
                }, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (RetryableAssessmentException)
            {
                throw;
            }
            catch (Exception ex) when (SqlLockTimeoutExecutor.IsTransientReadFailure(ex))
            {
                throw new RetryableAssessmentException(
                    "The assessment is temporarily busy. Please try again shortly.",
                    SqlLockTimeoutExecutor.DefaultRetryAfterSeconds,
                    ex);
            }
        }

        private async Task<ExamResultDto> RecoverSubmitExamAsync(
            int studentUserId,
            int studentExamId,
            IndeterminateCommitException originalException,
            CancellationToken ct)
        {
            try
            {
                return await ExecuteInFreshScopeAsync(async (freshService, _) =>
                {
                    var receipt = await freshService.GetStudentExamResultAsync(studentUserId, studentExamId, ct);
                    if (receipt.Status == StudentExamStatus.InProgress)
                    {
                        throw new RetryableAssessmentException(
                            "The assessment is temporarily busy. Please try again shortly.",
                            SqlLockTimeoutExecutor.DefaultRetryAfterSeconds,
                            originalException);
                    }

                    return receipt;
                }, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (RetryableAssessmentException)
            {
                throw;
            }
            catch (Exception ex) when (SqlLockTimeoutExecutor.IsTransientReadFailure(ex))
            {
                throw new RetryableAssessmentException(
                    "The assessment is temporarily busy. Please try again shortly.",
                    SqlLockTimeoutExecutor.DefaultRetryAfterSeconds,
                    ex);
            }
        }

        private static string? NormalizeScalarAnswer(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value;

        public async Task ExpireExamAttemptAsync(int studentExamId, CancellationToken ct = default)
        {
            ExamFullyGradedEvent? gradedEvent;
            try
            {
                gradedEvent = await SqlLockTimeoutExecutor.ExecuteWithBoundedLockTimeoutAsync(_context, async tx =>
                {

                    var attempt = await _context.StudentExams
                        .FromSqlInterpolated($"SELECT * FROM [student_exams] WITH (UPDLOCK, ROWLOCK) WHERE [StudentExamId] = {studentExamId}")
                        .FirstOrDefaultAsync(ct);

                    if (attempt == null || attempt.Status != StudentExamStatus.InProgress)
                    {
                        await tx.CommitAsync(ct);
                        return (ExamFullyGradedEvent?)null;
                    }

                    var utcNow = UtcNow;
                    if (attempt.ExpiresAt > utcNow)
                    {
                        await tx.CommitAsync(ct);
                        return (ExamFullyGradedEvent?)null;
                    }

                    var exam = await _examRepo.GetByIdWithQuestionsAsync(attempt.ExamId, ct);
                    if (exam == null)
                    {
                        await tx.CommitAsync(ct);
                        return (ExamFullyGradedEvent?)null;
                    }

                    var answers = await _context.StudentAnswers
                        .Include(a => a.Question)
                        .Where(a => a.StudentExamId == studentExamId)
                        .ToListAsync(ct);
                    attempt.StudentAnswers = answers;

                    attempt.Status = StudentExamStatus.AutoExpired;
                    attempt.SubmittedAt = attempt.ExpiresAt;

                    var needsManualGrading = ScoreAndFinalizeAttempt(attempt, exam, answers);

                    await _context.SaveChangesAsync(ct);
                    await SqlLockTimeoutExecutor.CommitTransactionAsync(tx, ct);

                    if (needsManualGrading)
                    {
                        return (ExamFullyGradedEvent?)null;
                    }

                    var studentUserId = await _context.Students
                        .Where(s => s.StudentId == attempt.StudentId)
                        .Select(s => s.UserId)
                        .FirstOrDefaultAsync(ct);

                    return new ExamFullyGradedEvent(
                        attempt.StudentExamId,
                        studentUserId,
                        exam.TeachingAssignment.SubjectId,
                        exam.TeachingAssignment.ClassId);
                }, ct);
            }
            catch (IndeterminateCommitException ex)
            {
                await RecoverExpireExamAttemptAsync(studentExamId, ex, ct);
                return;
            }

            if (gradedEvent != null)
            {
                await _publishEndpoint.Publish(gradedEvent, ct);
            }
        }

        private async Task RecoverExpireExamAttemptAsync(
            int studentExamId,
            IndeterminateCommitException originalException,
            CancellationToken ct)
        {
            try
            {
                await ExecuteInFreshScopeAsync(async (_, freshContext) =>
                {
                    var freshAttempt = await freshContext.StudentExams
                        .AsNoTracking()
                        .FirstOrDefaultAsync(se => se.StudentExamId == studentExamId, ct);

                    if (freshAttempt == null || freshAttempt.Status == StudentExamStatus.InProgress)
                    {
                        throw new RetryableAssessmentException(
                            "The assessment is temporarily busy. Please try again shortly.",
                            SqlLockTimeoutExecutor.DefaultRetryAfterSeconds,
                            originalException);
                    }

                    var isTerminal = freshAttempt.Status == StudentExamStatus.AutoExpired ||
                                     freshAttempt.Status == StudentExamStatus.Submitted ||
                                     freshAttempt.Status == StudentExamStatus.Graded;

                    if (isTerminal &&
                        freshAttempt.SubmittedAt.HasValue &&
                        freshAttempt.SubmittedAt.Value <= freshAttempt.ExpiresAt)
                    {
                        return true;
                    }

                    throw new RetryableAssessmentException(
                        "The assessment is temporarily busy. Please try again shortly.",
                        SqlLockTimeoutExecutor.DefaultRetryAfterSeconds,
                        originalException);
                }, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (RetryableAssessmentException)
            {
                throw;
            }
            catch (Exception ex) when (SqlLockTimeoutExecutor.IsTransientReadFailure(ex))
            {
                throw new RetryableAssessmentException(
                    "The assessment is temporarily busy. Please try again shortly.",
                    SqlLockTimeoutExecutor.DefaultRetryAfterSeconds,
                    ex);
            }
        }

        private bool ScoreAndFinalizeAttempt(StudentExam attempt, Exam exam, IReadOnlyCollection<StudentAnswer> answers)
        {
            decimal totalAutoScore = 0;
            bool needsManualGrading = false;
            var examQuestionIds = exam.Questions.Select(q => q.QuestionId).ToHashSet();

            foreach (var ans in answers)
            {
                if (ans.Question == null || !examQuestionIds.Contains(ans.QuestionId))
                    continue;

                if (ans.Question.IsAutoGraded)
                {
                    totalAutoScore += _autoGradingService.Grade(ans.Question, ans);
                }
                else if (HasNonBlankManualContent(ans))
                {
                    needsManualGrading = true;
                }
                else
                {
                    ans.MarksAwarded = 0;
                    ans.IsCorrect = false;
                    ans.GradingStatus = AnswerGradingStatus.AutoGraded;
                }
            }

            attempt.ApplyAutoGrading(totalAutoScore);
            if (!needsManualGrading)
            {
                attempt.FinalizeFullAutoGrading(totalAutoScore);
            }
            else
            {
                attempt.HasPendingManualGrading = true;
            }

            return needsManualGrading;
        }

        public async Task<ExamResultDto> GetStudentExamResultAsync(int studentUserId, int studentExamId, CancellationToken ct = default)
        {
            var studentId = await GetStudentIdAsync(studentUserId, ct);
            var attempt = await _studentExamRepo.GetByIdWithAnswersAsync(studentExamId, ct);
            if (attempt == null || attempt.StudentId != studentId) throw new UnauthorizedAccessException();

            await EnsureExamEligibilityAsync(studentUserId, studentId, attempt.Exam, ct);

            return MapToExamResultDto(attempt, attempt.Exam, UtcNow);
        }

        private static ExamResultDto MapToExamResultDto(StudentExam attempt, Exam exam, DateTime utcNow)
        {
            var isReleased = attempt.Status == StudentExamStatus.Graded && utcNow >= exam.EndTime;
            var submittedAt = attempt.Status == StudentExamStatus.InProgress ? null : attempt.SubmittedAt;

            if (!isReleased)
            {
                return new ExamResultDto(
                    attempt.StudentExamId,
                    null,
                    null,
                    null,
                    attempt.Status != StudentExamStatus.InProgress && attempt.HasPendingManualGrading,
                    Array.Empty<AnswerResultDto>(),
                    attempt.Status,
                    false,
                    submittedAt,
                    exam.EndTime
                );
            }

            var finalScore = attempt.FinalScore ?? 0;
            var percentage = exam.TotalMarks > 0 ? (finalScore / exam.TotalMarks) * 100 : 0;

            return new ExamResultDto(
                attempt.StudentExamId,
                finalScore,
                exam.TotalMarks,
                percentage,
                attempt.HasPendingManualGrading,
                attempt.StudentAnswers.Select(a => new AnswerResultDto(
                    a.QuestionId,
                    a.Question.QuestionText,
                    a.AnswerText ?? a.SelectedOptionId,
                    a.Question.CorrectAns,
                    a.MarksAwarded ?? 0,
                    a.Question.Marks,
                    a.GradingStatus,
                    a.TeacherFeedback
                )),
                attempt.Status,
                true,
                submittedAt,
                exam.EndTime
            );
        }

        public async Task<IEnumerable<StudentExamGradeDto>> GetStudentExamGradesAsync(int studentUserId, CancellationToken ct = default)
        {
            var studentId = await GetStudentIdAsync(studentUserId, ct);
            var utcNow = UtcNow;

            var gradedExams = await _context.StudentExams
                .Include(se => se.Exam).ThenInclude(e => e.TeachingAssignment).ThenInclude(ta => ta.Subject)
                .Where(se => se.StudentId == studentId &&
                            se.Status == StudentExamStatus.Graded &&
                            se.Exam.EndTime <= utcNow)
                .OrderByDescending(se => se.SubmittedAt)
                .ToListAsync(ct);

            var eligibilityCache = new Dictionary<(int ClassId, int SubjectId, int AcademicYear), bool>();
            var eligibleExams = new List<StudentExam>();

            foreach (var se in gradedExams)
            {
                var ta = se.Exam?.TeachingAssignment;
                if (ta == null) continue;

                var key = (ta.ClassId, ta.SubjectId, ta.AcademicYear);
                if (!eligibilityCache.TryGetValue(key, out var isEligible))
                {
                    isEligible = await HasExamEligibilityAsync(studentUserId, studentId, ta.ClassId, ta.SubjectId, ta.AcademicYear, ct);
                    eligibilityCache[key] = isEligible;
                }

                if (isEligible)
                {
                    eligibleExams.Add(se);
                }
            }

            return eligibleExams.Select(se => new StudentExamGradeDto(
                se.StudentExamId,
                se.ExamId,
                se.Exam.Title,
                se.Exam.TeachingAssignment.Subject.Name,
                se.FinalScore ?? 0,
                se.Exam.TotalMarks,
                se.Exam.TotalMarks > 0 ? ((se.FinalScore ?? 0) / se.Exam.TotalMarks) * 100 : 0,
                se.SubmittedAt,
                se.HasPendingManualGrading
            ));
        }

        // ── Performance & Reports ─────────────────────────────────────────────

        public async Task<IEnumerable<SubjectPerformanceDto>> GetStudentPerformanceAsync(int studentUserId, string academicYear, CancellationToken ct = default)
        {
            var parsedYear = ParseAcademicYear(academicYear);
            var studentId = await GetStudentIdAsync(studentUserId, ct);
            var utcNow = UtcNow;

            var activePlacements = await _context.StudentClasses
                .AsNoTracking()
                .Include(sc => sc.StudentClassSubjects)
                .Where(sc => sc.StudentId == studentId &&
                             sc.AcademicYear == parsedYear &&
                             sc.IsActive)
                .ToListAsync(ct);

            if (activePlacements.Count == 0)
                return Array.Empty<SubjectPerformanceDto>();

            var activeSubscriptions = await _context.Subscriptions
                .AsNoTracking()
                .Include(s => s.Plan)
                .Include(s => s.SubscriptionSubjects)
                .Where(s => s.UserId == studentUserId &&
                            s.Status == SubscriptionStatus.Active &&
                            s.StartDate <= utcNow &&
                            s.EndDate >= utcNow &&
                            s.Plan.IsActive)
                .ToListAsync(ct);

            if (activeSubscriptions.Count == 0)
                return Array.Empty<SubjectPerformanceDto>();

            var hasFullOrMonthlyPlan = activeSubscriptions.Any(s =>
                s.Plan.Type == PlanType.FullCurriculum || s.Plan.Type == PlanType.Monthly);
            var subscribedSubjectIds = activeSubscriptions
                .Where(s => s.Plan.Type == PlanType.PerSubject)
                .SelectMany(s => s.SubscriptionSubjects.Select(ss => ss.SubjectId))
                .ToHashSet();

            var activeClassIds = activePlacements.Select(sc => sc.ClassId).Distinct().ToList();

            bool IsEligible(int classId, int subjectId)
            {
                if (!hasFullOrMonthlyPlan && !subscribedSubjectIds.Contains(subjectId))
                    return false;

                return activePlacements.Any(sc =>
                    sc.ClassId == classId &&
                    (sc.EnrollmentType != EnrollmentType.PerSubject ||
                     sc.StudentClassSubjects.Any(scs => scs.SubjectId == subjectId)));
            }

            var candidateExams = await _context.StudentExams
                .AsNoTracking()
                .Include(se => se.Exam)
                    .ThenInclude(e => e.TeachingAssignment)
                        .ThenInclude(ta => ta.Subject)
                .Where(se => se.StudentId == studentId &&
                             se.Status == StudentExamStatus.Graded &&
                             se.Exam.EndTime <= utcNow &&
                             se.Exam.TeachingAssignment.AcademicYear == parsedYear &&
                             activeClassIds.Contains(se.Exam.TeachingAssignment.ClassId))
                .ToListAsync(ct);

            var eligibleExams = candidateExams
                .Where(se => se.Exam?.TeachingAssignment != null &&
                             IsEligible(se.Exam.TeachingAssignment.ClassId, se.Exam.TeachingAssignment.SubjectId))
                .ToList();

            var candidateSubmissions = await _context.Submissions
                .AsNoTracking()
                .Include(s => s.Assignment)
                    .ThenInclude(a => a.TeachingAssignment)
                        .ThenInclude(ta => ta.Subject)
                .Where(s => s.StudentId == studentId &&
                            s.Status == SubmissionStatus.Graded &&
                            s.Score.HasValue &&
                            s.Assignment.TeachingAssignment.AcademicYear == parsedYear &&
                            activeClassIds.Contains(s.Assignment.TeachingAssignment.ClassId))
                .ToListAsync(ct);

            var eligibleSubmissions = candidateSubmissions
                .Where(s => s.Assignment?.TeachingAssignment != null &&
                            IsEligible(s.Assignment.TeachingAssignment.ClassId, s.Assignment.TeachingAssignment.SubjectId))
                .ToList();

            var examsBySubject = eligibleExams
                .GroupBy(se => se.Exam.TeachingAssignment.SubjectId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var submissionsBySubject = eligibleSubmissions
                .GroupBy(s => s.Assignment.TeachingAssignment.SubjectId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var subjectNames = new Dictionary<int, string>();
            foreach (var se in eligibleExams)
            {
                var ta = se.Exam.TeachingAssignment;
                subjectNames.TryAdd(ta.SubjectId, ta.Subject?.Name ?? "Unknown");
            }
            foreach (var s in eligibleSubmissions)
            {
                var ta = s.Assignment.TeachingAssignment;
                subjectNames.TryAdd(ta.SubjectId, ta.Subject?.Name ?? "Unknown");
            }

            var allSubjectIds = examsBySubject.Keys
                .Union(submissionsBySubject.Keys)
                .OrderBy(id => id)
                .ToList();

            var results = new List<SubjectPerformanceDto>(allSubjectIds.Count);
            foreach (var subjectId in allSubjectIds)
            {
                var subjectExams = examsBySubject.TryGetValue(subjectId, out var exams)
                    ? exams
                    : Enumerable.Empty<StudentExam>();
                var subjectSubmissions = submissionsBySubject.TryGetValue(subjectId, out var subs)
                    ? subs
                    : Enumerable.Empty<Submission>();

                var perf = new StudentPerformance();
                perf.Recalculate(subjectExams, subjectSubmissions, 0);

                results.Add(new SubjectPerformanceDto(
                    subjectId,
                    subjectNames.GetValueOrDefault(subjectId, "Unknown"),
                    perf.AvgExam,
                    perf.AvgAssignment,
                    perf.TotalExamsTaken,
                    perf.TotalAssignmentsSubmitted));
            }

            return results;
        }

        private static int ParseAcademicYear(string academicYear)
        {
            if (string.IsNullOrWhiteSpace(academicYear))
                throw new ArgumentException("Academic year is required.", nameof(academicYear));

            var trimmed = academicYear.Trim();
            if (int.TryParse(trimmed, NumberStyles.None, CultureInfo.InvariantCulture, out var singleYear))
                return singleYear;

            var parts = trimmed.Split('-', StringSplitOptions.TrimEntries);
            if (parts.Length == 2 &&
                int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var startYear) &&
                int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var endYear) &&
                endYear == startYear + 1)
            {
                return startYear;
            }

            throw new ArgumentException($"Invalid academic year format: '{academicYear}'.", nameof(academicYear));
        }

        public async Task<IEnumerable<SubjectPerformanceDto>> GetStudentPerformanceForParentAsync(int parentUserId, int studentUserId, string academicYear, CancellationToken ct = default)
        {
            var isLinked = await _parentLinkRepo.LinkExistsAsync(parentUserId, studentUserId, ct);
            if (!isLinked) throw new UnauthorizedAccessException("You are not linked to this student.");

            var hasSub = await _accessService.HasActiveSubscriptionAsync(studentUserId, ct);
            if (!hasSub) throw new UnauthorizedAccessException("Student does not have an active subscription.");

            return await GetStudentPerformanceAsync(studentUserId, academicYear, ct);
        }

        public async Task<ClassPerformanceReportDto> GetClassPerformanceReportAsync(int classId, int subjectId, string academicYear, CancellationToken ct = default)
        {
            var perfs = await _performanceRepo.GetByClassAndSubjectAsync(classId, subjectId, academicYear, ct);
            
            var subjectName = await _context.Subjects.Where(s => s.SubjectId == subjectId).Select(s => s.Name).FirstOrDefaultAsync(ct) ?? "Unknown";
            var className = await _context.Classes.Where(c => c.ClassId == classId).Select(c => c.Name).FirstOrDefaultAsync(ct) ?? "Unknown";

            var studentScores = perfs.Select(p => new StudentScoreDto(p.StudentId, p.Student.User?.FullName ?? "Unknown", p.AvgExam * 0.7m + p.AvgAssignment * 0.3m));
            decimal classAvg = studentScores.Any() ? studentScores.Average(s => s.FinalScore) : 0;

            return new ClassPerformanceReportDto(classId, className, subjectName, classAvg, studentScores);
        }

        // ── Mappers ───────────────────────────────────────────────────────────
        
        private AssignmentDto MapToAssignmentDto(Assignment a)
        {
            return new AssignmentDto(
                a.AssignmentId,
                a.Title,
                a.DueDate,
                a.MaxScore,
                a.Status,
                a.TeachingAssignment?.Subject?.Name ?? "Unknown",
                a.TeachingAssignment?.Class?.Name ?? "Unknown",
                a.Submissions?.Count ?? 0
            );
        }

        private ExamDto MapToExamDto(Exam e)
        {
            return new ExamDto(
                e.ExamId,
                e.Title,
                e.StartTime,
                e.EndTime,
                e.DurationMins,
                e.TotalMarks,
                e.Status,
                e.Questions?.Count ?? 0
            );
        }

        private TeacherExamDetailDto MapToTeacherExamDetailDto(Exam e)
        {
            var questions = (e.Questions ?? Enumerable.Empty<Question>())
                .OrderBy(q => q.OrderNum)
                .Select(q => new TeacherQuestionDetailDto(
                    q.QuestionId,
                    q.Type,
                    q.QuestionText,
                    q.Marks,
                    q.Difficulty,
                    q.OrderNum,
                    q.CorrectAns,
                    q.Options?.Select(o => new QuestionOptionDto(o.Label.ToString(), o.Text))
                ))
                .ToList();

            return new TeacherExamDetailDto(
                e.ExamId,
                e.Title,
                e.StartTime,
                e.EndTime,
                e.DurationMins,
                e.TotalMarks,
                e.Status,
                questions.Count,
                e.AssignmentId,
                e.LessonId,
                e.Instructions,
                questions
            );
        }

        private QuestionDto MapToQuestionDto(Question q, bool includeCorrectAnswer)
        {
            return new QuestionDto(
                q.QuestionId,
                q.Type,
                q.QuestionText,
                q.Marks,
                q.Difficulty,
                q.OrderNum,
                q.Options?.Select(o => new QuestionOptionDto(o.Label.ToString(), o.Text))
            );
        }
    }
}
