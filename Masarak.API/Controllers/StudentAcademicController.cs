using System.Security.Claims;
using Masarak.API.Policies;
using Masarak.Application.DTOs;
using Masarak.Application.Interfaces;
using Masarak.Domain.Enums;
using Masarak.Domain.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Masarak.Infrastructure.Persistence;

namespace Masarak.API.Controllers
{
    /// <summary>
    /// Student endpoints: view enrolled class, courses, and weekly schedule.
    /// </summary>
    [ApiController]
    [Route("api/student")]
    [Authorize(Policy = AppPolicies.StudentOnly)]
    [Produces("application/json")]
    public class StudentAcademicController : ControllerBase
    {
        private readonly ISessionService _sessionService;
        private readonly Context _context;
        private readonly IAgoraTokenService _agoraTokenService;

        public StudentAcademicController(ISessionService sessionService, Context context, IAgoraTokenService agoraTokenService)
        {
            _sessionService = sessionService;
            _context = context;
            _agoraTokenService = agoraTokenService;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue("userid") ?? "0");

        [HttpGet("my-class")]
        [ProducesResponseType(typeof(StudentEnrollmentDto), 200)]
        public async Task<IActionResult> GetMyClass([FromQuery] int? academicYear, CancellationToken ct)
        {
            var year = academicYear ?? AcademicYear.Current().Year;
            try
            {
                var enrollment = await _sessionService.GetStudentEnrollmentAsync(GetUserId(), year, ct);
                if (enrollment == null) return NotFound(new { message = "Not enrolled in any class for this academic year." });
                return Ok(enrollment);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("courses")]
        [ProducesResponseType(typeof(IEnumerable<object>), 200)]
        public async Task<IActionResult> GetCourses([FromQuery] int? academicYear, CancellationToken ct)
        {
            var year = academicYear ?? AcademicYear.Current().Year;
            var userId = GetUserId();
            
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId, ct);
            if (student == null) return NotFound("Student not found.");

            var enrollment = await _context.StudentClasses
                .Include(sc => sc.Class).ThenInclude(c => c.Grade)
                .Include(sc => sc.StudentClassSubjects)
                .FirstOrDefaultAsync(sc => sc.StudentId == student.StudentId && sc.IsActive && sc.AcademicYear == year, ct);

            if (enrollment == null) return Ok(Array.Empty<object>());

            IQueryable<Masarak.Domain.Entities.TeachingAssignment> taQuery = _context.TeachingAssignments
                .Include(ta => ta.Subject)
                .Include(ta => ta.Teacher).ThenInclude(t => t.User)
                .Where(ta => ta.ClassId == enrollment.ClassId && ta.IsActive && ta.AcademicYear == year);

            if (enrollment.EnrollmentType == EnrollmentType.PerSubject)
            {
                var enrolledSubjectIds = enrollment.StudentClassSubjects.Select(scs => scs.SubjectId).ToHashSet();

                // Also enforce active PerSubject subscription subject boundaries if present
                var now = DateTime.UtcNow;
                var activeSub = await _context.Subscriptions
                    .Include(s => s.Plan)
                    .Include(s => s.SubscriptionSubjects)
                    .Where(s => s.UserId == userId &&
                                s.Status == SubscriptionStatus.Active &&
                                s.StartDate <= now &&
                                s.EndDate >= now &&
                                s.Plan.IsActive)
                    .OrderByDescending(s => s.EndDate)
                    .FirstOrDefaultAsync(ct);

                if (activeSub?.Plan?.Type == PlanType.PerSubject && activeSub.SubscriptionSubjects.Any())
                {
                    var subSubjectIds = activeSub.SubscriptionSubjects.Select(ss => ss.SubjectId).ToHashSet();
                    enrolledSubjectIds.IntersectWith(subSubjectIds);
                }

                taQuery = taQuery.Where(ta => enrolledSubjectIds.Contains(ta.SubjectId));
            }

            var courses = await taQuery
                .Select(ta => new
                {
                    SubjectId = ta.SubjectId,
                    SubjectName = ta.Subject.Name,
                    SubjectArabicName = ta.Subject.NameAr ?? ta.Subject.Name,
                    Description = ta.Subject.Description,
                    TeacherName = ta.Teacher.User.FullName,
                    GradeName = enrollment.Class.Grade.Name
                })
                .ToListAsync(ct);

            return Ok(courses);
        }

        [HttpGet("schedule")]
        [ProducesResponseType(typeof(WeeklyScheduleDto), 200)]
        public async Task<IActionResult> GetMySchedule(
            [FromQuery] DateTime? weekStart, [FromQuery] int? academicYear, CancellationToken ct)
        {
            var year = academicYear ?? AcademicYear.Current().Year;
            // Default to Monday of current week
            var start = weekStart ?? DateTime.UtcNow.Date.AddDays(-(int)DateTime.UtcNow.DayOfWeek + (int)DayOfWeek.Monday);
            try
            {
                var schedule = await _sessionService.GetStudentScheduleAsync(GetUserId(), year, start, ct);
                return Ok(schedule);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("sessions/{id}")]
        [ProducesResponseType(typeof(SessionDto), 200)]
        public async Task<IActionResult> GetSession(int id, CancellationToken ct)
        {
            try
            {
                var session = await _sessionService.GetStudentSessionByIdAsync(GetUserId(), id, ct);
                return Ok(session);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("sessions/{id}/token")]
        public async Task<IActionResult> GetAgoraToken(int id, CancellationToken ct)
        {
            var userId = GetUserId();
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId, ct);
            if (student == null) return NotFound(new { message = "Student profile not found." });

            SessionDto session;
            try
            {
                session = await _sessionService.GetStudentSessionByIdAsync(userId, id, ct);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }

            var activeClass = await _context.StudentClasses
                .Include(sc => sc.StudentClassSubjects)
                .FirstOrDefaultAsync(sc => sc.StudentId == student.StudentId && sc.ClassId == session.ClassId && sc.IsActive, ct);

            if (activeClass == null)
            {
                return StatusCode(403, new { message = "You are not enrolled in the class for this session." });
            }

            var fullSession = await _context.Sessions
                .Include(s => s.TeachingAssignment)
                .FirstOrDefaultAsync(s => s.SessionId == id, ct);

            if (fullSession?.TeachingAssignment != null && activeClass.EnrollmentType == EnrollmentType.PerSubject)
            {
                var isSubjectEntitled = activeClass.StudentClassSubjects.Any(scs => scs.SubjectId == fullSession.TeachingAssignment.SubjectId);
                if (!isSubjectEntitled)
                {
                    return StatusCode(403, new { message = "Forbidden: Student is not enrolled in this specific subject for this class." });
                }
            }

            if (session.Status != SessionStatus.Live)
            {
                return BadRequest(new { message = "Session is not currently live." });
            }

            string channelName = id.ToString();
            string uid = userId.ToString();
            string token = _agoraTokenService.GenerateRtcToken(channelName, uid, "publisher");
            return Ok(new { appId = _agoraTokenService.AppId, token, channelName, uid });
        }
    }
}
