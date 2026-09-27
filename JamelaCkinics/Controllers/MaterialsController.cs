using Application.DTOs;
using Application.DTOs.Material;
using Application.Interface;
using Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialsController : ControllerBase
    {
        private readonly IMaterialService _materialService;

        public MaterialsController(IMaterialService materialService)
        {
            _materialService = materialService;
        }

        [HttpGet("get-all-materials")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<MaterialResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllMaterials([FromQuery] PaginationParams queryParams, [FromQuery] bool? isActive)
        {
            var result = await _materialService.GetAllMaterialsAsync(queryParams, isActive);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpGet("get-material-by-id/{id}")]
        [ProducesResponseType(typeof(ApiResponse<MaterialResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<MaterialResponseDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMaterialById(int id)
        {
            var result = await _materialService.GetMaterialByIdAsync(id);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpPost("create-material")]
        [ProducesResponseType(typeof(ApiResponse<MaterialResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<MaterialResponseDto>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateMaterial([FromBody] CreateMaterialDto dto)
        {
            var result = await _materialService.CreateMaterialAsync(dto);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("update-material")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateMaterial([FromBody] UpdateMaterialDto dto)
        {
            var result = await _materialService.UpdateMaterialAsync(dto);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpDelete("delete-material/{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteMaterial(int id)
        {
            var result = await _materialService.DeleteMaterialAsync(id);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpPatch("toggle-status/{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var result = await _materialService.ToggleStatusAsync(id);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }
    }
}