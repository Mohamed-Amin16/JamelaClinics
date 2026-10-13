using Application.DTOs;
using Application.DTOs.Appointment;
using Domain.Common;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IAppointmentService
    {
        Task<ApiResponse<bool>> CreateAppointmentAsync(CreateAppointmentDto model, string currentUserId);
        Task<ApiResponse<PagedResult<AppointmentResponseDto>>> GetAppointmentsReportAsync(AppointmentQueryParameters queryParams);

        Task<ApiResponse<bool>> HardDeleteAppointmentAsync(int appointmentId, string currentUserId);
        Task<byte[]> ExportAppointmentsToExcelAsync(AppointmentQueryParameters queryParams);

        Task<ApiResponse<bool>> CancelAppointmentAsync(int appointmentId, string currentUserId);
        Task<ApiResponse<bool>> MarkAppointmentAsPaidAsync(int appointmentId, PaymentMethod paymentMethod, string currentUserId);
        Task<ApiResponse<bool>> CompleteAppointmentAsync(int appointmentId, string currentUserId);
        Task<ApiResponse<List<AppointmentResponseDto>>> GetAppointmentsByScheduleIdAsync(int scheduleId);
        Task<ApiResponse<bool>> UpdateAppointmentAsync(UpdateAppointmentDto model, string currentUserId);
        Task<ApiResponse<AppointmentStatisticsResponseDto>> GetAppointmentsStatisticsAsync(AppointmentStatisticsQueryParameters queryParams);
        Task<ApiResponse<AppointmentDetailsWithMaterialsDto>> GetAppointmentDetailsWithMaterialsAsync(int appointmentId);

        Task<ApiResponse<List<AppointmentSummaryResponseDto>>> GetMyTodayAppointmentsSummaryAsync(string userId);

        Task<ApiResponse<bool>> UpdateAppointmentMaterialsAsync(UpdateAppointmentMaterialsDto model);
        Task<ApiResponse<bool>> ClearAppointmentMaterialsAsync(int appointmentId);
    }
}
