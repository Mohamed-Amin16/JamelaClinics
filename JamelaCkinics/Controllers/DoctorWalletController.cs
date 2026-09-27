using Application.DTOs;
using Application.DTOs.DoctorWalletTransaction;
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
    public class DoctorWalletController : ControllerBase
    {
        private readonly IDoctorWalletService _walletService;

        public DoctorWalletController(IDoctorWalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpGet("transactions-report")]
        //[Authorize(Roles = "Admin,Reception,Doctor")] 
        [ProducesResponseType(typeof(ApiResponse<PagedResult<DoctorWalletTransactionDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetDoctorWalletTransactionsPaged([FromQuery] DoctorWalletFilterDto filter)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _walletService.GetDoctorWalletTransactionsPagedAsync(filter);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpGet("summary-report")]
        //[Authorize(Roles = "Admin,Reception,Doctor")]
        [ProducesResponseType(typeof(ApiResponse<DoctorWalletSummaryResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetDoctorWalletSummary([FromQuery] DoctorWalletFilterDto filter)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _walletService.GetDoctorWalletSummaryAsync(filter);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpPost("deposit")]
        [Authorize(Roles = "Admin,Reception")] 
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DepositToWallet([FromBody] DoctorDepositDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(new ApiResponse<bool>(false, "غير مسموح، يرجى تسجيل الدخول", 401, false));

            var result = await _walletService.DepositToWalletAsync(dto, currentUserId);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("withdraw")]
        [Authorize(Roles = "Admin,Reception")] 
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> WithdrawFromWallet([FromBody] DoctorWithdrawDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // استخراج الـ UserId الخاص بالموظف الحالي من الـ Claims
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(new ApiResponse<bool>(false, "غير مسموح، يرجى تسجيل الدخول", 401, false));

            var result = await _walletService.WithdrawFromWalletAsync(dto, currentUserId);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
