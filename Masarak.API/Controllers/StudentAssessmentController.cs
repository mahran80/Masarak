using System.Security.Claims;
using Masarak.API.Policies;
using Masarak.Application.DTOs;
using Masarak.Application.Exceptions;
using Masarak.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Masarak.API.Controllers
{
    [ApiController]
    [Route("api/student/assessment")]
    [Authorize(Policy = AppPolicies.StudentOnly)]
    [Produces("application/json")]
    public class StudentAssessmentController : ControllerBase
    {
        private readonly IAssessmentService _assessmentService;

        public StudentAssessmentController(IAssessmentService assessmentService)
        {
            _assessmentService = assessmentService;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue("userid") ?? "0");

        // ── Assignments ────────────────────────────────────────────────────────

        [HttpGet("subjects/{subjectId}/assignments")]
        [ProducesResponseType(typeof(IEnumerable<AssignmentDto>), 200)]
        public async Task<IActionResult> GetAssignments(int subjectId, CancellationToken ct)
        {
            var dtos = await _assessmentService.GetStudentAssignmentsAsync(GetUserId(), subjectId, ct);
            return Ok(dtos);
        }

        [HttpPost("assignments/{assignmentId}/submit")]
        [ProducesResponseType(typeof(SubmissionDto), 201)]
        public async Task<IActionResult> SubmitAssignment(int assignmentId, [FromForm] SubmitAssignmentRequest request, IFormFile? file, CancellationToken ct)
        {
            Stream? fileStream = null;
            string? fileName = null;
            string? contentType = null;

            if (file != null)
            {
                fileStream = file.OpenReadStream();
                fileName = file.FileName;
                contentType = file.ContentType;
            }

            var dto = await _assessmentService.SubmitAssignmentAsync(GetUserId(), assignmentId, request.TextContent, fileStream, fileName, contentType, ct);
            return Created("", dto);
        }

        // ── Exams ──────────────────────────────────────────────────────────────

        [HttpGet("subjects/{subjectId}/exams")]
        [ProducesResponseType(typeof(IEnumerable<ExamDto>), 200)]
        public async Task<IActionResult> GetOpenExams(int subjectId, CancellationToken ct)
        {
            var dtos = await _assessmentService.GetOpenExamsForStudentAsync(GetUserId(), subjectId, ct);
            return Ok(dtos);
        }

        [HttpPost("exams/{examId}/start")]
        [ProducesResponseType(typeof(ExamAttemptDto), 200)]
        public async Task<IActionResult> StartExam(int examId, CancellationToken ct)
        {
            var dto = await _assessmentService.StartExamAttemptAsync(GetUserId(), examId, ct);
            return Ok(dto);
        }

        [HttpGet("exams/{examId}/attempt")]
        [ProducesResponseType(typeof(ExamAttemptDto), 200)]
        public async Task<IActionResult> GetExamAttempt(int examId, CancellationToken ct)
        {
            var dto = await _assessmentService.GetExamAttemptAsync(GetUserId(), examId, ct);
            return Ok(dto);
        }

        [HttpPost("student-exams/{studentExamId}/answers")]
        [ProducesResponseType(typeof(SaveAnswerResultDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> SaveAnswer(int studentExamId, [FromForm] SaveAnswerRequest request, IFormFile? file, CancellationToken ct)
        {
            if (file != null)
                return BadRequest(new { message = "File uploads are not supported for exam answers." });

            try
            {
                var result = await _assessmentService.SaveAnswerAsync(GetUserId(), studentExamId, request, null, null, null, ct);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (AnswerRevisionConflictException)
            {
                return Conflict(new { message = "Answer revision conflict. Please refresh and try again." });
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new { message = "Answer revision conflict. Please refresh and try again." });
            }
        }

        [HttpPost("student-exams/{studentExamId}/submit")]
        [ProducesResponseType(typeof(ExamResultDto), 200)]
        public async Task<IActionResult> SubmitExam(int studentExamId, CancellationToken ct)
        {
            var dto = await _assessmentService.SubmitExamAsync(GetUserId(), studentExamId, ct);
            return Ok(dto);
        }

        [HttpGet("student-exams/{studentExamId}/result")]
        [ProducesResponseType(typeof(ExamResultDto), 200)]
        public async Task<IActionResult> GetExamResult(int studentExamId, CancellationToken ct)
        {
            var dto = await _assessmentService.GetStudentExamResultAsync(GetUserId(), studentExamId, ct);
            return Ok(dto);
        }

        [HttpGet("exams/grades")]
        [ProducesResponseType(typeof(IEnumerable<StudentExamGradeDto>), 200)]
        public async Task<IActionResult> GetExamGrades(CancellationToken ct)
        {
            var dtos = await _assessmentService.GetStudentExamGradesAsync(GetUserId(), ct);
            return Ok(dtos);
        }

        // ── Performance ────────────────────────────────────────────────────────

        [HttpGet("performance")]
        [ProducesResponseType(typeof(IEnumerable<SubjectPerformanceDto>), 200)]
        public async Task<IActionResult> GetMyPerformance([FromQuery] string academicYear, CancellationToken ct)
        {
            var dtos = await _assessmentService.GetStudentPerformanceAsync(GetUserId(), academicYear, ct);
            return Ok(dtos);
        }
    }
}
