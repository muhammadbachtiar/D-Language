using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using MyApp.WebAPI.Configuration;
using MediatR;
using MyApp.WebAPI.Features.InvoiceItems.Commands;
using MyApp.WebAPI.Features.InvoiceItems.Queries;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceItemsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<InvoiceItemsController> _logger;

        public InvoiceItemsController(IMediator mediator, ILogger<InvoiceItemsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<InvoiceItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInvoiceItems()
        {
            var query = new GetAllInvoiceItemsQuery();
            var invoiceItems = await _mediator.Send(query);
            return Ok(ApiResponse<IEnumerable<InvoiceItemDto>>.SuccessResult(invoiceItems));
        }

        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<InvoiceItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetInvoiceItem(int id)
        {
            var query = new GetInvoiceItemByIdQuery(id);
            var invoiceItem = await _mediator.Send(query);

            if (invoiceItem == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult("InvoiceItem not found"));
            }

            return Ok(ApiResponse<InvoiceItemDto>.SuccessResult(invoiceItem));
        }

        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpGet("invoice/{invoiceId}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<InvoiceItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInvoiceItemsByInvoiceId(int invoiceId)
        {
            var query = new GetInvoiceItemsByInvoiceIdQuery(invoiceId);
            var invoiceItems = await _mediator.Send(query);
            return Ok(ApiResponse<IEnumerable<InvoiceItemDto>>.SuccessResult(invoiceItems));
        }

        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpPost("invoice/{invoiceId}")]
        [ProducesResponseType(typeof(ApiResponse<InvoiceItemDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PostInvoiceItem(int invoiceId, CreateInvoiceItemDto createInvoiceItemDto)
        {
            try
            {
                var command = new CreateInvoiceItemCommand(invoiceId, createInvoiceItemDto);
                var invoiceItem = await _mediator.Send(command);
                
                var response = ApiResponse<InvoiceItemDto>.SuccessResult(invoiceItem, "Invoice item created successfully");
                return CreatedAtAction(nameof(GetInvoiceItem), new { id = invoiceItem.Id }, response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to create invoice item: {Error}", ex.Message);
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
        public async Task<IActionResult> DeleteInvoiceItem(int id)
        {
            var command = new DeleteInvoiceItemCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(ApiResponse<object>.ErrorResult("InvoiceItem not found"));
            }

            return NoContent();
        }
    }
}