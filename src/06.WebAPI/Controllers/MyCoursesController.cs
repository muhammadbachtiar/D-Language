using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;
using MyApp.WebAPI.Configuration;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace MyApp.WebAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")] 
    public class MyCoursesController : ControllerBase
    {
        private readonly IMyCourseService _myCourseService;
        private readonly ILogger<MyCoursesController> _logger;

        public MyCoursesController(IMyCourseService myCourseService, ILogger<MyCoursesController> logger)
        {
            _myCourseService = myCourseService;
            _logger = logger;
        }
        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpGet]
        [ProducesResponseType(typeof(PagedResponse<IEnumerable<MyCourseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll() => Ok(await _myCourseService.GetAllMyCoursesAsync());
        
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
            
            var myCourses = await _myCourseService.GetMyCoursesByUserIdAsync(currentUserId);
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
            var myCourse = await _myCourseService.GetMyCourseByIdAsync(id);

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
            
            var myCourses = await _myCourseService.GetMyCoursesByUserIdAsync(userId);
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
            var myCourse = await _myCourseService.CreateMyCourseAsync(createMyCourseDto);
            var response = ApiResponse<MyCourseDto>.SuccessResult(myCourse, "MyCourse created successfully");
            return CreatedAtAction(nameof(GetMyCourseById), new { id = myCourse.Id }, response);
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
            var myCourse = await _myCourseService.UpdateMyCourseAsync(id, updateMyCourseDto);

            if (myCourse == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"MyCourse with ID {id} not found"));
            }
            return Ok(ApiResponse<MyCourseDto>.SuccessResult(myCourse, "MyCourse updated successfully"));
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
            var result = await _myCourseService.DeleteMyCourseAsync(id);

            if (!result)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"MyCourse with ID {id} not found"));
            }
            return NoContent();
        }
    }
} 