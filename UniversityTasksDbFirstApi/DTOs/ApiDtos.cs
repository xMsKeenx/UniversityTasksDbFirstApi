using System;
using System.Collections.Generic;

namespace UniversityTasksDbFirstApi.DTOs
{
    public record CourseDto(int IdCourse, string Code, string Name, int Credits, int AssignmentCount);

    public record AssignmentDto(int IdAssignment, string Title, DateTime DueDate, int MaxPoints, bool IsPublished, int SubmissionCount);

    public record StudentDashboardDto(int IdStudent, string IndexNumber, string FullName, bool IsActive,
        List<string> Enrollments, List<SubmissionDto> Submissions);

    public record SubmissionDto(int IdSubmission, string StudentName, string AssignmentTitle, string RepositoryUrl,
        string Status, int? Score, string? Feedback);

    public record CreateSubmissionDto(int AssignmentId, int StudentId, string RepositoryUrl);

    public record GradeSubmissionDto(int Score, string Feedback);
}