using Application.DTOs.OfferOrder;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IOfferOrderService
    {
        Task<ApiResponse<IEnumerable<OfferOrderResponseDto>>> GetAllOfferOrdersAsync(int? companyId = null);
        Task<ApiResponse<OfferOrderResponseDto>> GetOfferOrderIdAsync(int id);
        Task<ApiResponse<OfferOrderResponseDto>> CreateOfferOrderAsync(CreateOfferOrderDto dto, string employeeId);
        Task<ApiResponse<bool>> DeleteOfferOrderAsync(int id);
        Task<ApiResponse<CompanyFinancialSummaryDto>> GetCompanyFinancialSummaryAsync(int companyId);

        Task<ApiResponse<OfferOrderResponseDto>> PayRemainingAmountAsync(int orderId, PayRemainingOfferOrderDto dto, string employeeId);
    }
}
