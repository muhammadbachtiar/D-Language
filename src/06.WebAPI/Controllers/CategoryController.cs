using Microsoft.AspNetCore.Mvc;
using MyApp.Shared.DTOs;
using MyApp.WebAPI.Configuration;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using MyApp.Application.Features.Categories.Commands;
using MyApp.Application.Features.Categories.Queries;
using MyApp.Base;
using MyApp.Base.Exceptions;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(IMediator mediator, ILogger<CategoriesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <remarks>
        /// Anonimus dapat mengakses endpoint ini
        /// </remarks>
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CategoryDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] CategoryFilterParameters? filter = null)
        {
            try
            {
                _logger.LogInformation("Fetching all categories with filter: {@Filter}", filter);

                var query = new GetAllCategoriesQuery(filter);
                var categories = await _mediator.Send(query);

                return Ok(new ApiResponse<IEnumerable<CategoryDto>>
                {
                    Success = true,
                    Message = "Categories retrieved successfully",
                    Data = categories
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving categories");
                return Ok(new ApiResponse<IEnumerable<CategoryDto>>
                {
                    Success = true,
                    Message = "Belum ada category yang ditambahkan",
                    Data = new List<CategoryDto>()
                });
            }
        }

        /// <remarks>
        /// Anonimus dapat mengakses endpoint ini
        /// </remarks>
        [AllowAnonymous]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            _logger.LogInformation("Fetching category with ID: {CategoryId}", id);

            var query = new GetCategoryByIdQuery(id);
            var category = await _mediator.Send(query);

            if (category == null)
            {
                _logger.LogWarning("Category with ID {CategoryId} not found", id);
                return NotFound(ApiResponse<object>.ErrorResult($"Category with ID {id} not found"));
            }
            return Ok(ApiResponse<CategoryDto>.SuccessResult(category));
        }

        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            try
            {
                _logger.LogInformation("Creating new category: {CategoryName}", createCategoryDto.Title);

                var command = new CreateCategoryCommand(createCategoryDto);
                var category = await _mediator.Send(command);

                var response = ApiResponse<CategoryDto>.SuccessResult(category, "Category created successfully");
                return CreatedAtAction(nameof(GetCategoryById), new { id = category.Id }, response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to create category: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
        }

        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> UpdateCategory(int id, UpdateCategoryDto updateCategoryDto)
        {
            try
            {
                _logger.LogInformation("Updating category with ID: {CategoryId}", id);

                var command = new UpdateCategoryCommand(id, updateCategoryDto);
                var category = await _mediator.Send(command);

                if (category == null)
                {
                    _logger.LogWarning("Category with ID {CategoryId} not found for update", id);
                    return NotFound(ApiResponse<object>.ErrorResult($"Category with ID {id} not found"));
                }
                return Ok(ApiResponse<CategoryDto>.SuccessResult(category, "Category updated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to update category: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
        }

        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPut("restore/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RestoreCategory(int id)
        {
            try
            {
                _logger.LogInformation("Restoring category with ID: {CategoryId}", id);

                var command = new RestoreCategoryCommand(id);
                var result = await _mediator.Send(command);

                if (!result)
                {
                    _logger.LogWarning("Category with ID {CategoryId} not found for restore", id);
                    return NotFound(ApiResponse<object>.ErrorResult($"Category with ID {id} not found"));
                }
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to restore category: {Error}", ex.Message);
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
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                _logger.LogInformation("Deleting category with ID: {CategoryId}", id);

                var command = new DeleteCategoryCommand(id);
                var result = await _mediator.Send(command);

                if (!result)
                {
                    _logger.LogWarning("Category with ID {CategoryId} not found", id);
                    return NotFound(ApiResponse<object>.ErrorResult($"Category with ID {id} not found"));
                }

                return NoContent();
            }
            catch (BusinessLogicException ex)
            {
                _logger.LogWarning("Business logic error deleting category: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to delete category: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
            catch (ExternalServiceException ex)
            {
                _logger.LogError(ex, "External service error deleting category");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<object>.ErrorResult("An error occurred while deleting the category"));
            }
        }

    }
}