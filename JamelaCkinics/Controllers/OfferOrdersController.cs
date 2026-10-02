using Application.DTOs.OfferOrder;
using Application.Interface;
using Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfferOrdersController : ControllerBase
    {
        private readonly IOfferOrderService _offerOrderService;

        public OfferOrdersController(IOfferOrderService offerOrderService)
        {
            _offerOrderService = offerOrderService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<OfferOrderResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllOfferOrders([FromQuery] int? companyId)
        {
            var result = await _offerOrderService.GetAllOfferOrdersAsync(companyId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<OfferOrderResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOfferOrderById(int id)
        {
            var result = await _offerOrderService.GetOfferOrderIdAsync(id);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<OfferOrderResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateOfferOrder([FromBody] CreateOfferOrderDto dto)
        {
            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(employeeId))
            {
                return Unauthorized(new ApiResponse<object>("المستخدم غير مسجل الدخول أو معرف المستخدم مفقود", 401, false));
            }

            var result = await _offerOrderService.CreateOfferOrderAsync(dto, employeeId);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{id}/pay-remaining")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<OfferOrderResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PayRemainingAmount(int id, [FromBody] PayRemainingOfferOrderDto dto)
        {
            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(employeeId))
            {
                return Unauthorized(new ApiResponse<object>("المستخدم غير مسجل الدخول أو معرف المستخدم مفقود", 401, false));
            }

            var result = await _offerOrderService.PayRemainingAmountAsync(id, dto, employeeId);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteOfferOrder(int id)
        {
            var result = await _offerOrderService.DeleteOfferOrderAsync(id);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }

        [HttpGet("company-financial-summary/{companyId}")]
        [ProducesResponseType(typeof(ApiResponse<CompanyFinancialSummaryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCompanyFinancialSummary(int companyId)
        {
            var result = await _offerOrderService.GetCompanyFinancialSummaryAsync(companyId);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }
    }
}
