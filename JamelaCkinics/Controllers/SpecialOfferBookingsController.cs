using Application.DTOs.SpecialOfferBooking;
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
    public class SpecialOfferBookingsController : ControllerBase
    {
        private readonly ISpecialOfferBookingService _bookingService;

        public SpecialOfferBookingsController(ISpecialOfferBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<SpecialOfferBookingResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateBooking([FromBody] CreateSpecialOfferBookingDto dto)
        {
            var employeeId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(employeeId))
            {
                return Unauthorized(new ApiResponse<object>("لم يتم التعرف على هوية المستخدم الحالي.", 401, false));
            }

            var result = await _bookingService.CreateBookingAsync(dto, employeeId);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        // 2. تحديث حجز عرض

        [HttpPut]
        [ProducesResponseType(typeof(ApiResponse<SpecialOfferBookingResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateBooking([FromBody] UpdateSpecialOfferBookingDto dto)
        {
            // استخراج معرف المستخدم الحالي من الـ Claims
            var employeeId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(employeeId))
            {
                return Unauthorized(new ApiResponse<object>("لم يتم التعرف على هوية المستخدم الحالي.", 401, false));
            }

            var result = await _bookingService.UpdateBookingAsync(dto, employeeId);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var result = await _bookingService.DeleteBookingAsync(id);
            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<SpecialOfferBookingResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllBookings()
        {
            var result = await _bookingService.GetAllBookingsAsync();
            return Ok(result);
        }

        [Authorize]
        [HttpPost("create-appointment-from-offer")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAppointmentFromOffer([FromBody] CreateAppointmentFromOfferDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<object>("لم يتم التعرف على هوية المستخدم الحالي.", 401, false));
            }

            // استدعاء الخدمة وتمرير بيانات الـ DTO ومعرف المستخدم بشكل منفصل مع تفعل الـ Transaction
            var result = await _bookingService.CreateAppointmentFromSpecialOfferAsync(dto, userId);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }
    }
}