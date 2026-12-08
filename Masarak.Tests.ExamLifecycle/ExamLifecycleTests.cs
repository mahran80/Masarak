using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Domain.Services;

namespace Masarak.Tests.ExamLifecycle;

public class ExamLifecycleTests
{
    private static readonly DateTime OpenUtc = new(2026, 5, 1, 8, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime MidWindowUtc = new(2026, 5, 1, 8, 25, 0, DateTimeKind.Utc);
    private static readonly DateTime EndUtc = new(2026, 5, 1, 8, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void T_EXM_03_Exam_IsPublishedAndOpen_ReturnsTrue_AtExactOpenAndMidWindow_AndFalseAtExactEnd()
    {
        var exam = Exam.Create(
            assignmentId: 10,
            lessonId: null,
            title: "Midterm",
            instructions: null,
            startTime: OpenUtc,
            endTime: EndUtc,
            durationMinutes: 20);

        exam.Questions.Add(new Question
        {
            Type = QuestionType.FillInBlank,
            QuestionText = "2 + 2 = ___",
            Marks = 5,
            OrderNum = 1,
            CorrectAns = "4"
        });

        Assert.False(exam.IsPublishedAndOpen(OpenUtc));
        exam.Publish();

        Assert.True(exam.IsPublishedAndOpen(OpenUtc));
        Assert.True(exam.IsPublishedAndOpen(MidWindowUtc));
        Assert.False(exam.IsPublishedAndOpen(EndUtc));
    }

    [Fact]
    public void Exam_Publish_ThrowsInvalidOperationException_WhenFillInBlankMissingCorrectAns()
    {
        var exam = Exam.Create(
            assignmentId: 10,
            lessonId: null,
            title: "Midterm",
            instructions: null,
            startTime: OpenUtc,
            endTime: EndUtc,
            durationMinutes: 20);

        exam.Questions.Add(new Question
        {
            Type = QuestionType.FillInBlank,
            QuestionText = "2 + 2 = ___",
            Marks = 5,
            OrderNum = 1,
            CorrectAns = "   "
        });

        Assert.Throws<InvalidOperationException>(() => exam.Publish());
    }

    [Fact]
    public void T_EXM_03_Exam_IsPublishedAndOpen_ReturnsFalse_WhenDraftOrClosed()
    {
        var draftExam = new Exam
        {
            AssignmentId = 10,
            Title = "Draft Exam",
            StartTime = OpenUtc,
            EndTime = EndUtc,
            DurationMins = 20,
            Status = ExamStatus.Draft
        };

        var closedExam = Exam.Create(
            assignmentId: 10,
            lessonId: null,
            title: "Closed Exam",
            instructions: null,
            startTime: OpenUtc,
            endTime: EndUtc,
            durationMinutes: 20);
        closedExam.Close();

        Assert.False(draftExam.IsPublishedAndOpen(MidWindowUtc));
        Assert.False(closedExam.IsPublishedAndOpen(MidWindowUtc));
    }

    [Fact]
    public void T_EXM_03_StudentExam_Begin_UsesDuration_AtExactOpen_AndClampsToExamEnd_At0825AndExactEnd()
    {
        var atOpen = StudentExam.Begin(examId: 1, studentId: 100, durationMinutes: 20, startedAtUtc: OpenUtc, examEndTimeUtc: EndUtc);
        var at0825 = StudentExam.Begin(examId: 1, studentId: 101, durationMinutes: 20, startedAtUtc: MidWindowUtc, examEndTimeUtc: EndUtc);
        var atEnd = StudentExam.Begin(examId: 1, studentId: 102, durationMinutes: 20, startedAtUtc: EndUtc, examEndTimeUtc: EndUtc);

        Assert.Equal(OpenUtc.AddMinutes(20), atOpen.ExpiresAt);
        Assert.Equal(EndUtc, at0825.ExpiresAt);
        Assert.Equal(EndUtc, atEnd.ExpiresAt);
        Assert.Equal(StudentExamStatus.InProgress, atOpen.Status);
    }

    [Fact]
    public void T_EXM_09_ExamTimerEnforcer_IsWithinTimeWindow_ReturnsTrueBeforeDeadline_AndFalseAtDeadlineEquality()
    {
        var enforcer = new ExamTimerEnforcer();
        var attempt = StudentExam.Begin(examId: 1, studentId: 100, durationMinutes: 20, startedAtUtc: OpenUtc, examEndTimeUtc: EndUtc);
        var deadline = OpenUtc.AddMinutes(20);

        Assert.True(enforcer.IsWithinTimeWindow(attempt, deadline.AddTicks(-1)));
        Assert.False(enforcer.IsWithinTimeWindow(attempt, deadline));
    }

    [Fact]
    public void T_EXM_09_StudentExam_MarkSubmitted_PersistsExplicitUtcTimestampAndSubmittedStatus()
    {
        var attempt = StudentExam.Begin(examId: 1, studentId: 100, durationMinutes: 20, startedAtUtc: OpenUtc, examEndTimeUtc: EndUtc);
        var submittedAtUtc = new DateTime(2026, 5, 1, 8, 15, 30, DateTimeKind.Utc);

        attempt.MarkSubmitted(submittedAtUtc);

        Assert.Equal(submittedAtUtc, attempt.SubmittedAt);
        Assert.Equal(StudentExamStatus.Submitted, attempt.Status);
    }

    [Fact]
    public void T_EXM_SQL_01_PartialDomain_StudentAnswer_InitialRevision_IsZero()
    {
        var answer = new StudentAnswer
        {
            StudentExamId = 1,
            QuestionId = 1,
            AnswerText = "42"
        };

        Assert.Equal(0L, answer.Revision);
    }
}
