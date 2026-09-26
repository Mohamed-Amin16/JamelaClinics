using Application.DTOs.Clinics;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IClinicServices
    {
        Task<ApiResponse<ClinicResponseDto>> CreateClinicAsync(CreateClinicDto dto);

        Task<ApiResponse<IEnumerable<ClinicResponseDto>>> GetAllClinicsAsync();
        Task<ApiResponse<ClinicResponseDto>> GetClinicByIdAsync(int id);
        Task<ApiResponse<ClinicResponseDto>> UpdateClinicAsync(int id, UpdateClinicDto dto); 
        Task<ApiResponse<bool>> DeleteClinicAsync(int id);
    }
}
