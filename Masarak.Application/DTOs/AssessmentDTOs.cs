using System.ComponentModel.DataAnnotations;
using Masarak.Domain.Enums;

namespace Masarak.Application.DTOs
{
    // ═══════════════════════════════════════════════════════════════════════════
    // Teacher - Assignment DTOs
    // ═══════════════════════════════════════════════════════════════════════════
    public record AssignmentDto(
        int AssignmentId, string Title, DateTime DueDate, decimal MaxScore, 
        AssignmentStatus Status, string SubjectName, string ClassName, int SubmissionCount);

    public record SubmissionDetailDto(
        int SubmissionId, int StudentId, string StudentName, SubmissionStatus Status, 
        decimal? Score, DateTime SubmittedAt, bool HasFile, decimal MaxScore);

    public class CreateAssignmentRequest
    {
        [Required] public int TeachingAssignmentId { get; set; }
        public int? LessonId { get; set; }
        [Required, MaxLength(255)] public string Title { get; set; } = null!;
        public string? Instructions { get; set; }
        [Required] public DateTime DueDate { get; set; }
        [Range(0, 1000)] public decimal MaxScore { get; set; } = 100;
    }

    public class GradeSubmissionRequest
    {
        [Required, Range(0, 1000)] public decimal MarksAwarded { get; set; }
        public string? Feedback { get; set; }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // Teacher - Exam DTOs
    // ═══════════════════════════════════════════════════════════════════════════
    public record ExamDto(
        int ExamId, string Title, DateTime StartTime, DateTime EndTime, 
        int DurationMinutes, decimal TotalMarks, ExamStatus Status, int QuestionCount);

    public record TeacherQuestionDetailDto(
        int QuestionId, QuestionType Type, string Text, decimal Marks,
        DifficultyLevel Difficulty, int Order, string? CorrectAnswer,
        IEnumerable<QuestionOptionDto>? Options);

    public record TeacherExamDetailDto(
        int ExamId, string Title, DateTime StartTime, DateTime EndTime,
        int DurationMinutes, decimal TotalMarks, ExamStatus Status, int QuestionCount,
        int TeachingAssignmentId, int? LessonId, string? Instructions,
        IEnumerable<TeacherQuestionDetailDto> Questions);

    public record QuestionDto(
        int QuestionId, QuestionType Type, string Text, decimal Marks, 
        DifficultyLevel Difficulty, int Order, IEnumerable<QuestionOptionDto>? Options);

    public record QuestionOptionDto(string Label, string Text);

    public class CreateExamRequest
    {
        [Required] public int TeachingAssignmentId { get; set; }
        public int? LessonId { get; set; }
        [Required, MaxLength(255)] public string Title { get; set; } = null!;
        public string? Instructions { get; set; }
        [Required] public DateTime StartTime { get; set; }
        [Required] public DateTime EndTime { get; set; }
        [Required, Range(1, 600)] public int DurationMinutes { get; set; }
    }

    public class AddQuestionRequest
    {
        [Required] public QuestionType Type { get; set; }
        [Required] public string Text { get; set; } = null!;
        [Range(0, 100)] public decimal Marks { get; set; } = 1;
        public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;
        public int Order { get; set; } = 1;
        public string? CorrectAnswer { get; set; }
        public string? ImageUrl { get; set; }
        public IEnumerable<QuestionOptionDto>? Options { get; set; }
    }

    public class UpdateQuestionRequest : AddQuestionRequest { }

    public class AddQuestionsFromBankRequest
    {
        [Required]
        public IEnumerable<int> QuestionBankIds { get; set; } = new List<int>();
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // Teacher - Grading Dashboard DTOs
    // ═══════════════════════════════════════════════════════════════════════════
    public record PendingGradingDashboardDto(
        int TotalPendingExamAnswers, 
        int TotalPendingSubmissions, 
        IEnumerable<PendingExamSummaryDto> Exams, 
        IEnumerable<PendingAssignmentSummaryDto> Assignments);

