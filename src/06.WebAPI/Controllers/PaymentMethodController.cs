using Microsoft.AspNetCore.Mvc;
using MyApp.Shared.DTOs;
using MyApp.Base;
using MyApp.WebAPI.Configuration;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using MyApp.Application.Features.PaymentMethods.Commands;
using MyApp.Application.Features.PaymentMethods.Queries;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentMethodsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<PaymentMethodsController> _logger;

        public PaymentMethodsController(IMediator mediator, ILogger<PaymentMethodsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<PaymentMethodDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                _logger.LogInformation("Fetching all payment methods");

                var query = new GetAllPaymentMethodsQuery();
                var paymentMethods = await _mediator.Send(query);

                return Ok(new ApiResponse<IEnumerable<PaymentMethodDto>>
                {
                    Success = true,
                    Message = "Payment methods retrieved successfully",
                    Data = paymentMethods
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment methods");
                return Ok(new ApiResponse<IEnumerable<PaymentMethodDto>>
                {
                    Success = true,
                    Message = "Belum ada payment method yang ditambahkan",
                    Data = new List<PaymentMethodDto>()
                });
            }
        }
        /// <remarks>
        /// Memerlukan role **user** atau **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireUserRole)]
        [HttpGet("{id}")] 
        [ProducesResponseType(typeof(ApiResponse<PaymentMethodDto>), StatusCodes.Status200OK)] 
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPaymentMethodById(int id)
        {
            _logger.LogInformation("Fetching payment method with ID: {PaymentMethodId}", id);

            var query = new GetPaymentMethodByIdQuery(id);
            var paymentMethod = await _mediator.Send(query);

            if (paymentMethod == null)
            {
                _logger.LogWarning("Payment method with ID {PaymentMethodId} not found", id);
                return NotFound(ApiResponse<object>.ErrorResult($"Payment method with ID {id} not found"));
            }
            return Ok(ApiResponse<PaymentMethodDto>.SuccessResult(paymentMethod));
        }
        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<PaymentMethodDto>), StatusCodes.Status201Created)] 
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)] 
        public async Task<ActionResult> CreatePaymentMethod(CreatePaymentMethodDto createPaymentMethodDto)
        {
            try
            {
                _logger.LogInformation("Creating new payment method: {PaymentMethodName}", createPaymentMethodDto.Title);
                
                var command = new CreatePaymentMethodCommand(createPaymentMethodDto);
                var paymentMethod = await _mediator.Send(command);
                
                var response = ApiResponse<PaymentMethodDto>.SuccessResult(paymentMethod, "Payment method created successfully");
                return CreatedAtAction(nameof(GetPaymentMethodById), new { id = paymentMethod.Id }, response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to create payment method: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
        }
        /// <remarks>
        /// Memerlukan role **admin**
        /// </remarks>
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<PaymentMethodDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<PaymentMethodDto>>> UpdatePaymentMethod(int id, UpdatePaymentMethodDto updatePaymentMethodDto)
        {
            try
            {
                _logger.LogInformation("Updating payment method with ID: {PaymentMethodId}", id);
                
                var command = new UpdatePaymentMethodCommand(id, updatePaymentMethodDto);
                var paymentMethod = await _mediator.Send(command);

                if (paymentMethod == null)
                {
                    _logger.LogWarning("Payment method with ID {PaymentMethodId} not found for update", id);
                    return NotFound(ApiResponse<object>.ErrorResult($"Payment method with ID {id} not found"));
                }
                return Ok(ApiResponse<PaymentMethodDto>.SuccessResult(paymentMethod, "Payment method updated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to update payment method: {Error}", ex.Message);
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
        public async Task<IActionResult> DeletePaymentMethod(int id)
        {
            _logger.LogInformation("Deleting payment method with ID: {PaymentMethodId}", id);
            
            var command = new DeletePaymentMethodCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
            {
                _logger.LogWarning("Payment method with ID {PaymentMethodId} not found", id);
                return NotFound(ApiResponse<object>.ErrorResult($"Payment method with ID {id} not found"));
            }
            return NoContent();
        }
    }
    
}