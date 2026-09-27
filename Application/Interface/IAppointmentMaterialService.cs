using Application.DTOs.AppointmentMaterial;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IAppointmentMaterialService
    {
        Task<ApiResponse<bool>> AddMaterialToAppointmentAsync(AddMaterialToAppointmentDto dto);
        Task<ApiResponse<bool>> RemoveMaterialFromAppointmentAsync(int appointmentMaterialId);
        Task<ApiResponse<IEnumerable<AppointmentMaterialDetailsDto>>> GetAppointmentMaterialsAsync(int appointmentId);

    }
}
