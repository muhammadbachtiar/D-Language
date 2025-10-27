using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;
using MyApp.WebAPI.Configuration;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using MyApp.WebAPI.Features.Courses.Queries;
using MyApp.WebAPI.Features.Courses.Commands;

namespace MyApp.WebAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CoursesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CoursesController> _logger;

        public CoursesController(IMediator mediator, ILogger<CoursesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <remarks> Anonimus dapat mengakses endpoint ini </remarks>
        /// <summary> Get All Courses </summary>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CourseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCourses([FromQuery] CourseFilterParameters? filter = null)
        {
            var query = new GetAllCoursesQuery(filter);
            var courses = await _mediator.Send(query);

            return Ok(new ApiResponse<IEnumerable<CourseDto>>
            {
                Success = true,
                Message = "Courses retrieved successfully",
                Data = courses
            });
        }

        /// <remarks> Anonimus dapat mengakses endpoint ini </remarks>
        /// <summary> Get Course by Category </summary>
        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var query = new GetAllByCategoryIdQuery(categoryId);
            var courses = await _mediator.Send(query);
            return Ok(ApiResponse<IEnumerable<CourseDto>>.SuccessResult(courses));
        }


        /// <remarks> Anonimus dapat mengakses endpoint ini </remarks>
        /// <summary> Get Course by Id </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<CourseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseById(int id)
        {
            var query = new GetCourseByIdQuery(id);
            var course = await _mediator.Send(query);

            if (course == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Course with ID {id} not found"));
            }
            return Ok(ApiResponse<CourseDto>.SuccessResult(course));
        }

        /// <remarks> Memerlukan role **admin** </remarks>
        /// <summary> Create Course </summary>
        [HttpPost]
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [ProducesResponseType(typeof(ApiResponse<CourseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateCourse(CreateCourseDto createCourseDto)
        {
            var command = new CreateCourseCommand(createCourseDto);
            var course = await _mediator.Send(command);

            var response = ApiResponse<CourseDto>.SuccessResult(course, "Course berhasil dibuat");
            return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, response);
        }

        /// <remarks> Memerlukan role **admin** </remarks>
        /// <summary> Update Course </summary>
        [HttpPut("{id}")]
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [ProducesResponseType(typeof(ApiResponse<CourseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CourseDto>>> UpdateCourse(int id, UpdateCourseDto updateCourseDto)
        {
            var command = new UpdateCourseCommand(id, updateCourseDto);
            var course = await _mediator.Send(command);

            if (course == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Course with ID {id} not found"));
            }
            return Ok(ApiResponse<CourseDto>.SuccessResult(course, $"Course with ID {id} updated successfully"));
        }

        /// <remarks> Memerlukan role **admin** </remarks>
        /// <summary> Delete Course </summary>
        [HttpDelete("{id}")]
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [ProducesResponseType(StatusCodes.Status204NoContent)] 
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var command = new DeleteCourseCommand(id);
            var course = await _mediator.Send(command);

            if (!course)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Course with ID {id} not found"));
            }
            // return NoContent();
            return Ok(ApiResponse<CourseDto>.SuccessResult(null, $"Course with ID {id} deleted successfully"));
        }

        /// <remarks> Memerlukan role **admin** </remarks>
        /// <summary> Restore Course </summary>
        [HttpPut("restore/{id}")]
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RestoreCourse(int id)
        {
            var command = new RestoreCourseCommand(id);
            var course = await _mediator.Send(command);

            if (!course)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Course with ID {id} not found"));
            }
            // return NoContent();
            return Ok(ApiResponse<CourseDto>.SuccessResult(null, $"Course with ID {id} restored successfully"));
        }
    }
}