
using Microsoft.AspNetCore.Mvc;
using AcademicAgent.Models;
using AcademicAgent.Data;

namespace AcademicAgent.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetStudents()
    {
        return Ok(MockData.Students);
    }

    [HttpGet("{id}")]
    public ActionResult<Student> GetStudent(int id)
    {
        var student = MockData.Students
            .FirstOrDefault(s => s.Id == id);

        if (student == null)
            return NotFound(new { message = "Student not found" });

        return Ok(student);
    }

    [HttpPost]
    public ActionResult<Student> AddStudent(Student student)
    {
        student.Id = MockData.Students.Count == 0
            ? 1
            : MockData.Students.Max(s => s.Id) + 1;

        MockData.Students.Add(student);

        return CreatedAtAction(
            nameof(GetStudent),
            new { id = student.Id },
            student
        );
    }
}