    public record PendingExamSummaryDto(int ExamId, string ExamTitle, int PendingAnswersCount, int StudentExamId = 0);
    public record PendingAssignmentSummaryDto(int AssignmentId, string AssignmentTitle, int PendingSubmissionsCount);

    public record ExamGradingReviewDto(
        int StudentExamId, string StudentName, string ExamTitle, 
        decimal TotalAutoScore, IEnumerable<PendingAnswerDto> PendingAnswers);

    public record PendingAnswerDto(
        int AnswerId, int QuestionId, string QuestionText, decimal MaxMarks, 
        string? AnswerText, string? FileUrl, bool HasAttachment = false);

    public record ExamAnswerAttachmentDto(Stream Content, string FileName);

    public class GradeStudentAnswerRequest
    {
        [Required, Range(0, 1000)] public decimal MarksAwarded { get; set; }
        public string? Feedback { get; set; }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // Student - Assignment DTOs
    // ═══════════════════════════════════════════════════════════════════════════
    public class SubmitAssignmentRequest
    {
        public string? TextContent { get; set; }
        // Note: For file uploads, API controller handles IFormFile, service takes Stream + filename
    }

    public record SubmissionDto(
        int SubmissionId, int AssignmentId, SubmissionStatus Status, 
        DateTime SubmittedAt, decimal? Score, string? Feedback, string? FileUrl);

    // ═══════════════════════════════════════════════════════════════════════════
    // Student - Exam DTOs
    // ═══════════════════════════════════════════════════════════════════════════
    public record ExamAttemptDto(
        int StudentExamId, int ExamId, string ExamTitle, DateTime ExpiresAt, 
        int SecondsRemaining, IEnumerable<QuestionDto> Questions, 
        IEnumerable<SavedAnswerDto> SavedAnswers,
        DateTime? StartedAt = null, DateTime? ServerNowUtc = null);

    public record SavedAnswerDto(int QuestionId, string? AnswerText, string? SelectedOptionId, string Revision = "0");

    public class SaveAnswerRequest
    {
        public int QuestionId { get; set; }
        public string? AnswerText { get; set; }
        public string? SelectedOptionId { get; set; }
        [Required] public string ExpectedRevision { get; set; } = null!;
        // File handling separate
    }

    public record SaveAnswerResultDto(int QuestionId, string Revision, DateTime ServerNowUtc);

    public record ExamResultDto(
        int StudentExamId, decimal? FinalScore, decimal? TotalMarks, decimal? Percentage,
        bool HasPendingManualGrading, IEnumerable<AnswerResultDto> Answers,
        StudentExamStatus Status = StudentExamStatus.InProgress, bool IsReleased = false,
        DateTime? SubmittedAt = null, DateTime? ReleaseAt = null);

    public record AnswerResultDto(
        int QuestionId, string QuestionText, string? YourAnswer, string? CorrectAnswer, 
        decimal MarksAwarded, decimal MaxMarks, AnswerGradingStatus GradingStatus, string? Feedback);

    public record StudentExamGradeDto(
        int StudentExamId, int ExamId, string ExamTitle, string SubjectName, 
        decimal FinalScore, decimal TotalMarks, decimal Percentage, 
        DateTime? SubmittedAt, bool HasPendingManualGrading);

    // ═══════════════════════════════════════════════════════════════════════════
    // Performance DTOs
    // ═══════════════════════════════════════════════════════════════════════════
    public record SubjectPerformanceDto(
        int SubjectId, string SubjectName, decimal AverageExamScore, 
        decimal AverageAssignmentScore, int TotalExamsTaken, int TotalAssignmentsSubmitted);

    public record ClassPerformanceReportDto(
        int ClassId, string ClassName, string SubjectName, 
        decimal ClassAverageScore, IEnumerable<StudentScoreDto> StudentScores);

    public record StudentScoreDto(int StudentId, string StudentName, decimal FinalScore);
}
