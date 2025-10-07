using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;

namespace MyApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;
        private readonly ILogger<InvoicesController> _logger;

        public InvoicesController(IInvoiceService invoiceService, ILogger<InvoicesController> logger)
        {
            _invoiceService = invoiceService;
            _logger = logger;
        }

        // GET: api/Invoices
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InvoiceDto>>> GetInvoices()
        {
            var invoices = await _invoiceService.GetAllInvoicesAsync();
            return Ok(invoices);
        }

        // GET: api/Invoices/5
        [HttpGet("{id}")]
        public async Task<ActionResult<InvoiceDto>> GetInvoice(int id)
        {
            var invoice = await _invoiceService.GetInvoiceByIdAsync(id);

            if (invoice == null)
            {
                return NotFound(new { message = "Invoice not found" });
            }

            return Ok(invoice);
        }

        // GET: api/Invoices/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<InvoiceDto>>> GetInvoicesByUserId(int userId)
        {
            var invoices = await _invoiceService.GetInvoicesByUserIdAsync(userId);
            return Ok(invoices);
        }

        // POST: api/Invoices
        [HttpPost]
        public async Task<ActionResult<InvoiceDto>> PostInvoice(CreateInvoiceDto createInvoiceDto)
        {
            try
            {
                var invoice = await _invoiceService.CreateInvoiceAsync(createInvoiceDto);
                return CreatedAtAction(nameof(GetInvoice), new { id = invoice.Id }, invoice);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice");
                return BadRequest(new { message = "Error creating invoice", error = ex.Message });
            }
        }

        // DELETE: api/Invoices/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoice(int id)
        {
            var result = await _invoiceService.DeleteInvoiceAsync(id);

            if (!result)
            {
                return NotFound(new { message = "Invoice not found" });
            }

            return NoContent();
        }

        [HttpPost("Checkout")]
        [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceDto>> Checkout(CheckoutDto checkoutDto)
        {
            try
            {
                _logger.LogInformation("Processing checkout for User: {UserId}", checkoutDto.UserId);
                
                var invoice = await _invoiceService.CheckoutAsync(checkoutDto);
                var response = ApiResponse<InvoiceDto>.SuccessResult(invoice, "Checkout completed successfully");
                
                return CreatedAtAction(nameof(GetInvoice), new { id = invoice.Id }, response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Checkout failed for User: {UserId}. Reason: {Error}", 
                    checkoutDto.UserId, ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during checkout for User: {UserId}", checkoutDto.UserId);
                return BadRequest(ApiResponse<object>.ErrorResult("Error processing checkout"));
            }
        }
    }
}