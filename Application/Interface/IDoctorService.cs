using Application.DTOs.Doctors;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IDoctorService
    {
        Task<ApiResponse<IEnumerable<DoctorResponseDto>>> GetAllDoctorsAsync(bool? isActive = null, int? clinicId = null);
        Task<ApiResponse<DoctorResponseDto>> GetDoctorByIdAsync(string id);
        Task<ApiResponse<bool>> UpdateDoctorAsync(UpdateDoctorDto model);
        Task<ApiResponse<bool>> DeleteOrDeactivateDoctorByUserIdAsync(string userId);
        Task<ApiResponse<bool>> ToggleUserStatusAsync(string userId);



    }
}
