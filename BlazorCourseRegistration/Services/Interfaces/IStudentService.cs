using BlazorCourseRegistration.Models.DTOs;
using BlazorCourseRegistration.Responses;

namespace BlazorCourseRegistration.Services.Interfaces
{
    public interface IStudentService
    {
        Task<ServiceResponse<List<StudentDto>>> GetAllStudentsAsync();
        Task<ServiceResponse<StudentDto>> GetStudentByIdAsync(int id);
        Task<ServiceResponse<StudentDto>> RegisterStudentAsync(CreateStudentDto newStudent);
        Task<ServiceResponse<StudentDto>> UpdateStudentAsync(int id, CreateStudentDto updatedStudent);
        Task<ServiceResponse<bool>> DeleteStudentAsync(int id);
        Task<ServiceResponse<List<StudentDto>>> GetStudentsByCourseIdAsync(int courseId);
    }
}