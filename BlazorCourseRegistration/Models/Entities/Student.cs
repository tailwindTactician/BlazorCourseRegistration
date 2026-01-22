namespace BlazorCourseRegistration.Models.Entities;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime RegisteredAt { get; set; }

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}