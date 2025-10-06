using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Services;

namespace MyApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceItemsController : ControllerBase
    {
        private readonly IInvoiceItemService _invoiceItemService;
        private readonly ILogger<InvoiceItemsController> _logger;

        public InvoiceItemsController(IInvoiceItemService invoiceItemService, ILogger<InvoiceItemsController> logger)
        {
            _invoiceItemService = invoiceItemService;
            _logger = logger;
        }

        // GET: api/InvoiceItems
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InvoiceItemDto>>> GetInvoiceItems()
        {
            var invoiceItems = await _invoiceItemService.GetAllInvoiceItemsAsync();
            return Ok(invoiceItems);
        }

        // GET: api/InvoiceItems/5
        [HttpGet("{id}")]
        public async Task<ActionResult<InvoiceItemDto>> GetInvoiceItem(int id)
        {
            var invoiceItem = await _invoiceItemService.GetInvoiceItemByIdAsync(id);

            if (invoiceItem == null)
            {
                return NotFound(new { message = "InvoiceItem not found" });
            }

            return Ok(invoiceItem);
        }

        // GET: api/InvoiceItems/invoice/5
        [HttpGet("invoice/{invoiceId}")]
        public async Task<ActionResult<IEnumerable<InvoiceItemDto>>> GetInvoiceItemsByInvoiceId(int invoiceId)
        {
            var invoiceItems = await _invoiceItemService.GetInvoiceItemsByInvoiceIdAsync(invoiceId);
            return Ok(invoiceItems);
        }

        // POST: api/InvoiceItems/invoice/5
        [HttpPost("invoice/{invoiceId}")]
        public async Task<ActionResult<InvoiceItemDto>> PostInvoiceItem(int invoiceId, CreateInvoiceItemDto createInvoiceItemDto)
        {
            try
            {
                var invoiceItem = await _invoiceItemService.CreateInvoiceItemAsync(invoiceId, createInvoiceItemDto);
                return CreatedAtAction(nameof(GetInvoiceItem), new { id = invoiceItem.Id }, invoiceItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice item");
                return BadRequest(new { message = "Error creating invoice item", error = ex.Message });
            }
        }

        // DELETE: api/InvoiceItems/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoiceItem(int id)
        {
            var result = await _invoiceItemService.DeleteInvoiceItemAsync(id);

            if (!result)
            {
                return NotFound(new { message = "InvoiceItem not found" });
            }

            return NoContent();
        }
    }
}