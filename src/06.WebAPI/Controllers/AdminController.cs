using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.Configuration;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Features.Admin.Queries;
using MediatR;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IMediator mediator, ILogger<AdminController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <remarks>
        /// Endpoint ini memerlukan role **Admin**.
        /// 
        /// Digunakan untuk menampilkan data dashboard seperti jumlah user, total penjualan, dll.
        /// </remarks>
        [HttpGet("Dashboard-Summary")]
        [ProducesResponseType(typeof(ApiResponse<DashboardDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<DashboardDto>>> GetDashboardSummary()
        {
            try
            {
                _logger.LogInformation("Fetching dashboard summary");

                var query = new GetDashboardSummaryQuery();
                var summary = await _mediator.Send(query);

                Console.WriteLine("Dashboard Summary Retrieved: " + summary.TotalRevenue);

                return Ok(new ApiResponse<DashboardDto>
                {
                    Success = true,
                    Message = "Dashboard summary retrieved successfully",
                    Data = summary
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching dashboard summary");
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving dashboard summary",
                    Data = null
                });
            }
        }

        /// <remarks>
        /// Endpoint untuk mendapatkan data penjualan course per kategori berdasarkan tahun
        /// </remarks>
        [HttpGet("Category-Sales/{year}")]
        [ProducesResponseType(typeof(ApiResponse<List<CategorySalesDataDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ApiResponse<List<CategorySalesDataDto>>>> GetCategorySalesData(int year)
        {
            try
            {
                var query = new GetCategorySalesDataQuery { Year = year };
                var data = await _mediator.Send(query);

                return Ok(new ApiResponse<List<CategorySalesDataDto>>
                {
                    Success = true,
                    Message = "Category sales data retrieved successfully",
                    Data = data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching category sales data for year {Year}", year);
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving category sales data",
                    Data = null
                });
            }
        }

    }
}