using Masarak.Domain.Enums;

namespace Masarak.Domain.Entities
{
    /// <summary>
    /// An exam event under a TeachingAssignment.
    ///
    /// Phase 3 additions:
    ///   • ExamStatus lifecycle (Draft → Published → Closed)
    ///   • Instructions field
    ///   • TotalMarks computed from questions sum
    ///   • Factory method Create()
    ///   • Publish() validates questions exist
    ///   • RecalculateTotalMarks() sums question marks
    /// </summary>
    public class Exam
    {
        public int            ExamId       { get; set; }
        public int            AssignmentId { get; set; }   // FK → teaching_assignments.AssignmentId
        public int?           LessonId     { get; set; }   // FK → lessons.LessonId
        public string         Title        { get; set; } = null!;
        public string?        Instructions { get; set; }
        public DateTime       StartTime    { get; set; }
        public DateTime       EndTime      { get; set; }
        public int            DurationMins { get; set; }
        public decimal        MaxScore     { get; set; } = 100;
        public decimal        TotalMarks   { get; set; } = 0;        // computed from questions sum
        public ExamStatus     Status       { get; set; } = ExamStatus.Draft;
        public string         ExamType     { get; set; } = "Quiz";   // Quiz|MidTerm|Final|Practice
        public DateTime       CreatedAt    { get; set; }

        // ── Navigation ──────────────────────────────────────────────────────
        public virtual TeachingAssignment         TeachingAssignment { get; set; } = null!;
        public virtual Lesson?                    Lesson             { get; set; }
        public virtual ICollection<Question>      Questions          { get; set; } = new List<Question>();
        public virtual ICollection<StudentExam>   StudentExams       { get; set; } = new List<StudentExam>();

        // ── Factory ─────────────────────────────────────────────────────────
        public static Exam Create(int assignmentId, int? lessonId, string title, string? instructions,
            DateTime startTime, DateTime endTime, int durationMinutes)
        {
            return new Exam
            {
                AssignmentId = assignmentId,
                LessonId     = lessonId,
                Title        = title,
                Instructions = instructions,
                StartTime    = startTime,
                EndTime      = endTime,
                DurationMins = durationMinutes,
                Status       = ExamStatus.Draft,
                CreatedAt    = DateTime.UtcNow
            };
        }

        public void Publish()
        {
            if (Status == ExamStatus.Published)
                return;
            if (Status == ExamStatus.Closed)
                throw new InvalidOperationException("Cannot publish a closed exam.");

            if (EndTime <= StartTime)
                throw new InvalidOperationException("Exam end time must be after start time.");
            if (DurationMins <= 0)
                throw new InvalidOperationException("Exam duration must be greater than zero.");
            if (Questions == null || !Questions.Any())
                throw new InvalidOperationException("Cannot publish an exam with no questions.");
            if (Questions.Any(q => q.Type == QuestionType.FileUpload))
                throw new InvalidOperationException("FileUpload questions are currently paused and cannot be published.");
            if (Questions.Any(q => q.Marks <= 0))
                throw new InvalidOperationException("All questions must have positive marks.");
            if (Questions.Any(q => q.IsAutoGraded && string.IsNullOrWhiteSpace(q.CorrectAns)))
                throw new InvalidOperationException("All auto-graded questions (MCQ/TrueFalse/FillInBlank) must have a correct answer key.");
            if (Questions.Any(q => q.Options != null && q.Options.Any() &&
                !q.Options.Any(o => string.Equals(o.Label.ToString(), q.CorrectAns?.Trim(), StringComparison.OrdinalIgnoreCase))))
                throw new InvalidOperationException("Question correct answer key must match one of its option labels.");

            RecalculateTotalMarks();
            Status = ExamStatus.Published;
        }

        public void Close()
        {
            if (Status == ExamStatus.Closed)
                return;
            Status = ExamStatus.Closed;
        }

        public void RecalculateTotalMarks()
        {
            TotalMarks = Questions?.Sum(q => q.Marks) ?? 0;
        }

        public void AttachToLesson(int lessonId) => LessonId = lessonId;
        public void DetachFromLesson() => LessonId = null;

        public bool IsPublishedAndOpen(DateTime utcNow)
            => Status == ExamStatus.Published && utcNow >= StartTime && utcNow < EndTime;

        public DateTime ComputeAttemptDeadline(DateTime startedAtUtc)
        {
            var durationDeadline = startedAtUtc.AddMinutes(DurationMins);
            return durationDeadline < EndTime ? durationDeadline : EndTime;
        }
    }
}

