using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly UniversityTasksDbContext _context;

        public CoursesController(UniversityTasksDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCourses([FromQuery] bool activeOnly = true)
        {
            var query = _context.Courses.AsNoTracking();

            if (activeOnly)
            {
                query = query.Where(c => c.IsActive);
            }

            var courses = await query
                .Select(c => new CourseDto(
                    c.CourseId,
                    c.Code,
                    c.Name,
                    c.Credits,
                    c.Assignments.Count))
                .ToListAsync();

            return Ok(courses);
        }

        [HttpGet("{idCourse}/assignments")]
        public async Task<IActionResult> GetCourseAssignments(int idCourse, [FromQuery] bool publishedOnly = true)
        {
            var courseExists = await _context.Courses.AnyAsync(c => c.CourseId == idCourse);
            if (!courseExists)
            {
                return NotFound("Course not found.");
            }

            var query = _context.Assignments.AsNoTracking().Where(a => a.CourseId == idCourse);

            if (publishedOnly)
            {
                query = query.Where(a => a.IsPublished);
            }

            var assignments = await query
                .Select(a => new AssignmentDto(
                    a.AssignmentId,
                    a.Title,
                    a.DueDate,
                    a.MaxPoints,
                    a.IsPublished,
                    a.Submissions.Count))
                .ToListAsync();

            return Ok(assignments);
        }
    }
}