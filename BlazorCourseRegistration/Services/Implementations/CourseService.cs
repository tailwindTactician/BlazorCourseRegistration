
using BlazorCourseRegistration.Data;
using BlazorCourseRegistration.Models.DTOs;
using BlazorCourseRegistration.Models.Entities;

using BlazorCourseRegistration.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using BlazorCourseRegistration.Responses;

namespace BlazorCourseRegistration.Services.Implementations
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CourseService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceResponse<List<CourseDto>>> GetAllCoursesAsync()
        {
            var courses = await _context.Courses.ToListAsync();
            return new ServiceResponse<List<CourseDto>>
            {
                Data = _mapper.Map<List<CourseDto>>(courses)
            };
        }

        public async Task<ServiceResponse<CourseDto>> GetCourseByIdAsync(int id)
        {
            var course = await _context.Courses.Include(c => c.Students).FirstOrDefaultAsync(c => c.Id == id);
            if (course == null)
                return new ServiceResponse<CourseDto> { Success = false, Message = "Course not found" };

            return new ServiceResponse<CourseDto>
            {
                Data = _mapper.Map<CourseDto>(course)
            };
        }

        public async Task<ServiceResponse<CourseDto>> CreateCourseAsync(CourseDto newCourse)
        {
            var course = _mapper.Map<Course>(newCourse);
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return new ServiceResponse<CourseDto>
            {
                Data = _mapper.Map<CourseDto>(course)
            };
        }

        public async Task<ServiceResponse<CourseDto>> UpdateCourseAsync(int id, CourseDto updatedCourse)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return new ServiceResponse<CourseDto> { Success = false, Message = "Course not found" };

            _mapper.Map(updatedCourse, course);
            await _context.SaveChangesAsync();

            return new ServiceResponse<CourseDto>
            {
                Data = _mapper.Map<CourseDto>(course)
            };
        }

        public async Task<ServiceResponse<bool>> DeleteCourseAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return new ServiceResponse<bool> { Success = false, Message = "Course not found" };

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return new ServiceResponse<bool> { Data = true };
        }
    }
}
