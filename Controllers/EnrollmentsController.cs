
using Microsoft.AspNetCore.Mvc;
using AcademicAgent.Models;
using AcademicAgent.Data;

namespace AcademicAgent.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Enrollment>> GetEnrollments()
    {
        return Ok(MockData.Enrollments);
    }

    [HttpPost]
    public ActionResult<Enrollment> AddEnrollment(
        Enrollment enrollment)
    {
        bool studentExists = MockData.Students
            .Any(s => s.Id == enrollment.StudentId);

        bool courseExists = MockData.Courses
            .Any(c => c.Id == enrollment.CourseId);

        if (!studentExists || !courseExists)
        {
            return BadRequest(new
            {
                message = "Invalid student ID or course ID"
            });
        }

        bool alreadyEnrolled = MockData.Enrollments.Any(e =>
            e.StudentId == enrollment.StudentId &&
            e.CourseId == enrollment.CourseId);

        if (alreadyEnrolled)
        {
            return Conflict(new
            {
                message = "Student is already enrolled in this course"
            });
        }

        enrollment.Id = MockData.Enrollments.Count == 0
            ? 1
            : MockData.Enrollments.Max(e => e.Id) + 1;

        enrollment.Status = "Pending";

        MockData.Enrollments.Add(enrollment);

        return Ok(enrollment);
    }
}
