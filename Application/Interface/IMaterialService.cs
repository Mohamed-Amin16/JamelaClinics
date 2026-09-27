using Application.DTOs;
using Application.DTOs.Material;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IMaterialService
    {
        Task<ApiResponse<PagedResult<MaterialResponseDto>>> GetAllMaterialsAsync(PaginationParams queryParams, bool? isActive = null)
        ;
        Task<ApiResponse<MaterialResponseDto>> GetMaterialByIdAsync(int id);
        Task<ApiResponse<MaterialResponseDto>> CreateMaterialAsync(CreateMaterialDto dto);
        Task<ApiResponse<bool>> UpdateMaterialAsync(UpdateMaterialDto dto);
        Task<ApiResponse<bool>> DeleteMaterialAsync(int id);
        Task<ApiResponse<bool>> ToggleStatusAsync(int id);

    }
}
