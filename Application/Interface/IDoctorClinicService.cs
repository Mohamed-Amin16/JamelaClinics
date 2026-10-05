using Application.DTOs.DoctorClinic;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IDoctorClinicService
    {
        Task<ApiResponse<DoctorClinicResponseDto>> AssignDoctorToClinicAsync(AssignDoctorToClinicDto dto);
        Task<ApiResponse<DoctorClinicResponseDto>> UpdateDoctorClinicAsync(int id, UpdateDoctorClinicDto dto);
        Task<ApiResponse<IEnumerable<DoctorClinicResponseDto>>> GetClinicsByDoctorIdAsync(string doctorId);
        Task<ApiResponse<IEnumerable<DoctorClinicResponseDto>>> GetDoctorsByClinicIdAsync(int clinicId);
        Task<ApiResponse<bool>> RemoveDoctorFromClinicAsync(string doctorId, int clinicId);
    }
}
