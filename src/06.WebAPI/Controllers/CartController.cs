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

    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        private readonly ILogger<CartController> _logger;

        public CartController(ICartService cartService, ILogger<CartController> logger)
        {
            _cartService = cartService;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResponse<IEnumerable<CartDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll() => Ok(await _cartService.GetAllCartsAsync());

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CartDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCartById(int id)
        {
            var cart = await _cartService.GetCartByIdAsync(id);

            if (cart == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Cart with ID {id} not found"));
            }
            return Ok(ApiResponse<CartDto>.SuccessResult(cart));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CartDto>), StatusCodes.Status201Created)] 
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)] 
        public async Task<ActionResult> CreateCart(CreateCartDto createCartDto)
        {
            var cart = await _cartService.CreateCartAsync(createCartDto);
            var response = ApiResponse<CartDto>.SuccessResult(cart, "Cart created successfully");
            return CreatedAtAction(nameof(GetCartById), new { id = cart.Id }, response);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CartDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CartDto>>> UpdateCart(int id, UpdateCartDto updateCartDto)
        {
            var cart = await _cartService.UpdateCartAsync(id, updateCartDto);

            if (cart == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Cart with ID {id} not found"));
            }
            return Ok(ApiResponse<CartDto>.SuccessResult(cart, "Cart updated successfully"));
        }
        
        [HttpDelete("{id}")] 
        [ProducesResponseType(StatusCodes.Status204NoContent)] 
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCart(int id)
        {
            var result = await _cartService.DeleteCartAsync(id);

            if (!result)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Cart with ID {id} not found"));
            }
            return NoContent();
        }
    }
}