using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;
using MyApp.WebAPI.Configuration;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using MyApp.WebAPI.Features.Cart.Commands;
using MyApp.WebAPI.Features.Cart.Queries;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]

    public class CartController : ControllerBase
    {
        private readonly IMediator _mediator;

        private readonly ILogger<CartController> _logger;

        public CartController(IMediator mediator, ILogger<CartController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpGet]
        [ProducesResponseType(typeof(PagedResponse<IEnumerable<CartDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllCartsQuery();
            var result = await _mediator.Send(query);
            // return Ok(PagedResponse<IEnumerable<CartDto>>.SuccessResult(carts));
            return Ok(result);
        }

        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// 
        /// Otomatis mengambil cart berdasarkan user yang sedang login
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpGet("My-Cart")]
        [ProducesResponseType(typeof(ApiResponse<CartDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMyCart()
        {
            // Ambil User ID dari JWT token
            var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            
            if (currentUserIdClaim == null || !int.TryParse(currentUserIdClaim.Value, out int currentUserId))
            {
                return Unauthorized(ApiResponse<object>.ErrorResult("Invalid token"));
            }
            var query = new GetCartByUserIdQuery(currentUserId);
            var cart = await _mediator.Send(query);

            if (cart == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult("Cart not found for current user"));
            }

            return Ok(ApiResponse<CartDto>.SuccessResult(cart));
        }
        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CartDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCartById(int id)
        {
            var query = new GetCartByIdQuery(id);
            var cart = await _mediator.Send(query);

            if (cart == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Cart with ID {id} not found"));
            }
            return Ok(ApiResponse<CartDto>.SuccessResult(cart));
        }

        
        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CartDto>), StatusCodes.Status201Created)] 
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)] 
        public async Task<ActionResult> CreateCart(CreateCartDto createCartDto)
        {
            var command = new CreateCartCommand(createCartDto);
            var cart = await _mediator.Send(command);

            var response = ApiResponse<CartDto>.SuccessResult(cart, "Cart created successfully");
            return CreatedAtAction(nameof(GetCartById), new { id = cart.Id }, response);
        }
        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CartDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CartDto>>> UpdateCart(int id, UpdateCartDto updateCartDto)
        {
            var command = new UpdateCartCommand(id, updateCartDto);
            var cart = await _mediator.Send(command);

            if (cart == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Cart with ID {id} not found"));
            }
            return Ok(ApiResponse<CartDto>.SuccessResult(cart, "Cart updated successfully"));
        }
        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpDelete("{id}")] 
        [ProducesResponseType(StatusCodes.Status204NoContent)] 
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCart(int id)
        {
            var command = new DeleteCartCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Cart with ID {id} not found"));
            }
            return NoContent();
        }
    }
}