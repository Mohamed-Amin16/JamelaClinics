using Application.DTOs;
using Application.DTOs.Auth;
using Application.DTOs.Auth.Application.DTOs.Auth;
using Application.DTOs.Employees;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IAuthService
    {
        Task<ApiResponse<EmployeeResponseDto>> RegisterEmployeeAsync(RegisterEmployeeDto model);
        Task<ApiResponse<DoctorRegisterResponseDto>> RegisterDoctorAsync(RegisterDoctorDto model);

        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto, string deviceInfo);
        Task<ApiResponse<CurrentUserDto>> GetCurrentUserAsync(ClaimsPrincipal userClaims);

        Task<AuthResponseChangePasswordDto> ChangePasswordAsync(ClaimsPrincipal userClaims, ChangePasswordDto dto);

        Task<ApiResponse<bool>> AdminChangePasswordAsync(AdminChangePasswordDto dto);

        Task<ApiResponse<PagedResult<UserLoginLogResponseDto>>> GetAllLoginLogsAsync(PaginationParams paginationParams);



    }
}
