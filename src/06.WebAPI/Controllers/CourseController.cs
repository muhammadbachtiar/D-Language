using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;
using MyApp.WebAPI.Configuration;
using Microsoft.AspNetCore.Authorization;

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
        /// <remarks>
        /// Anonimus dapat mengakses endpoint ini
        /// </remarks>
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(PagedResponse<IEnumerable<CourseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] CourseFilterParameters? filter = null)
        {
            try
            {

                var courses = await _courseService.GetAllCoursesAsync(filter);
                return Ok(new ApiResponse<IEnumerable<CourseDto>>
                {
                    Success = true,
                    Message = "Courses retrieved successfully",
                    Data = courses
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving categories");
                return Ok(new ApiResponse<IEnumerable<CourseDto>>
                {
                    Success = true,
                    Message = "Belum ada category yang ditambahkan",
                    Data = new List<CourseDto>()
                });
            }
        }
        /// <remarks>
        /// Anonimus dapat mengakses endpoint ini
        /// </remarks>
        [AllowAnonymous]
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
        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CourseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateCourse(CreateCourseDto createCourseDto)
        {
            var course = await _courseService.CreateCourseAsync(createCourseDto);
            var response = ApiResponse<CourseDto>.SuccessResult(course, "Course created successfully");
            return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, response);
        }
        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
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

        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPut("restore/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RestoreCourse(int id)
        {
            try
            {
                var result = await _courseService.RestoreCourseAsync(id);

                if (!result)
                {
                    return NotFound(ApiResponse<object>.ErrorResult($"Course with ID {id} not found"));
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
        }
        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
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