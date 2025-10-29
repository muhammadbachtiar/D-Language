using Microsoft.AspNetCore.Mvc;
using MyApp.Shared.DTOs;
using MyApp.Base;
using MyApp.WebAPI.Configuration;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using MediatR;
using MyApp.Application.Features.Invoices.Commands;
using MyApp.Application.Features.Invoices.Queries;

namespace MyApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<InvoicesController> _logger;

        public InvoicesController(IMediator mediator, ILogger<InvoicesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpGet]
        public async Task<ActionResult<PagedResponse<IEnumerable<InvoiceDto>>>> GetInvoices(
            [FromQuery] PaginationParameters parameters, 
            [FromQuery] string? searchTerm = null)
        {
            var query = new GetAllInvoicesQuery(parameters, searchTerm);
            var result = await _mediator.Send(query);
            
            return Ok(result); 
        }

        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<InvoiceDto>>> GetInvoice(int id)
        {
            var query = new GetInvoiceByIdQuery(id);
            var invoice = await _mediator.Send(query);

            if (invoice == null)
            {
                return NotFound(ApiResponse<InvoiceDto>.ErrorResult("Invoice not found"));
            }

            return Ok(ApiResponse<InvoiceDto>.SuccessResult(invoice));
        }

        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpGet("my-invoices")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<InvoiceDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<IEnumerable<InvoiceDto>>>> GetMyInvoices()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                _logger.LogWarning("Invalid or missing user ID in token");
                return Unauthorized(ApiResponse<object>.ErrorResult("Invalid user authentication"));
            }

            var query = new GetMyInvoicesQuery(userId);
            var invoices = await _mediator.Send(query);
            return Ok(ApiResponse<IEnumerable<InvoiceDto>>.SuccessResult(invoices));
        }

        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<InvoiceDto>>>> GetInvoicesByUserId(int userId)
        {
            var query = new GetInvoicesByUserIdQuery(userId);
            var invoices = await _mediator.Send(query);
            return Ok(ApiResponse<IEnumerable<InvoiceDto>>.SuccessResult(invoices));
        }

        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpPost]
        public async Task<ActionResult<InvoiceDto>> PostInvoice(CreateInvoiceDto createInvoiceDto)
        {
            try
            {
                var command = new CreateInvoiceCommand(createInvoiceDto);
                var invoice = await _mediator.Send(command);
                
                var response = ApiResponse<InvoiceDto>.SuccessResult(invoice, "Invoice created successfully");
                return CreatedAtAction(nameof(GetInvoice), new { id = invoice.Id }, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice");
                return BadRequest(ApiResponse<object>.ErrorResult("Error creating invoice"));
            }
        }

        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoice(int id)
        {
            var command = new DeleteInvoiceCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(new { message = "Invoice not found" });
            }

            return NoContent();
        }
        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpPost("checkout")]
        [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<InvoiceDto>>> Checkout([FromBody] CheckoutDto checkoutDto)
        {
            try
            {
                // Ambil userId dari JWT token
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    _logger.LogWarning("Invalid or missing user ID in token");
                    return Unauthorized(ApiResponse<object>.ErrorResult("Invalid user authentication"));
                }

                if (checkoutDto.CartItemIds == null || checkoutDto.CartItemIds.Count==0)
                {
                    _logger.LogWarning("No cart items selected for checkout");
                    return BadRequest(ApiResponse<object>.ErrorResult("Please select at least one item to checkout"));
                }

                _logger.LogInformation("Processing checkout for User: {UserId}, PaymentMethod: {PaymentMethodId}, Items: {ItemCount}", 
                    userId, checkoutDto.PaymentMethodId, checkoutDto.CartItemIds.Count);

            
                var command = new CheckoutCommand(userId, checkoutDto.PaymentMethodId, checkoutDto.CartItemIds);
                var invoice = await _mediator.Send(command);

                var response = ApiResponse<InvoiceDto>.SuccessResult(invoice, "Checkout completed successfully");
                
                return CreatedAtAction(nameof(GetInvoice), new { id = invoice.Id }, response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Checkout failed. Reason: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during checkout");
                return StatusCode(500, ApiResponse<object>.ErrorResult("Error processing checkout"));
            }
        }

    }
}