using Application.DTOs.SpecialOffer;
using Application.Interface;
using Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecialOffersController : ControllerBase
    {
        private readonly ISpecialOfferService _specialOfferService;

        public SpecialOffersController(ISpecialOfferService specialOfferService)
        {
            _specialOfferService = specialOfferService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SpecialOfferResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSpecialOffer([FromBody] CreateSpecialOfferDto dto)
        {
            var result = await _specialOfferService.CreateSpecialOfferAsync(dto);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SpecialOfferResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSpecialOfferById(int id)
        {
            var result = await _specialOfferService.GetSpecialOfferByIdAsync(id);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }
        [HttpGet("reports/{offerId}")]
        [ProducesResponseType(typeof(ApiResponse<SpecialOfferReportDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSpecialOfferReportById(int offerId)
        {
            var result = await _specialOfferService.GetSpecialOfferReportByIdAsync(offerId);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<SpecialOfferResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllSpecialOffers([FromQuery] bool? onlyActive)
        {
            var result = await _specialOfferService.GetAllSpecialOffersAsync(onlyActive);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }

        [HttpPut]
        [ProducesResponseType(typeof(ApiResponse<SpecialOfferResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateSpecialOffer([FromBody] UpdateSpecialOfferDto dto)
        {
            var result = await _specialOfferService.UpdateSpecialOfferAsync(dto);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteSpecialOffer(int id)
        {
            var result = await _specialOfferService.DeleteSpecialOfferAsync(id);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }

        [HttpPatch("{id}/toggle-status")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ToggleSpecialOfferStatus(int id)
        {
            var result = await _specialOfferService.ToggleSpecialOfferStatusAsync(id);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }
    }
}

