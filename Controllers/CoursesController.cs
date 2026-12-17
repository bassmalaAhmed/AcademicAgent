
using Microsoft.AspNetCore.Mvc;
using AcademicAgent.Models;
using AcademicAgent.Data;

namespace AcademicAgent.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Course>> GetCourses()
    {
        return Ok(MockData.Courses);
    }

    [HttpGet("{id}")]
    public ActionResult<Course> GetCourse(int id)
    {
        var course = MockData.Courses
            .FirstOrDefault(c => c.Id == id);

        if (course == null)
            return NotFound(new { message = "Course not found" });

        return Ok(course);
    }
}
