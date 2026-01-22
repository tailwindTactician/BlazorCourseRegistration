namespace BlazorCourseRegistration.Models.Entities;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Level { get; set; } = null!;
    public int DurationInHours { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();
}