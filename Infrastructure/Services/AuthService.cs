using Application.DTOs;
using Application.DTOs.Auth;
using Application.DTOs.Auth.Application.DTOs.Auth;
using Application.DTOs.Employees;
using Application.Interface;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        private readonly IConfiguration _configuration;
        public AuthService(UserManager<User> userManager, IConfiguration configuration, RoleManager<IdentityRole> roleManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _configuration = configuration;
        }
        public async Task<ApiResponse<EmployeeResponseDto>> RegisterEmployeeAsync(RegisterEmployeeDto model)
        {
            var existingUser = await _userManager.FindByNameAsync(model.Username);
            if (existingUser != null)
            {
                return new ApiResponse<EmployeeResponseDto>("اسم المستخدم مستخدم بالفعل!", 400, false);
            }

            string targetRole = model.RoleName?.Trim() ?? "Reception";
            if (targetRole != "Reception" && targetRole != "Accountant")
            {
                return new ApiResponse<EmployeeResponseDto>("صلاحية المستخدم غير صالحة. يجب أن تكون Reception أو Accountant", 400, false);
            }

            var generatedEmail = $"emp_{Guid.NewGuid().ToString().Substring(0, 8)}@clinic.local";

            var user = new User
            {
                UserName = model.Username,
                Email = generatedEmail,
                NormalizedEmail = generatedEmail.ToUpper(),
                FullName = model.FullName,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new ApiResponse<EmployeeResponseDto>(errors, 400, false);
            }

            if (!await _roleManager.RoleExistsAsync(targetRole))
            {
                await _roleManager.CreateAsync(new IdentityRole(targetRole));
            }

            await _userManager.AddToRoleAsync(user, targetRole);

            var employee = new Employee
            {
                UserId = user.Id,
                User = user,
                IsActive = true
            };

            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            var responseData = new EmployeeResponseDto
            {
                EmployeeId = user.Id,
                Username = user.UserName!,
                FullName = user.FullName
            };

            return new ApiResponse<EmployeeResponseDto>(responseData, $"تم تسجيل الموظف بصلاحية ({targetRole}) بنجاح!", 200, true);
        }
        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto, string deviceInfo)
        {
            var user = await _userManager.FindByNameAsync(dto.Username);

            if (user == null)
            {
                await LogLoginAttemptAsync(null, dto.Username, deviceInfo, false, "اسم المستخدم غير موجود");
                return new ApiResponse<AuthResponseDto>("اسم المستخدم أو كلمة المرور غير صحيحة", 401, false);
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!isPasswordValid)
            {
                await LogLoginAttemptAsync(user, user.Id, deviceInfo,  false, "كلمة المرور غير صحيحة");
                return new ApiResponse<AuthResponseDto>("اسم المستخدم أو كلمة المرور غير صحيحة", 401, false);
            }

            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == user.Id);
            if (employee != null && !employee.IsActive)
            {
                await LogLoginAttemptAsync(user, user.Id, deviceInfo, false, "حساب الموظف موقوف");
                return new ApiResponse<AuthResponseDto>("هذا الحساب موقوف، يرجى مراجعة الإدارة", 401, false);
            }

            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == user.Id);
            if (doctor != null && !doctor.IsActive)
            {
                await LogLoginAttemptAsync(user, user.Id, deviceInfo, false, "حساب الطبيب موقوف");
                return new ApiResponse<AuthResponseDto>("هذا الحساب موقوف، يرجى مراجعة الإدارة", 401, false);
            }

            await LogLoginAttemptAsync(user, user.Id, deviceInfo,  true, null);

            var token = await GenerateJwtToken(user);

            var authData = new AuthResponseDto
            {
                Token = token,
                Username = user.UserName!,
                FullName = user.FullName
            };

            return new ApiResponse<AuthResponseDto>(authData, "تم تسجيل الدخول بنجاح", 200, true);
        }

        public async Task<ApiResponse<CurrentUserDto>> GetCurrentUserAsync(ClaimsPrincipal userClaims)
        {
            var userId = userClaims.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? userClaims.FindFirst(JwtRegisteredClaimNames.NameId)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return new ApiResponse<CurrentUserDto>(null, "Unauthorized access.", 401, false);
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return new ApiResponse<CurrentUserDto>(null, "User not found.", 404, false);
            }


            var result = new CurrentUserDto
            {
                UserId=user.Id,
                UserName= user.UserName!,
                FullName = user.FullName
            };

            return new ApiResponse<CurrentUserDto>(result, "Token and Profile ID refreshed successfully.", 200);
        }

        public async Task<AuthResponseChangePasswordDto> ChangePasswordAsync(ClaimsPrincipal userClaims, ChangePasswordDto dto)
        {
            var userId = userClaims.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? userClaims.FindFirst(JwtRegisteredClaimNames.NameId)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return new AuthResponseChangePasswordDto
                {
                    IsSuccess = false,
                    StatusCode = 401,
                    Message = "Unauthorized access."
                };
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return new AuthResponseChangePasswordDto
                {
                    IsSuccess = false,
                    StatusCode = 404,
                    Message = "User not found."
                };
            }

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
                return new AuthResponseChangePasswordDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = errors
                };
            }

            return new AuthResponseChangePasswordDto
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = "Password changed successfully."
            };
        }


        public async Task<ApiResponse<bool>> AdminChangePasswordAsync(AdminChangePasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.TargetUserId);
            if (user == null)
            {
                return new ApiResponse<bool>("المستخدم غير موجود", 404, false);
            }

            var removePasswordResult = await _userManager.RemovePasswordAsync(user);
            if (!removePasswordResult.Succeeded)
            {
                var errors = string.Join(", ", removePasswordResult.Errors.Select(e => e.Description));
                return new ApiResponse<bool>($"فشل في تحديث كلمة المرور: {errors}", 400, false);
            }

            var addPasswordResult = await _userManager.AddPasswordAsync(user, dto.NewPassword);
            if (!addPasswordResult.Succeeded)
            {
                var errors = string.Join(", ", addPasswordResult.Errors.Select(e => e.Description));
                return new ApiResponse<bool>($"فشل في تعيين كلمة المرور الجديدة: {errors}", 400, false);
            }

            return new ApiResponse<bool>(true, "تم تغيير كلمة المرور بنجاح بواسطة الأدمن", 200, true);
        }

        public async Task<ApiResponse<DoctorRegisterResponseDto>> RegisterDoctorAsync(RegisterDoctorDto model)
        {
            var existingUser = await _userManager.FindByNameAsync(model.Username);
            if (existingUser != null)
            {
                return new ApiResponse<DoctorRegisterResponseDto>("اسم المستخدم مستخدم بالفعل!", 400, false);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var generatedEmail = $"doc_{Guid.NewGuid().ToString().Substring(0, 8)}@clinic.local";

                var user = new User
                {
                    UserName = model.Username,
                    Email = generatedEmail,
                    NormalizedEmail = generatedEmail.ToUpper(),
                    FullName = model.FullName,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return new ApiResponse<DoctorRegisterResponseDto>(errors, 400, false);
                }

                string roleName = "Doctor";
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    await _roleManager.CreateAsync(new IdentityRole(roleName));
                }

                await _userManager.AddToRoleAsync(user, roleName);

                var doctor = new Doctor
                {
                    UserId = user.Id,
                    User = user,
                    IsActive = true
                };

                await _context.Doctors.AddAsync(doctor);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var responseData = new DoctorRegisterResponseDto
                {
                    DoctorId=user.Id,
                    Username = user.UserName!,
                    FullName = user.FullName
                };

                return new ApiResponse<DoctorRegisterResponseDto>(responseData, "تم تسجيل الطبيب بنجاح!", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return new ApiResponse<DoctorRegisterResponseDto>($"حدث خطأ غير متوقع أثناء تسجيل الطبيب: {errorMessage}", 500, false);
            }
        }
      
        
        
        
        
        private async Task LogLoginAttemptAsync(User? user, string usernameInput, string deviceInfo,  bool isSuccessful, string? failureReason)
        {
            string username = user?.UserName ?? usernameInput; 
            string rolesString = string.Empty;

            if (user != null)
            {
                var roles = await _userManager.GetRolesAsync(user);
                rolesString = string.Join(", ", roles);
            }

            var egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            var egyptNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);

            var loginLog = new UserLoginLog
            {
                UserId = user?.Id,
                Username = username,
                Roles = rolesString,
                LoginTime = egyptNow,
                DeviceInfo = deviceInfo,
                IsSuccessful = isSuccessful,
                FailureReason = failureReason
            };

            await _context.UserLoginLogs.AddAsync(loginLog);
            await _context.SaveChangesAsync();
        }

        public async Task<ApiResponse<PagedResult<UserLoginLogResponseDto>>> GetAllLoginLogsAsync(PaginationParams paginationParams)
        {
            var query = _context.Set<UserLoginLog>()
                .Include(l => l.User)
                .OrderByDescending(l => l.LoginTime)
                .AsQueryable();

            var totalCount = await query.CountAsync();

            var logs = await query
                .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                .Take(paginationParams.PageSize)
                .ToListAsync();

            var items = logs.Select(l => new UserLoginLogResponseDto
            {
                Id = l.Id,
                UserId = l.UserId,
                FullName = l.User?.FullName ?? "غير معروف",
                Username = l.Username,
                Roles = l.Roles,
                LoginTime = l.LoginTime,
                DeviceInfo = l.DeviceInfo,
                IsSuccessful = l.IsSuccessful,
                FailureReason = l.FailureReason
            });

            var pagedResult = new PagedResult<UserLoginLogResponseDto>
            {
                Items = items,
                PageNumber = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize,
                TotalCount = totalCount
            };

            return new ApiResponse<PagedResult<UserLoginLogResponseDto>>(pagedResult, "تم جلب سجلات تسجيل الدخول بنجاح", 200, true);
        }
        private async Task<string> GenerateJwtToken(User user)
        {
            var userRoles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.NameId, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Name, user.FullName ?? string.Empty),
            };
            foreach (var role in userRoles)
            {
                claims.Add(new Claim("role", role));
            }

            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiresOn = DateTime.UtcNow.AddDays(double.Parse(jwtSettings["DurationInDays"] ?? "7"));

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expiresOn,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}