using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;

namespace MyApp.WebAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")] 
    public class CoursesController : ControllerBase 
    {
        private readonly ICourseService _courseService;
        // private readonly IMapper _mapper;
        private readonly ILogger<CoursesController> _logger;

        public CoursesController(ICourseService courseService, ILogger<CoursesController> logger)
        {
            _courseService = courseService;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResponse<IEnumerable<CourseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll() => Ok(await _courseService.GetAllCoursesAsync());

        [HttpGet("{id}")] 
        [ProducesResponseType(typeof(ApiResponse<CourseDto>), StatusCodes.Status200OK)] 
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseById(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);

            if (course == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Course with ID {id} not found"));
            }
            return Ok(ApiResponse<CourseDto>.SuccessResult(course));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CourseDto>), StatusCodes.Status201Created)] 
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)] 
        public async Task<ActionResult> CreateCourse(CreateCourseDto createCourseDto)
        {
            var course = await _courseService.CreateCourseAsync(createCourseDto);
            var response = ApiResponse<CourseDto>.SuccessResult(course, "Course created successfully");
            return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, response);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CourseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CourseDto>>> UpdateCourse(int id, UpdateCourseDto updateCourseDto)
        {
            var course = await _courseService.UpdateCourseAsync(id, updateCourseDto);

            if (course == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Course with ID {id} not found"));
            }
            return Ok(ApiResponse<CourseDto>.SuccessResult(course, "Course updated successfully"));
        }

        [HttpDelete("{id}")] 
        [ProducesResponseType(StatusCodes.Status204NoContent)] 
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var result = await _courseService.DeleteCourseAsync(id);

            if (!result)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Course with ID {id} not found"));
            }
            return NoContent();
        }
    }
} 