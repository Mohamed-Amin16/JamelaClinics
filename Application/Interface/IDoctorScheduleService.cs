using Application.DTOs.DoctorSchedules;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IDoctorScheduleService
    {
        Task<ApiResponse<IEnumerable<DoctorScheduleResponseDto>>> GetDoctorSchedulesAsync(string doctorId, bool? isActive = null, bool onlyFuture = true);
        Task<ApiResponse<DoctorScheduleResponseDto>> GetScheduleByIdAsync(int scheduleId);
        Task<ApiResponse<IEnumerable<DoctorScheduleResponseDto>>> GetDoctorSchedulesByMonthAsync(string doctorId, int month);
        Task<ApiResponse<bool>> CreateScheduleAsync(CreateDoctorScheduleDto model);
        Task<ApiResponse<bool>> ToggleScheduleStatusAsync(int scheduleId);
        Task<ApiResponse<bool>> UpdateScheduleAsync(UpdateDoctorScheduleDto model);
        Task<ApiResponse<bool>> DeleteScheduleAsync(int scheduleId);


        Task<ApiResponse<List<DoctorScheduleDayResponseDto>>> GetTodayDoctorSchedulesAsync();

    }
}
