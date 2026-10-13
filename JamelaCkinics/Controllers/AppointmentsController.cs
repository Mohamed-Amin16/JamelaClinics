using Application.DTOs;
using Application.DTOs.Appointment;
using Application.Interface;
using Domain.Common;
using Domain.Enums;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpPost("create-appointment")]
        [Authorize(Roles = "Reception")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(new ApiResponse<bool>("غير مسموح، يرجى تسجيل الدخول", 401, false));

            var result = await _appointmentService.CreateAppointmentAsync(dto, currentUserId);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("get-all-appointments")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<AppointmentResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAppointments([FromQuery] AppointmentQueryParameters queryParams)
        {
            var result = await _appointmentService.GetAppointmentsReportAsync(queryParams);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpGet("export-excel")]
        public async Task<IActionResult> ExportAppointmentsExcel([FromQuery] AppointmentQueryParameters queryParams)
        {
            var excelBytes = await _appointmentService.ExportAppointmentsToExcelAsync(queryParams);

            string fileName = $"Appointments_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        [HttpDelete("hard-delete/{appointmentId}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> HardDeleteAppointment(int appointmentId)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(new ApiResponse<object>("المستخدم غير مسجل الدخول.", 401, false));

            var result = await _appointmentService.HardDeleteAppointmentAsync(appointmentId, currentUserId);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }
        [HttpPatch("{id}/cancel")]
        [Authorize(Roles = "Reception,Admin")]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(new ApiResponse<bool>("غير مصرح، يجب تسجيل الدخول", 401, false));

            var result = await _appointmentService.CancelAppointmentAsync(id, currentUserId);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }



        [HttpPatch("{id}/pay")]
        [Authorize(Roles = "Reception,Admin")]
        public async Task<IActionResult> MarkAsPaid(int id, PaymentMethod paymentMethod)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(new ApiResponse<bool>("غير مصرح، يجب تسجيل الدخول", 401, false));

            var result = await _appointmentService.MarkAppointmentAsPaidAsync(id, paymentMethod, currentUserId);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }
        [HttpPatch("{id}/complete")]
        [Authorize(Roles = "Reception,Doctor")]
        public async Task<IActionResult> CompleteAppointment(int id)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(new ApiResponse<bool>("غير مصرح، يجب تسجيل الدخول", 401, false));

            var result = await _appointmentService.CompleteAppointmentAsync(id, currentUserId);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpGet("schedule/{scheduleId}")]
        //[Authorize(Roles = "Reception,Admin,Doctor")] // حدد الصلاحيات المناسبة حسب سيستمك
        public async Task<IActionResult> GetAppointmentsBySchedule(int scheduleId)
        {
            var result = await _appointmentService.GetAppointmentsByScheduleIdAsync(scheduleId);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpPut("update")]
        [Authorize(Roles = "Reception,Admin")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAppointment([FromBody] UpdateAppointmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(new ApiResponse<bool>("غير مصرح، يجب تسجيل الدخول", 401, false));

            var result = await _appointmentService.UpdateAppointmentAsync(dto, currentUserId);

            if (!result.IsSuccess)
            {
                if (result.StatusCode == 404)
                    return NotFound(result);

                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("statistics")]
        //[Authorize(Roles = "Admin,Employee,Doctor")]
        [ProducesResponseType(typeof(ApiResponse<AppointmentStatisticsResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAppointmentsStatistics([FromQuery] AppointmentStatisticsQueryParameters queryParams)
        {
            var result = await _appointmentService.GetAppointmentsStatisticsAsync(queryParams);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpGet("details-with-materials/{appointmentId}")]
        [ProducesResponseType(typeof(ApiResponse<AppointmentDetailsWithMaterialsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAppointmentDetailsWithMaterials(int appointmentId)
        {
            var result = await _appointmentService.GetAppointmentDetailsWithMaterialsAsync(appointmentId);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }

        [HttpGet("my-today-appointments-summary")]
        [Authorize(Roles = "Doctor")]
        [ProducesResponseType(typeof(ApiResponse<List<AppointmentSummaryResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyTodayAppointmentsSummary()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<object>(null, "غير مرخص لك بالوصول", 401, false));
            }

            var result = await _appointmentService.GetMyTodayAppointmentsSummaryAsync(userId);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }
        [HttpPut("update-materials")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateAppointmentMaterials([FromBody] UpdateAppointmentMaterialsDto model)
        {
            
            var result = await _appointmentService.UpdateAppointmentMaterialsAsync(model);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }

        [HttpDelete("clear-materials/{appointmentId}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ClearAppointmentMaterials(int appointmentId)
        {
            
            var result = await _appointmentService.ClearAppointmentMaterialsAsync(appointmentId);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }
    }
}
