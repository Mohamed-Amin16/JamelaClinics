using Application.DTOs.OfferOrder;
using Application.Interface;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class OfferOrderService : IOfferOrderService
    {
        private readonly ApplicationDbContext _context;

        public OfferOrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<IEnumerable<OfferOrderResponseDto>>> GetAllOfferOrdersAsync(int? companyId = null)
        {
            var query = _context.OfferOrders
                .Include(o => o.Company)
                .Include(o => o.Employee)
                    .ThenInclude(e => e.User)
                .Include(o => o.TreasuryTransactions)
                .AsQueryable();

            if (companyId.HasValue)
            {
                query = query.Where(o => o.CompanyId == companyId.Value);
            }

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var result = orders.Select(o => new OfferOrderResponseDto
            {
                Id = o.Id,
                Title = o.Title,
                CompanyId = o.CompanyId,
                CompanyName = o.Company.Name,
                TotalAmount = o.TotalAmount,
                PaidAmount = o.PaidAmount,
                RemainingAmount = o.RemainingAmount,
                EmployeeId = o.EmployeeId,
                EmployeeName = o.Employee.User.FullName,
                CreatedAt = o.CreatedAt,
                TreasuryTransactionId = o.TreasuryTransactions.OrderByDescending(t => t.Id).FirstOrDefault()?.Id
            });

            return new ApiResponse<IEnumerable<OfferOrderResponseDto>>(result, "تم جلب أوردرات التعاقد بنجاح", 200, true);
        }

        public async Task<ApiResponse<OfferOrderResponseDto>> GetOfferOrderIdAsync(int id)
        {
            var order = await _context.OfferOrders
                .Include(o => o.Company)
                .Include(o => o.Employee)
                .ThenInclude(e => e.User)
                .Include(o => o.TreasuryTransactions)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return new ApiResponse<OfferOrderResponseDto>(null!, "الأوردر غير موجود", 404, false);
            }

            var result = new OfferOrderResponseDto
            {
                Id = order.Id,
                Title = order.Title,
                CompanyId = order.CompanyId,
                CompanyName = order.Company.Name,
                TotalAmount = order.TotalAmount,
                PaidAmount = order.PaidAmount,
                RemainingAmount = order.RemainingAmount,
                EmployeeId = order.EmployeeId,
                EmployeeName = order.Employee.User.FullName,
                CreatedAt = order.CreatedAt,
                TreasuryTransactionId = order.TreasuryTransactions.OrderByDescending(t => t.Id).FirstOrDefault()?.Id
            };

            return new ApiResponse<OfferOrderResponseDto>(result, "تم جلب تفاصيل الأوردر بنجاح", 200, true);
        }

        public async Task<ApiResponse<OfferOrderResponseDto>> CreateOfferOrderAsync(CreateOfferOrderDto dto, string employeeId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var company = await _context.Companies
                    .Where(c => c.Id == dto.CompanyId)
                    .FirstOrDefaultAsync();

                if (company == null)
                {
                    return new ApiResponse<OfferOrderResponseDto>(null!, "الشركة المحددة غير موجودة", 400, false);
                }

                if (dto.PaidAmount > dto.TotalAmount)
                {
                    return new ApiResponse<OfferOrderResponseDto>(null!, "المبلغ المدفوع لا يمكن أن يكون أكبر من إجمالي المبلغ المتفق عليه", 400, false);
                }

                var cairoTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
                var cairoTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, cairoTimeZone);

                var offerOrder = new OfferOrder
                {
                    Title = dto.Title,
                    CompanyId = dto.CompanyId,
                    TotalAmount = dto.TotalAmount,
                    PaidAmount = dto.PaidAmount,
                    RemainingAmount = dto.TotalAmount - dto.PaidAmount,
                    EmployeeId = employeeId,
                    CreatedAt = cairoTime
                };

                _context.OfferOrders.Add(offerOrder);
                await _context.SaveChangesAsync();

                if (dto.PaidAmount > 0)
                {
                    var remainingAmount = dto.TotalAmount - dto.PaidAmount;

                    var treasuryTransaction = new TreasuryTransaction
                    {
                        Type = TransactionType.Expense,
                        Amount = dto.PaidAmount,
                        Description =$"دفعة أولى لأوردر تعاقد ({dto.Title}) لشركة: {company.Name} - المدفوع: {dto.PaidAmount} - والمتبقي: {remainingAmount}",
                        OfferOrderId = offerOrder.Id,
                        UserId = employeeId,
                        CreatedAt = cairoTime
                    };

                    _context.TreasuryTransactions.Add(treasuryTransaction);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                return await GetOfferOrderIdAsync(offerOrder.Id);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return new ApiResponse<OfferOrderResponseDto>(null!, $"حدث خطأ أثناء حفظ الأوردر: {ex.Message}", 500, false);
            }
        }

        public async Task<ApiResponse<OfferOrderResponseDto>> PayRemainingAmountAsync(int orderId, PayRemainingOfferOrderDto dto, string employeeId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.OfferOrders
                    .Include(o => o.Company)
                    .FirstOrDefaultAsync(o => o.Id == orderId);

                if (order == null)
                {
                    return new ApiResponse<OfferOrderResponseDto>(null!, "الأوردر غير موجود", 404, false);
                }

                if (order.RemainingAmount <= 0)
                {
                    return new ApiResponse<OfferOrderResponseDto>(null!, "هذا الأوردر مسدد بالكامل ولا يوجد مبلغ متبقي", 400, false);
                }

                if (dto.AmountToPay <= 0)
                {
                    return new ApiResponse<OfferOrderResponseDto>(null!, "يجب أن يكون المبلغ المدفوع أكبر من الصفر", 400, false);
                }

                if (dto.AmountToPay > order.RemainingAmount)
                {
                    return new ApiResponse<OfferOrderResponseDto>(null!, $"المبلغ المراد سداده ({dto.AmountToPay}) أكبر من المبلغ المتبقي على الأوردر ({order.RemainingAmount})", 400, false);
                }

                var cairoTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
                var cairoTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, cairoTimeZone);

                var newRemaining = order.RemainingAmount - dto.AmountToPay;

                order.PaidAmount += dto.AmountToPay;
                order.RemainingAmount = newRemaining;

                _context.OfferOrders.Update(order);

                string autoDescription = $"تم سداد مبلغ {dto.AmountToPay} من أوردر ({order.Title}) لشركة ({order.Company.Name}) والمتبقي بعد السداد: {newRemaining}";

                var treasuryTransaction = new TreasuryTransaction
                {
                    Type = TransactionType.Expense,
                    Amount = dto.AmountToPay,
                    Description = autoDescription, 
                    OfferOrderId = order.Id,
                    UserId = employeeId,
                    CreatedAt = cairoTime
                };

                _context.TreasuryTransactions.Add(treasuryTransaction);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetOfferOrderIdAsync(order.Id);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<OfferOrderResponseDto>(null!, $"حدث خطأ أثناء عملية السداد: {ex.Message}", 500, false);
            }
        }

        public async Task<ApiResponse<bool>> DeleteOfferOrderAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.OfferOrders
                    .Include(o => o.TreasuryTransactions)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                {
                    return new ApiResponse<bool>(false, "الأوردر غير موجود", 404, false);
                }

                if (order.TreasuryTransactions != null && order.TreasuryTransactions.Any())
                {
                    _context.TreasuryTransactions.RemoveRange(order.TreasuryTransactions);
                }

                _context.OfferOrders.Remove(order);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تم حذف الأوردر وكل حركات الخزينة المرتبطة به بنجاح", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>(false, $"حدث خطأ أثناء حذف الأوردر: {ex.Message}", 500, false);
            }
        }
        public async Task<ApiResponse<CompanyFinancialSummaryDto>> GetCompanyFinancialSummaryAsync(int companyId)
        {
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == companyId);
            if (company == null)
            {
                return new ApiResponse<CompanyFinancialSummaryDto>("الشركة غير موجودة في النظام", 404, false);
            }

            var orders = await _context.OfferOrders
                .Where(o => o.CompanyId == companyId)
                .ToListAsync();

            var summary = new CompanyFinancialSummaryDto
            {
                CompanyId = company.Id,
                CompanyName = company.Name,
                TotalOrdersCount = orders.Count,
                TotalOrdersAmount = orders.Sum(o => o.TotalAmount),
                TotalPaidAmount = orders.Sum(o => o.PaidAmount),
                TotalRemainingAmount = orders.Sum(o => o.RemainingAmount)
            };

            return new ApiResponse<CompanyFinancialSummaryDto>(summary, "تم جلب الملخص المالي للشركة بنجاح", 200, true);
        }
    }
}