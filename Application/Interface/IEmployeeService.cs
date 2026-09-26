using Application.DTOs.Employees;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IEmployeeService
    {
        Task<ApiResponse<IEnumerable<EmployeesResponseDto>>> GetAllEmployeesAsync(bool? isActive = null);
        Task<ApiResponse<EmployeesResponseDto>> GetEmployeeByUserIdAsync(string userId);
        Task<ApiResponse<bool>> UpdateEmployeeAsync(UpdateEmployeeDto model);
        Task<ApiResponse<bool>> DeleteOrDeactivateEmployeeByUserIdAsync(string userId);
    }
}
