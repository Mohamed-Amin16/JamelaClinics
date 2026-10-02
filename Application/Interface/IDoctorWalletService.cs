using Application.DTOs;
using Application.DTOs.DoctorWalletTransaction;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IDoctorWalletService
    {
        Task<ApiResponse<DoctorWalletSummaryResultDto>> GetDoctorWalletSummaryAsync(DoctorWalletFilterDto filter);
        Task<ApiResponse<PagedResult<DoctorWalletTransactionDto>>> GetDoctorWalletTransactionsPagedAsync(DoctorWalletFilterDto filter);
        Task<ApiResponse<bool>> DepositToWalletAsync(DoctorDepositDto dto, string employeeUserId);
        Task<ApiResponse<bool>> WithdrawFromWalletAsync(DoctorWithdrawDto dto, string employeeUserId);
        Task<ApiResponse<DoctorWalletTransactionDto>> GetWalletTransactionByIdAsync(int id);
        Task<ApiResponse<bool>> DeleteWalletTransactionAsync(int transactionId);
    }
}
