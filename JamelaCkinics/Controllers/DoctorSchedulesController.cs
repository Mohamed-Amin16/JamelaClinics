using Application.DTOs.DoctorSchedules;
using Application.Interface;
using Domain.Common;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorSchedulesController : ControllerBase
    {
        private readonly IDoctorScheduleService _scheduleService;

        public DoctorSchedulesController(IDoctorScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        [HttpGet("doctor/{doctorId}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DoctorScheduleResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDoctorSchedules(
            string doctorId,
            [FromQuery] bool? isActive = null,
            [FromQuery] bool onlyFuture = true)
        {
            var result = await _scheduleService.GetDoctorSchedulesAsync(doctorId, isActive, onlyFuture);
            return Ok(result);
        }

        [HttpGet("{scheduleId}")]
        [ProducesResponseType(typeof(ApiResponse<DoctorScheduleResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetScheduleById(int scheduleId)
        {
            var result = await _scheduleService.GetScheduleByIdAsync(scheduleId);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("today")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DoctorScheduleResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTodaySchedules()
        {
            var result = await _scheduleService.GetTodayDoctorSchedulesAsync();
            return Ok(result);
        }

        [HttpGet("doctor/{doctorId}/month/{month}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DoctorScheduleResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDoctorSchedulesByMonth(string doctorId, int month)
        {
            var result = await _scheduleService.GetDoctorSchedulesByMonthAsync(doctorId, month);

            if (!result.IsSuccess)
            {
                if (result.StatusCode == 404)
                    return NotFound(result);

                return BadRequest(result);
            }

            return Ok(result);
        }
        [HttpPost("create")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CreateSchedule([FromBody] CreateDoctorScheduleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _scheduleService.CreateScheduleAsync(dto);

            if (!result.IsSuccess)
            {
                if (result.StatusCode == 404)
                    return NotFound(result);

                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPut("update")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSchedule([FromBody] UpdateDoctorScheduleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _scheduleService.UpdateScheduleAsync(dto);

            if (!result.IsSuccess)
            {
                if (result.StatusCode == 404)
                    return NotFound(result);

                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPatch("toggle-status/{scheduleId}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ToggleScheduleStatus(int scheduleId)
        {
            var result = await _scheduleService.ToggleScheduleStatusAsync(scheduleId);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpDelete("{scheduleId}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSchedule(int scheduleId)
        {
            var result = await _scheduleService.DeleteScheduleAsync(scheduleId);

            if (!result.IsSuccess)
            {
                if (result.StatusCode == 404)
                    return NotFound(result);

                return BadRequest(result);
            }

            return Ok(result);
        }

    
    }
}
