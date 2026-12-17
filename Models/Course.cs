
namespace AcademicAgent.Models;

public class Course
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public int CreditHours { get; set; }

    public string Instructor { get; set; } = string.Empty;
}
