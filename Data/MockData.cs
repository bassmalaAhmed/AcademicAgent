
using AcademicAgent.Models;

namespace AcademicAgent.Data;

public static class MockData
{
    public static List<Student> Students { get; set; } = new()
    {
        new Student
        {
            Id = 1,
            Name = "Ahmed Mohamed",
            Email = "ahmed@example.com",
            Department = "Computer Science",
            Level = 3
        },
        new Student
        {
            Id = 2,
            Name = "Sara Ali",
            Email = "sara@example.com",
            Department = "Information Systems",
            Level = 2
        },
        new Student
        {
            Id = 3,
            Name = "Omar Hassan",
            Email = "omar@example.com",
            Department = "Artificial Intelligence",
            Level = 4
        }
    };

    public static List<Course> Courses { get; set; } = new()
    {
        new Course
        {
            Id = 1,
            Name = "Machine Learning",
            Code = "AI301",
            CreditHours = 3,
            Instructor = "Dr. Ahmed"
        },
        new Course
        {
            Id = 2,
            Name = "Database Systems",
            Code = "CS202",
            CreditHours = 3,
            Instructor = "Dr. Sara"
        },
        new Course
        {
            Id = 3,
            Name = "Web Development",
            Code = "CS305",
            CreditHours = 4,
            Instructor = "Dr. Mohamed"
        }
    };

    public static List<Enrollment> Enrollments { get; set; } = new()
    {
        new Enrollment
        {
            Id = 1,
            StudentId = 1,
            CourseId = 1,
            Status = "Approved"
        },
        new Enrollment
        {
            Id = 2,
            StudentId = 2,
            CourseId = 2,
            Status = "Pending"
        }
    };
}
