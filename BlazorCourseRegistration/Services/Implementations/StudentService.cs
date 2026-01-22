using AutoMapper;
using BlazorCourseRegistration.Data;
using BlazorCourseRegistration.Models.DTOs;
using BlazorCourseRegistration.Models.Entities;
using BlazorCourseRegistration.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using BlazorCourseRegistration.Responses;

namespace BlazorCourseRegistration.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public StudentService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceResponse<List<StudentDto>>> GetAllStudentsAsync()
        {
            var students = await _context.Students.ToListAsync();
            return new ServiceResponse<List<StudentDto>>
            {
                Data = _mapper.Map<List<StudentDto>>(students)
            };
        }

        public async Task<ServiceResponse<StudentDto>> GetStudentByIdAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return new ServiceResponse<StudentDto> { Success = false, Message = "Student not found" };

            return new ServiceResponse<StudentDto>
            {
                Data = _mapper.Map<StudentDto>(student)
            };
        }

        public async Task<ServiceResponse<StudentDto>> RegisterStudentAsync(CreateStudentDto newStudent)
        {
            var student = _mapper.Map<Student>(newStudent);
            student.RegisteredAt = DateTime.UtcNow;

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return new ServiceResponse<StudentDto>
            {
                Data = _mapper.Map<StudentDto>(student)
            };
        }

        public async Task<ServiceResponse<StudentDto>> UpdateStudentAsync(int id, CreateStudentDto updatedStudent)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return new ServiceResponse<StudentDto> { Success = false, Message = "Student not found" };

            _mapper.Map(updatedStudent, student);
            await _context.SaveChangesAsync();

            return new ServiceResponse<StudentDto>
            {
                Data = _mapper.Map<StudentDto>(student)
            };
        }

        public async Task<ServiceResponse<bool>> DeleteStudentAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return new ServiceResponse<bool> { Success = false, Message = "Student not found" };

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return new ServiceResponse<bool> { Data = true };
        }

        public async Task<ServiceResponse<List<StudentDto>>> GetStudentsByCourseIdAsync(int courseId)
        {
            var students = await _context.Students
                .Where(s => s.CourseId == courseId)
                .ToListAsync();

            return new ServiceResponse<List<StudentDto>>
            {
                Data = _mapper.Map<List<StudentDto>>(students)
            };
        }
    }
}
