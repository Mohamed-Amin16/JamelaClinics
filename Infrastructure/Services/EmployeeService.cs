using Application.DTOs.Employees;
using Application.Interface;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public EmployeeService(UserManager<User> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<ApiResponse<IEnumerable<EmployeesResponseDto>>> GetAllEmployeesAsync(bool? isActive = null)
        {
            var query = _context.Employees
                .Include(e => e.User)
                .AsQueryable();

            if (isActive.HasValue)
            {
                query = query.Where(e => e.IsActive == isActive.Value);
            }

            query = query.Where(e => !_context.UserRoles
        .Any(ur => ur.UserId == e.UserId &&
                   _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "Admin")));

            var employees = await query.ToListAsync();
            var result = employees.Select(e => new EmployeesResponseDto
            {
                UserId = e.UserId,
                Username = e.User.UserName ?? string.Empty,
                FullName = e.User.FullName,
                IsActive = e.IsActive
            });

            return new ApiResponse<IEnumerable<EmployeesResponseDto>>(result, "تم جلب الموظفين بنجاح", 200, true);
        }

        public async Task<ApiResponse<EmployeesResponseDto>> GetEmployeeByUserIdAsync(string userId)
        {
            var employee = await _context.Employees
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (employee == null)
                return new ApiResponse<EmployeesResponseDto>("الموظف غير موجود", 404, false);

            var response = new EmployeesResponseDto
            {
                UserId = employee.UserId,
                Username = employee.User.UserName ?? string.Empty,
                FullName = employee.User.FullName,
                IsActive = employee.IsActive
            };

            return new ApiResponse<EmployeesResponseDto>(response, "تم جلب بيانات الموظف بنجاح", 200, true);
        }

        public async Task<ApiResponse<bool>> UpdateEmployeeAsync(UpdateEmployeeDto model)
        {
            var employee = await _context.Employees
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.UserId == model.UserId);

            if (employee == null)
                return new ApiResponse<bool>("الموظف غير موجود", 404, false);

            employee.User.FullName = model.FullName;
            employee.IsActive = model.IsActive;

            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم تحديث بيانات الموظف بنجاح", 200, true);
        }

        public async Task<ApiResponse<bool>> DeleteOrDeactivateEmployeeByUserIdAsync(string userId)
        {
            var employee = await _context.Employees
                .Include(e => e.User)
                .Include(e => e.CreatedAppointments)
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (employee == null)
                return new ApiResponse<bool>("هذا المستخدم ليس موظفاً أو غير موجود", 404, false);

            bool hasCreatedAppointments = employee.CreatedAppointments != null && employee.CreatedAppointments.Any();

            if (hasCreatedAppointments)
            {
                if (!employee.IsActive)
                {
                    return new ApiResponse<bool>(false, "الموظف مرتبط بمواعيد سابقة أنشأها وهو معطل بالفعل.", 400, false);
                }

                employee.IsActive = false;
                _context.Employees.Update(employee);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "الموظف مرتبط بمواعيد سابقة، لذلك تم تعطيله (Deactivated) بدلاً من حذفه.", 200, true);
            }
            else
            {
                var loginLogs = await _context.Set<UserLoginLog>().Where(l => l.UserId == userId).ToListAsync();
                if (loginLogs.Any())
                {
                    _context.Set<UserLoginLog>().RemoveRange(loginLogs);
                    await _context.SaveChangesAsync();
                }

                var result = await _userManager.DeleteAsync(employee.User);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return new ApiResponse<bool>(errors, 400, false);
                }

                return new ApiResponse<bool>(true, "لم يكن الموظف مرتبطاً بأي مواعيد، وتم حذفه وسجلاته بنجاح.", 200, true);
            }
        }
    }
}
