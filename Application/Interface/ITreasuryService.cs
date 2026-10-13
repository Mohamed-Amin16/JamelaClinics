using Application.DTOs;
using Application.DTOs.TreasuryTransaction;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface ITreasuryService
    {
        Task<ApiResponse<bool>> AddExpenseAsync(CreateExpenseDto dto, string currentUserId);
        Task<ApiResponse<bool>> AddTreasuryDepositAsync(AddTreasuryDepositDto dto, string currentUserId);
        Task<ApiResponse<PagedResult<TreasuryTransactionResponseDto>>> GetTreasuryTransactionsReportAsync(TreasuryQueryParameters queryParams);
        Task<ApiResponse<TreasuryReportResponseDto>> GetTreasurySummaryAsync(TreasuryQueryParameters queryParams);

        Task<ApiResponse<bool>> DeleteExpenseAsync(int id);
        Task<byte[]> ExportTreasuryTransactionsToExcelAsync(TreasuryQueryParameters queryParams);


        Task<ApiResponse<bool>> UpdateExpenseAsync(int id, CreateExpenseDto dto, string currentUserId);
    }
}
