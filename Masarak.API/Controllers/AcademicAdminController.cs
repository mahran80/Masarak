using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Masarak.API.Policies;
using Masarak.Application.DTOs;
using Masarak.Application.Interfaces;
using Masarak.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Masarak.API.Controllers
{
    /// <summary>
    /// Admin endpoints for academic management: grades, subjects, classes,
    /// teaching assignments, and student enrollment.
    /// </summary>
    [ApiController]
    [Route("api/admin")]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    [Produces("application/json")]
    public class AcademicAdminController : ControllerBase
    {
        private readonly IAcademicService _academicService;

        public AcademicAdminController(IAcademicService academicService)
        {
            _academicService = academicService;
        }

  // ── Teachers ──────────────────────────────────────────────────────────

        [HttpGet("teachers")]
        [ProducesResponseType(typeof(IEnumerable<TeacherDto>), 200)]
        public async Task<IActionResult> GetTeachers(
            [FromServices] IAdminUserService adminUserService, 
            CancellationToken ct)
        {
            var teachers = await adminUserService.GetAllTeachersAsync(ct);
            return Ok(teachers);
        }

        [HttpGet("teachers/{id}/specializations")]
        [ProducesResponseType(typeof(IEnumerable<SubjectDto>), 200)]
        public async Task<IActionResult> GetTeacherSpecializations(int id, CancellationToken ct)
        {
            var specializations = await _academicService.GetTeacherSpecializationsAsync(id, ct);
            return Ok(specializations);
        }

        [HttpPut("teachers/{id}/specializations")]
        public async Task<IActionResult> UpdateTeacherSpecializations(int id, [FromBody] UpdateTeacherSpecializationRequest request, CancellationToken ct)
        {
            await _academicService.UpdateTeacherSpecializationAsync(id, request, ct);
            return NoContent();
        }
        
        // ── Grades ──────────────────────────────────────────────────────────

        [HttpGet("grades")]
        [ProducesResponseType(typeof(IEnumerable<GradeDto>), 200)]
        public async Task<IActionResult> GetAllGrades(CancellationToken ct)
        {
            var grades = await _academicService.GetAllGradesAsync(ct);
            return Ok(grades);
        }

        [HttpPost("grades")]
        [ProducesResponseType(typeof(GradeDto), 201)]
        public async Task<IActionResult> CreateGrade([FromBody] CreateGradeRequest request, CancellationToken ct)
        {
            var grade = await _academicService.CreateGradeAsync(request, ct);
            return Ok(grade);
        }

        [HttpPut("grades/{id}")]
        [ProducesResponseType(typeof(GradeDto), 200)]
        public async Task<IActionResult> UpdateGrade(int id, [FromBody] UpdateGradeRequest request, CancellationToken ct)
        {
            try
            {
                var grade = await _academicService.UpdateGradeAsync(id, request, ct);
                return Ok(grade);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        // ── Subjects ────────────────────────────────────────────────────────
        [HttpGet("categories")]
        public async Task<IActionResult> GetAllSubjectCategories(CancellationToken ct)
        {
            var categories = await _academicService.GetAllSubjectCategoriesAsync(ct);
            return Ok(categories);
        }

        [HttpGet("grades/{gradeId}/subjects")]
        [ProducesResponseType(typeof(IEnumerable<SubjectDto>), 200)]
        public async Task<IActionResult> GetSubjectsByGrade(int gradeId, CancellationToken ct)
        {
            var subjects = await _academicService.GetSubjectsByGradeAsync(gradeId, ct);
            return Ok(subjects);
        }

        [HttpGet("subjects")]
        public async Task<IActionResult> GetAllSubjects(CancellationToken ct)
        {
            var subjects = await _academicService.GetAllSubjectsAsync(ct);
            return Ok(subjects);
        }

        [HttpPost("subjects")]
        [ProducesResponseType(typeof(SubjectDto), 201)]
        public async Task<IActionResult> CreateSubject([FromBody] CreateSubjectRequest request, CancellationToken ct)
        {
            try
            {
                var subject = await _academicService.CreateSubjectAsync(request, ct);
                return CreatedAtAction(nameof(GetSubjectsByGrade), new { gradeId = subject.GradeId }, subject);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpPut("subjects/{id}")]
        [ProducesResponseType(typeof(SubjectDto), 200)]
        public async Task<IActionResult> UpdateSubject(int id, [FromBody] UpdateSubjectRequest request, CancellationToken ct)
        {
            try
            {
                var subject = await _academicService.UpdateSubjectAsync(id, request, ct);
                return Ok(subject);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        // ── Classes ─────────────────────────────────────────────────────────

        [HttpGet("grades/{gradeId}/classes")]
        [ProducesResponseType(typeof(IEnumerable<ClassDto>), 200)]
        public async Task<IActionResult> GetClassesByGrade(int gradeId, [FromQuery] int academicYear, CancellationToken ct)
        {
            var classes = await _academicService.GetClassesByGradeAsync(gradeId, academicYear, ct);
            return Ok(classes);
        }

        [HttpPost("classes")]
        [ProducesResponseType(typeof(ClassDto), 201)]
        public async Task<IActionResult> CreateClass([FromBody] CreateClassRequest request, CancellationToken ct)
        {
            try
            {
                var cls = await _academicService.CreateClassAsync(request, ct);
                return CreatedAtAction(nameof(GetClassesByGrade), new { gradeId = cls.GradeId }, cls);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpPut("classes/{id}")]
        [ProducesResponseType(typeof(ClassDto), 200)]
        public async Task<IActionResult> UpdateClass(int id, [FromBody] UpdateClassRequest request, CancellationToken ct)
        {
            try
            {
                var cls = await _academicService.UpdateClassAsync(id, request, ct);
                return Ok(cls);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("classes/{classId}/roster")]
        [ProducesResponseType(typeof(IEnumerable<StudentInClassDto>), 200)]
        public async Task<IActionResult> GetClassRoster(int classId, CancellationToken ct)
        {
            var roster = await _academicService.GetClassRosterAsync(classId, ct);
            return Ok(roster);
        }

        // ── Teaching Assignments ────────────────────────────────────────────

        [HttpGet("classes/{classId}/assignments")]
        [ProducesResponseType(typeof(IEnumerable<TeachingAssignmentDto>), 200)]
        public async Task<IActionResult> GetAssignmentsForClass(int classId, [FromQuery] int academicYear, CancellationToken ct)
        {
            var assignments = await _academicService.GetAssignmentsForClassAsync(classId, academicYear, ct);
            return Ok(assignments);
        }

        [HttpPost("teaching-assignments")]
        [ProducesResponseType(typeof(TeachingAssignmentDto), 201)]
        public async Task<IActionResult> AssignTeacher([FromBody] AssignTeacherRequest request, CancellationToken ct)
        {
            try
            {
                var assignment = await _academicService.AssignTeacherAsync(request, ct);
                return Created("", assignment);
            }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        }

        [HttpDelete("teaching-assignments/{id}")]
        public async Task<IActionResult> UnassignTeacher(int id, CancellationToken ct)
        {
            try
            {
                await _academicService.UnassignTeacherAsync(id, ct);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        // ── Enrollments ─────────────────────────────────────────────────────

        [HttpPost("enrollments")]
        [ProducesResponseType(typeof(StudentClassDto), 201)]
        public async Task<IActionResult> EnrollStudent([FromBody] EnrollStudentRequest request, CancellationToken ct)
        {
            try
            {
                var dto = await _academicService.EnrollStudentAsync(request, ct);
                return Created("", dto);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
            catch (Exception ex) { return StatusCode(500, new { message = ex.Message }); }
        }

        [HttpDelete("enrollments/{id}")]
        public async Task<IActionResult> UnenrollStudent(int id, CancellationToken ct)
        {
            try
            {
                await _academicService.UnenrollStudentAsync(id, ct);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
            catch (Exception ex) { return Conflict(new { message = ex.Message }); }
        }

        // ── Hybrid Enrollments (Admin Review) ────────────────────────────────

        [HttpGet("hybrid-enrollments")]
        [ProducesResponseType(typeof(PagedResult<HybridEnrollmentAdminDto>), 200)]
        public async Task<IActionResult> GetHybridEnrollments(
            [FromServices] ISubscriptionService subscriptionService,
            [FromQuery] int? gradeId,
            [FromQuery] int? academicYear,
            [FromQuery] HybridEnrollmentState? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            var result = await subscriptionService.GetHybridEnrollmentsAsync(gradeId, academicYear, status, page, pageSize, ct);
            return Ok(result);
        }

        [HttpPost("hybrid-enrollments/resolve")]
        [ProducesResponseType(typeof(HybridEnrollmentAdminDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> ResolveHybridEnrollment(
            [FromServices] ISubscriptionService subscriptionService,
            [FromBody] ResolveHybridEnrollmentRequest request,
            CancellationToken ct = default)
        {
            var adminId = GetCurrentUserId();
            if (adminId == null) return Unauthorized();

            try
            {
                var result = await subscriptionService.ResolveAdminReviewAsync(adminId.Value, request, ct);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { code = "NOT_FOUND", message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { code = "BAD_REQUEST", message = ex.Message });
            }
            catch (InvalidOperationException ex) when (ex.Message.StartsWith("409 ", StringComparison.Ordinal))
            {
                return Conflict(new { code = "CONFLICT", message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { code = "BAD_REQUEST", message = ex.Message });
            }
        }

        private int? GetCurrentUserId()
        {
            var claim = User.FindFirstValue("userid")
                        ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                        ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out var id) ? id : null;
        }
    }
}
