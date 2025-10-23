using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Configuration;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using MediatR;
using MyApp.WebAPI.Features.MyCourses.Commands;
using MyApp.WebAPI.Features.MyCourses.Queries;

namespace MyApp.WebAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")] 
    public class MyCoursesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<MyCoursesController> _logger;

        public MyCoursesController(IMediator mediator, ILogger<MyCoursesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<MyCourseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllMyCoursesQuery();
            var myCourses = await _mediator.Send(query);
            return Ok(ApiResponse<IEnumerable<MyCourseDto>>.SuccessResult(myCourses));
        }
        
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpGet("my-courses")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<MyCourseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMyCourses()
        {
            // Ambil User ID dari JWT token
            var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            
            if (currentUserIdClaim == null || !int.TryParse(currentUserIdClaim.Value, out int currentUserId))
            {
                return Unauthorized(ApiResponse<object>.ErrorResult("Invalid token"));
            }

            _logger.LogInformation("Fetching courses for User: {UserId}", currentUserId);
            
            var query = new GetMyCoursesByUserIdQuery(currentUserId);
            var myCourses = await _mediator.Send(query);

            var response = ApiResponse<IEnumerable<MyCourseDto>>.SuccessResult(
                myCourses, 
                $"Retrieved {myCourses.Count()} courses for current user"
            );
            
            return Ok(response);
        }
        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpGet("{id}")] 
        [ProducesResponseType(typeof(ApiResponse<MyCourseDto>), StatusCodes.Status200OK)] 
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyCourseById(int id)
        {
            var query = new GetMyCourseByIdQuery(id);
            var myCourse = await _mediator.Send(query);

            if (myCourse == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"MyCourse with ID {id} not found"));
            }
            return Ok(ApiResponse<MyCourseDto>.SuccessResult(myCourse, "MyCourse retrieved successfully"));
        }
        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpGet("User/{userId}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<MyCourseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<MyCourseDto>>>> GetMyCoursesByUserId(int userId)
        {
            _logger.LogInformation("Fetching courses for User: {UserId}", userId);
            
            var query = new GetMyCoursesByUserIdQuery(userId);
            var myCourses = await _mediator.Send(query);

            var response = ApiResponse<IEnumerable<MyCourseDto>>.SuccessResult(
                myCourses, 
                $"Retrieved {myCourses.Count()} courses for user {userId}"
            );
            
            return Ok(response);
        }

        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<MyCourseDto>), StatusCodes.Status201Created)] 
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)] 
        public async Task<ActionResult> CreateMyCourse(CreateMyCourseDto createMyCourseDto)
        {
            try
            {
                var command = new CreateMyCourseCommand(createMyCourseDto);
                var myCourse = await _mediator.Send(command);
                
                var response = ApiResponse<MyCourseDto>.SuccessResult(myCourse, "MyCourse created successfully");
                return CreatedAtAction(nameof(GetMyCourseById), new { id = myCourse.Id }, response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to create MyCourse: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
        }
        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<MyCourseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<MyCourseDto>>> UpdateMyCourse(int id, UpdateMyCourseDto updateMyCourseDto)
        {
            try
            {
                var command = new UpdateMyCourseCommand(id, updateMyCourseDto);
                var myCourse = await _mediator.Send(command);

                if (myCourse == null)
                {
                    return NotFound(ApiResponse<object>.ErrorResult($"MyCourse with ID {id} not found"));
                }
                return Ok(ApiResponse<MyCourseDto>.SuccessResult(myCourse, "MyCourse updated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to update MyCourse: {Error}", ex.Message);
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
        public async Task<IActionResult> DeleteMyCourse(int id)
        {
            var command = new DeleteMyCourseCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"MyCourse with ID {id} not found"));
            }
            return NoContent();
        }
    }
} 