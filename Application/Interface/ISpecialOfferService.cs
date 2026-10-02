using Application.DTOs.SpecialOffer;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface ISpecialOfferService
    {
        Task<ApiResponse<SpecialOfferResponseDto>> CreateSpecialOfferAsync(CreateSpecialOfferDto dto);
        Task<ApiResponse<SpecialOfferResponseDto>> GetSpecialOfferByIdAsync(int id);
        Task<ApiResponse<IEnumerable<SpecialOfferResponseDto>>> GetAllSpecialOffersAsync(bool? onlyActive = null);
        Task<ApiResponse<SpecialOfferReportDto>> GetSpecialOfferReportByIdAsync(int offerId);
        Task<ApiResponse<SpecialOfferResponseDto>> UpdateSpecialOfferAsync(UpdateSpecialOfferDto dto);
        Task<ApiResponse<bool>> DeleteSpecialOfferAsync(int id);
        Task<ApiResponse<bool>> ToggleSpecialOfferStatusAsync(int id);
    }
}
