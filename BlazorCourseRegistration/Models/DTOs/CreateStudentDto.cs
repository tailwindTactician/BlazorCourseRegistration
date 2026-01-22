namespace BlazorCourseRegistration.Models.DTOs
{
    public class CreateStudentDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int CourseId { get; set; }
    }
}