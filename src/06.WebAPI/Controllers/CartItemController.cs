using Microsoft.AspNetCore.Mvc;
using MyApp.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using MyApp.Domain.Entities;
using MyApp.WebAPI.Configuration;
using MediatR;
using MyApp.Application.Features.CartItems.Queries;
using MyApp.Application.Features.CartItems.Commands;
using MyApp.Base;

namespace MyApp.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CartItemsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CartItemsController> _logger;

    public CartItemsController(IMediator mediator, ILogger<CartItemsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    /// <remarks>
    /// Memerlukan role **admin**
    /// </remarks>
    [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CartItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Fetching all cart items");
        var query = new GetAllCartItemsQuery();
        var cartItems = await _mediator.Send(query);
        return Ok(ApiResponse<IEnumerable<CartItemDto>>.SuccessResult(cartItems));
    }
    /// <remarks>
    /// Memerlukan role **user** atau **admin**
    /// </remarks>
    [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CartItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCartItemById(int id)
    {
        _logger.LogInformation("Fetching cart item with ID: {CartItemId}", id);

        var query = new GetCartItemByIdQuery(id);
        var cartItem = await _mediator.Send(query);

        if (cartItem == null)
        {
            _logger.LogWarning("Cart item with ID {CartItemId} not found", id);
            return NotFound(ApiResponse<object>.ErrorResult($"Cart item with ID {id} not found"));
        }

        return Ok(ApiResponse<CartItemDto>.SuccessResult(cartItem));
    }
    /// <remarks>
    /// Memerlukan role **user** atau **admin**
    /// </remarks>
    [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CartItemDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCartItem(CreateCartItemDto createCartItemDto)
    {
        try
        {
            _logger.LogInformation("Creating new cart item for CartId: {CartId}, CourseId: {CourseId}, ScheduleId: {ScheduleId}",
                createCartItemDto.CartId, createCartItemDto.CourseId, createCartItemDto.ScheduleId);
            
            var command = new CreateCartItemCommand(createCartItemDto);
            var cartItem = await _mediator.Send(command);

            var response = ApiResponse<CartItemDto>.SuccessResult(cartItem, "Cart item created successfully");
            
            return CreatedAtAction(nameof(GetCartItemById), new { id = cartItem.Id }, response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Failed to create cart item: {Error}", ex.Message);
            return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
        }
    }
    /// <remarks>
    /// Memerlukan role **user** atau **admin**
    /// </remarks>
    [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CartItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateCartItem(int id, UpdateCartItemDto updateCartItemDto)
    {
        try
        {
            _logger.LogInformation("Updating cart item with ID: {CartItemId}", id);

            var command = new UpdateCartItemCommand(id, updateCartItemDto);
            var cartItem = await _mediator.Send(command);
            
            if (cartItem == null)
            {
                _logger.LogWarning("Cart item with ID {CartItemId} not found for update", id);
                return NotFound(ApiResponse<object>.ErrorResult($"Cart item with ID {id} not found"));
            }
            return Ok(ApiResponse<CartItemDto>.SuccessResult(cartItem, "Cart item updated successfully"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Failed to update cart item: {Error}", ex.Message);
            return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
        }
    }
    /// <remarks>
    /// Memerlukan role **user** atau **admin**
    /// </remarks>
    [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCartItem(int id)
    {
        _logger.LogInformation("Deleting cart item with ID: {CartItemId}", id);

        var command = new DeleteCartItemCommand(id);
        var result = await _mediator.Send(command);

        if (!result)
        {
            _logger.LogWarning("Cart item with ID {CartItemId} not found", id);
            return NotFound(ApiResponse<object>.ErrorResult($"Cart item with ID {id} not found"));
        }
        
        return NoContent();
    }
}