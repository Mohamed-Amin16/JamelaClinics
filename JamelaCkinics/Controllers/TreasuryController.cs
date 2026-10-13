using Application.DTOs;
using Application.DTOs.TreasuryTransaction;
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
    public class TreasuryController : ControllerBase
    {
        private readonly ITreasuryService _treasuryService;

        public TreasuryController(ITreasuryService treasuryService)
        {
            _treasuryService = treasuryService;
        }

        [HttpPost("expense")]
        [Authorize(Roles = "Reception,Admin,Accountant")] 
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AddExpense([FromBody] CreateExpenseDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(new ApiResponse<bool>("غير مسموح، يرجى تسجيل الدخول", 401, false));

            var result = await _treasuryService.AddExpenseAsync(dto, currentUserId);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("deposit")]
        [Authorize(Roles = "Admin,Accountant")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AddDeposit([FromBody] AddTreasuryDepositDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(new ApiResponse<bool>("غير مسموح، يرجى تسجيل الدخول", 401, false));

            var result = await _treasuryService.AddTreasuryDepositAsync(dto, currentUserId);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("report")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<TreasuryTransactionResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTreasuryReport([FromQuery] TreasuryQueryParameters queryParams)
        {
            var result = await _treasuryService.GetTreasuryTransactionsReportAsync(queryParams);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("summary")]
        //[Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(typeof(ApiResponse<TreasuryReportResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTreasurySummary([FromQuery] TreasuryQueryParameters queryParams)
        {
            var result = await _treasuryService.GetTreasurySummaryAsync(queryParams);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("export-excel")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ExportTreasuryToExcel([FromQuery] TreasuryQueryParameters queryParams)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var excelBytes = await _treasuryService.ExportTreasuryTransactionsToExcelAsync(queryParams);

            string fileName = $"Treasury_Transactions_Report_{System.DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPut("expense/{id}")]
        [Authorize(Roles = "Admin,Accountant,Reception")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateExpense(int id, [FromBody] CreateExpenseDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(new ApiResponse<bool>("غير مسموح، يرجى تسجيل الدخول", 401, false));

            var result = await _treasuryService.UpdateExpenseAsync(id, dto, currentUserId);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("expense/{id}")]
        //[Authorize(Roles = "Admin,Manager")] 
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            var result = await _treasuryService.DeleteExpenseAsync(id);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
