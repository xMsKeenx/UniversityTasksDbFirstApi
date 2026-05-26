using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly UniversityTasksDbContext _context;

        public StudentsController(UniversityTasksDbContext context)
        {
            _context = context;
        }

        [HttpGet("{idStudent}/dashboard")]
        public async Task<IActionResult> GetStudentDashboard(int idStudent)
        {
            var student = await _context.Students
                .AsNoTracking()
                .Where(s => s.StudentId == idStudent)
                .Select(s => new StudentDashboardDto(
                    s.StudentId,
                    s.IndexNumber,
                    s.FullName,
                    s.IsActive,
                    s.Enrollments.Select(e => e.Course.Name).ToList(),
                    s.Submissions.Select(sub => new SubmissionDto(
                        sub.SubmissionId,
                        s.FullName,
                        sub.Assignment.Title,
                        sub.RepositoryUrl,
                        sub.Status,
                        sub.Score,
                        sub.Feedback
                    )).ToList()
                ))
                .FirstOrDefaultAsync();

            if (student == null)
            {
                return NotFound("Student not found.");
            }

            return Ok(student);
        }
    }
}