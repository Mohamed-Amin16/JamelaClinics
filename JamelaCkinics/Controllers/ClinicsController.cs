using Application.DTOs.Clinics;
using Application.Interface;
using Domain.Common;
using Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicsController : ControllerBase
    {
        private readonly IClinicServices _clinicService;

        public ClinicsController(IClinicServices clinicService)
        {
            _clinicService = clinicService;
        }

        [HttpPost("create-clinic")]
        [ProducesResponseType(typeof(ApiResponse<ClinicResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateClinic( CreateClinicDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _clinicService.CreateClinicAsync(dto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ClinicResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllClinics()
        {
            var result = await _clinicService.GetAllClinicsAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<ClinicResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetClinicById(int id)
        {
            var result = await _clinicService.GetClinicByIdAsync(id);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
        [HttpPut("update-clinic/{id:int}")]

        [ProducesResponseType(typeof(ApiResponse<ClinicResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateClinic(int id, UpdateClinicDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _clinicService.UpdateClinicAsync(id, dto);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpDelete("delete-clinic/{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteClinic(int id)
        {
            var result = await _clinicService.DeleteClinicAsync(id);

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
