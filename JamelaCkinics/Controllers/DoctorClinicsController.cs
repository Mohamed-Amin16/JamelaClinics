using Application.DTOs.DoctorClinic;
using Application.Interface;
using Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorClinicsController : ControllerBase
    {
        private readonly IDoctorClinicService _doctorClinicService;

        public DoctorClinicsController(IDoctorClinicService doctorClinicService)
        {
            _doctorClinicService = doctorClinicService;
        }

        [HttpPost("assign")]
        //[Authorize(Roles = "Admin,Manager")] 
        [ProducesResponseType(typeof(ApiResponse<DoctorClinicResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AssignDoctorToClinic([FromBody] AssignDoctorToClinicDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _doctorClinicService.AssignDoctorToClinicAsync(dto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpPut("{id}")]
        //[Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(typeof(ApiResponse<DoctorClinicResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateDoctorClinic(int id, [FromBody] UpdateDoctorClinicDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _doctorClinicService.UpdateDoctorClinicAsync(id, dto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("doctor/{doctorId}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DoctorClinicResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetClinicsByDoctorId(string doctorId)
        {
            var result = await _doctorClinicService.GetClinicsByDoctorIdAsync(doctorId);
            return Ok(result);
        }

        [HttpGet("clinic/{clinicId}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DoctorClinicResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDoctorsByClinicId(int clinicId)
        {
            var result = await _doctorClinicService.GetDoctorsByClinicIdAsync(clinicId);
            return Ok(result);
        }

        [HttpDelete("doctor/{doctorId}/clinic/{clinicId}")]
        //[Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveDoctorFromClinic(string doctorId, int clinicId)
        {
            var result = await _doctorClinicService.RemoveDoctorFromClinicAsync(doctorId, clinicId);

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
