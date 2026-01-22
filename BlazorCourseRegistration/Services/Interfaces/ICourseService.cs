using BlazorCourseRegistration.Models.DTOs;
using BlazorCourseRegistration.Responses;

namespace BlazorCourseRegistration.Services.Interfaces
{
    public interface ICourseService
    {
        Task<ServiceResponse<List<CourseDto>>> GetAllCoursesAsync();
        Task<ServiceResponse<CourseDto>> GetCourseByIdAsync(int id);
        Task<ServiceResponse<CourseDto>> CreateCourseAsync(CourseDto newCourse);
        Task<ServiceResponse<CourseDto>> UpdateCourseAsync(int id, CourseDto updatedCourse);
        Task<ServiceResponse<bool>> DeleteCourseAsync(int id);
    }
}