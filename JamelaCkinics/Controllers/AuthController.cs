using Application.DTOs;
using Application.DTOs.Auth;
using Application.DTOs.Auth.Application.DTOs.Auth;
using Application.DTOs.Employees;
using Application.Interface;
using Domain.Common;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register-employee")]
        [ProducesResponseType(typeof(ApiResponse<EmployeeResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegisterEmployee([FromBody] RegisterEmployeeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterEmployeeAsync(dto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpPost("register-doctor")]
        [ProducesResponseType(typeof(ApiResponse<DoctorRegisterResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RegisterDoctor([FromBody] RegisterDoctorDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterDoctorAsync(dto);

            if (!result.IsSuccess)
            {
                if (result.StatusCode == 404)
                    return NotFound(result);

                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            string rawUserAgent = Request.Headers["User-Agent"].ToString();
            string deviceInfo = GetSimplifiedDevice(rawUserAgent);
            var result = await _authService.LoginAsync(dto, deviceInfo);

            if (!result.IsSuccess)
                return Unauthorized(result);

            return Ok(result);
        }


        [Authorize]
        [HttpGet("GetCurrentUser")]
        [ProducesResponseType(typeof(ApiResponse<CurrentUserDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCurrentUser()
        {
            var result = await _authService.GetCurrentUserAsync(User);

            if (!result.IsSuccess)
            {
                if (result.StatusCode == 401) return Unauthorized(result);
                return BadRequest(result);
            }

            return Ok(result);
        }


        [Authorize]
        [HttpPost("change-password")]
        [ProducesResponseType(typeof(AuthResponseChangePasswordDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AuthResponseChangePasswordDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(AuthResponseChangePasswordDto), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var response = await _authService.ChangePasswordAsync(User, dto);

            if (!response.IsSuccess)
            {
                return StatusCode(response.StatusCode, response);
            }

            return Ok(response);
        }


        [HttpPost("admin-change-password")]
        //[Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AdminChangePassword([FromBody] AdminChangePasswordDto dto)
        {
            var result = await _authService.AdminChangePasswordAsync(dto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpGet("UserLoginLog")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<UserLoginLogResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllLoginLogs([FromQuery] PaginationParams paginationParams)
        {
            var result = await _authService.GetAllLoginLogsAsync(paginationParams);
            return Ok(result);
        }


        private string GetSimplifiedDevice(string userAgent)
        {
            if (string.IsNullOrEmpty(userAgent))
                return "جهاز غير معروف";

            string os = "نظام غير معروف";
            string browser = "متصفح غير معروف";

            if (userAgent.Contains("Windows NT 10.0") || userAgent.Contains("Windows NT 11.0"))
                os = "Windows 10/11";
            else if (userAgent.Contains("Windows"))
                os = "Windows";
            else if (userAgent.Contains("Android"))
                os = "Android";
            else if (userAgent.Contains("iPhone") || userAgent.Contains("iPad"))
                os = "iOS";
            else if (userAgent.Contains("Macintosh") || userAgent.Contains("Mac OS"))
                os = "Mac OS";
            else if (userAgent.Contains("Linux"))
                os = "Linux";

            if (userAgent.Contains("Edg/"))
                browser = "Edge";
            else if (userAgent.Contains("Chrome/") && !userAgent.Contains("Edg/"))
                browser = "Chrome";
            else if (userAgent.Contains("Firefox/"))
                browser = "Firefox";
            else if (userAgent.Contains("Safari/") && !userAgent.Contains("Chrome/"))
                browser = "Safari";

            return $"{os} - {browser}";
        }
    }






}
