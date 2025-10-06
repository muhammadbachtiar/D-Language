using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using MyApp.WebAPI.Models;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CartItemsController : ControllerBase
{
    private readonly ICartItemService _cartItemService;
    private readonly ILogger<CartItemsController> _logger;

    public CartItemsController(ICartItemService cartItemService, ILogger<CartItemsController> logger)
    {
        _cartItemService = cartItemService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CartItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Fetching all cart items");
        var cartItems = await _cartItemService.GetAllCartItemsAsync();
        return Ok(ApiResponse<IEnumerable<CartItemDto>>.SuccessResult(cartItems));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CartItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCartItemById(int id)
    {
        _logger.LogInformation("Fetching cart item with ID: {CartItemId}", id);
        var cartItem = await _cartItemService.GetCartItemByIdAsync(id);
        if (cartItem == null)
        {
            _logger.LogWarning("Cart item with ID {CartItemId} not found", id);
            return NotFound(ApiResponse<object>.ErrorResult($"Cart item with ID {id} not found"));
        }
        return Ok(ApiResponse<CartItemDto>.SuccessResult(cartItem));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CartItemDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCartItem(CreateCartItemDto createCartItemDto)
    {
        try
        {
            _logger.LogInformation("Creating new cart item for CartId: {CartId}, CourseId: {CourseId}, ScheduleId: {ScheduleId}",
                createCartItemDto.CartId, createCartItemDto.CourseId, createCartItemDto.ScheduleId);
            var cartItem = await _cartItemService.CreateCartItemAsync(createCartItemDto);
            var response = ApiResponse<CartItemDto>.SuccessResult(cartItem, "Cart item created successfully");
            return CreatedAtAction(nameof(GetCartItemById), new { id = cartItem.Id }, response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Failed to create cart item: {Error}", ex.Message);
            return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CartItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateCartItem(int id, UpdateCartItemDto updateCartItemDto)
    {
        try
        {
            _logger.LogInformation("Updating cart item with ID: {CartItemId}", id);
            var cartItem = await _cartItemService.UpdateCartItemAsync(id, updateCartItemDto);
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

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCartItem(int id)
    {
        _logger.LogInformation("Deleting cart item with ID: {CartItemId}", id);
        var result = await _cartItemService.DeleteCartItemAsync(id);
        if (!result)
        {
            _logger.LogWarning("Cart item with ID {CartItemId} not found", id);
            return NotFound(ApiResponse<object>.ErrorResult($"Cart item with ID {id} not found"));
        }
        return NoContent();
    }
}