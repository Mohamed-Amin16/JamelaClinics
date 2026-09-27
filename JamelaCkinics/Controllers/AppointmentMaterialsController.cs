using Application.DTOs.AppointmentMaterial;
using Application.Interface;
using Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentMaterialsController : ControllerBase
    {
        private readonly IAppointmentMaterialService _appointmentMaterialService;

        public AppointmentMaterialsController(IAppointmentMaterialService appointmentMaterialService)
        {
            _appointmentMaterialService = appointmentMaterialService;
        }

        [HttpPost("add-material")]
        public async Task<ActionResult<ApiResponse<bool>>> AddMaterialToAppointment([FromBody] AddMaterialToAppointmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _appointmentMaterialService.AddMaterialToAppointmentAsync(dto);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }
        [HttpDelete("remove-material/{appointmentMaterialId}")]
        public async Task<ActionResult<ApiResponse<bool>>> RemoveMaterialFromAppointment(int appointmentMaterialId)
        {
            var result = await _appointmentMaterialService.RemoveMaterialFromAppointmentAsync(appointmentMaterialId);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }

        [HttpGet("appointment/{appointmentId}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AppointmentMaterialDetailsDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAppointmentMaterials(int appointmentId)
        {
            var result = await _appointmentMaterialService.GetAppointmentMaterialsAsync(appointmentId);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }
    }

}
