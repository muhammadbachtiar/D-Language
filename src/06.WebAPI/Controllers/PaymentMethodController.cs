using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;
using MyApp.WebAPI.Configuration;
using Microsoft.AspNetCore.Authorization;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentMethodsController : ControllerBase
    {
        private readonly IPaymentMethodService _paymentMethodService;
        private readonly ILogger<PaymentMethodsController> _logger;

        public PaymentMethodsController(IPaymentMethodService paymentMethodService, ILogger<PaymentMethodsController> logger)
        {
            _paymentMethodService = paymentMethodService;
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
                var paymentMethods = await _paymentMethodService.GetAllPaymentMethodsAsync();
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
            var paymentMethod = await _paymentMethodService.GetPaymentMethodByIdAsync(id);

            if (paymentMethod == null)
            {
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
            var paymentMethod = await _paymentMethodService.CreatePaymentMethodAsync(createPaymentMethodDto);
            var response = ApiResponse<PaymentMethodDto>.SuccessResult(paymentMethod, "Payment method created successfully");
            return CreatedAtAction(nameof(GetPaymentMethodById), new { id = paymentMethod.Id }, response);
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
            var paymentMethod = await _paymentMethodService.UpdatePaymentMethodAsync(id, updatePaymentMethodDto);

            if (paymentMethod == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Payment method with ID {id} not found"));
            }
            return Ok(ApiResponse<PaymentMethodDto>.SuccessResult(paymentMethod, "Payment method updated successfully"));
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
            var result = await _paymentMethodService.DeletePaymentMethodAsync(id);

            if (!result)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"Payment method with ID {id} not found"));
            }
            return NoContent();
        }
    }
    
}