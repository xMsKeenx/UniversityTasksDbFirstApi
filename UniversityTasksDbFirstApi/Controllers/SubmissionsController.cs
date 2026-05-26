using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;


namespace UniversityTasksDbFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubmissionsController : ControllerBase
    {
        private readonly UniversityTasksDbContext _context;

        public SubmissionsController(UniversityTasksDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSubmission([FromBody] CreateSubmissionDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RepositoryUrl) || !dto.RepositoryUrl.StartsWith("https://"))
                return BadRequest("Invalid repository URL. Must start with https://");

            var student = await _context.Students.FindAsync(dto.StudentId);
            if (student == null || !student.IsActive)
                return BadRequest("Student does not exist or is inactive.");

            var assignment = await _context.Assignments.FindAsync(dto.AssignmentId);
            if (assignment == null || !assignment.IsPublished)
                return BadRequest("Assignment does not exist or is not published.");

            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.StudentId == dto.StudentId && e.CourseId == assignment.CourseId);

            if (enrollment == null || (enrollment.Status != "Active" && enrollment.Status != "Completed"))
                return BadRequest("Student is not enrolled in this course or enrollment is dropped.");

            var existingSubmission = await _context.Submissions
                .AnyAsync(s => s.StudentId == dto.StudentId && s.AssignmentId == dto.AssignmentId);

            if (existingSubmission)
                return Conflict("Student has already submitted this assignment.");

            var submission = new Submission
            {
                AssignmentId = dto.AssignmentId,
                StudentId = dto.StudentId,
                RepositoryUrl = dto.RepositoryUrl,
                SubmittedAt = DateTime.Now,
                Status = assignment.IsOverdue(DateTime.Now) ? "Late" : "Submitted"
            };

            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(CreateSubmission), new { id = submission.SubmissionId }, submission);
        }

        [HttpPut("{idSubmission}/grade")]
        public async Task<IActionResult> GradeSubmission(int idSubmission, [FromBody] GradeSubmissionDto dto)
        {
            var submission = await _context.Submissions
                .Include(s => s.Assignment)
                .FirstOrDefaultAsync(s => s.SubmissionId == idSubmission);

            if (submission == null) return NotFound("Submission not found.");

            if (dto.Score < 0 || dto.Score > submission.Assignment.MaxPoints)
                return BadRequest($"Score must be between 0 and {submission.Assignment.MaxPoints}.");

            submission.Score = dto.Score;
            submission.Feedback = dto.Feedback;
            submission.Status = "Graded";

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("{idSubmission}")]
        public async Task<IActionResult> DeleteSubmission(int idSubmission)
        {
            var submission = await _context.Submissions.FindAsync(idSubmission);

            if (submission == null) return NotFound("Submission not found.");

            if (submission.Status == "Graded")
                return BadRequest("Cannot delete a submission that has already been graded.");

            _context.Submissions.Remove(submission);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}