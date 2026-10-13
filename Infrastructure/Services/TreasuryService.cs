using Application.DTOs;
using Application.DTOs.TreasuryTransaction;
using Application.Interface;
using ClosedXML.Excel;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class TreasuryService : ITreasuryService
    {
        private readonly ApplicationDbContext _context;

        public TreasuryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<bool>> AddExpenseAsync(CreateExpenseDto dto, string currentUserId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);
            if (user == null)
                return new ApiResponse<bool>("المستخدم الحالي غير موجود في النظام", 404, false);

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);

            var transaction = new TreasuryTransaction
            {
                Type = TransactionType.Expense,
                Amount = dto.Amount,
                Description = dto.Description,
                UserId = currentUserId,
                AppointmentId = null,
                CreatedAt = egyptNow
            };

            _context.TreasuryTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم خصم المصروف وتسجيل الحركة في الخزينة بنجاح", 200, true);
        }

        public async Task<ApiResponse<bool>> AddTreasuryDepositAsync(AddTreasuryDepositDto dto, string currentUserId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);
            if (user == null)
                return new ApiResponse<bool>("المستخدم الحالي غير موجود في النظام", 404, false);

            if (dto.Amount <= 0)
                return new ApiResponse<bool>("يجب أن يكون المبلغ المراد إضافته أكبر من الصفر", 400, false);

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);

            var transaction = new TreasuryTransaction
            {
                Type = TransactionType.Income,
                Amount = dto.Amount,
                Description = dto.Description,
                UserId = currentUserId,
                AppointmentId = null,
                OfferOrderId = null,
                CreatedAt = egyptNow
            };

            _context.TreasuryTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم إضافة الرصيد وتجيل الحركة في الخزينة بنجاح", 200, true);
        }
        public async Task<ApiResponse<PagedResult<TreasuryTransactionResponseDto>>> GetTreasuryTransactionsReportAsync(TreasuryQueryParameters queryParams)
        {
            var query = _context.TreasuryTransactions
                .Include(t => t.User)
                .Include(t => t.Appointment)
                .Include(t => t.DoctorWalletTransaction)
                .Include(t => t.OfferOrder) 
                .AsQueryable();

            if (queryParams.Type.HasValue)
            {
                query = query.Where(t => t.Type == queryParams.Type.Value);
            }

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            DateOnly egyptToday = DateOnly.FromDateTime(egyptNowTime);

            DateOnly? filterFrom = queryParams.FromDate;
            DateOnly? filterTo = queryParams.DateTo;

            if (queryParams.Period.HasValue)
            {
                switch (queryParams.Period.Value)
                {
                    case TreasuryPeriod.Today:
                        filterFrom = egyptToday;
                        filterTo = egyptToday;
                        break;

                    case TreasuryPeriod.ThisMonth:
                        filterFrom = new DateOnly(egyptToday.Year, egyptToday.Month, 1);
                        filterTo = filterFrom.Value.AddMonths(1).AddDays(-1);
                        break;

                    case TreasuryPeriod.ThisYear:
                        filterFrom = new DateOnly(egyptToday.Year, 1, 1);
                        filterTo = new DateOnly(egyptToday.Year, 12, 31);
                        break;

                    case TreasuryPeriod.Custom:
                        break;
                }
            }

            if (filterFrom.HasValue)
            {
                DateTime fromDateTime = filterFrom.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(t => t.CreatedAt >= fromDateTime);
            }

            if (filterTo.HasValue)
            {
                DateTime toDateTime = filterTo.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(t => t.CreatedAt <= toDateTime);
            }

            query = query.OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);

            int totalCount = await query.CountAsync();

            var pagedData = await query
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .Select(t => new TreasuryTransactionResponseDto
                {
                    Id = t.Id,
                    Type = t.Type,
                    Amount = t.Amount,
                    Description = t.Description,
                    AppointmentId = t.AppointmentId,
                    DoctorWalletTransactionId = t.DoctorWalletTransaction != null ? t.DoctorWalletTransaction.Id : (int?)null,
                    OfferOrderId = t.OfferOrderId, 
                    UserName = t.User != null ? t.User.FullName : "غير متوفر",
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync();

            var pagedResult = new PagedResult<TreasuryTransactionResponseDto>
            {
                Items = pagedData,
                PageNumber = queryParams.PageNumber,
                PageSize = queryParams.PageSize,
                TotalCount = totalCount
            };

            return new ApiResponse<PagedResult<TreasuryTransactionResponseDto>>(pagedResult, "تم جلب تقرير حركات الخزينة بنجاح", 200, true);
        }

        public async Task<byte[]> ExportTreasuryTransactionsToExcelAsync(TreasuryQueryParameters queryParams)
        {
            var query = _context.TreasuryTransactions
                .Include(t => t.User)
                .Include(t => t.Appointment)
                .Include(t => t.DoctorWalletTransaction)
                .AsQueryable();

            if (queryParams.Type.HasValue)
            {
                query = query.Where(t => t.Type == queryParams.Type.Value);
            }

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            DateOnly egyptToday = DateOnly.FromDateTime(egyptNowTime);

            DateOnly? filterFrom = queryParams.FromDate;
            DateOnly? filterTo = queryParams.DateTo;

            if (queryParams.Period.HasValue)
            {
                switch (queryParams.Period.Value)
                {
                    case TreasuryPeriod.Today:
                        filterFrom = egyptToday;
                        filterTo = egyptToday;
                        break;
                    case TreasuryPeriod.ThisMonth:
                        filterFrom = new DateOnly(egyptToday.Year, egyptToday.Month, 1);
                        filterTo = filterFrom.Value.AddMonths(1).AddDays(-1);
                        break;
                    case TreasuryPeriod.ThisYear:
                        filterFrom = new DateOnly(egyptToday.Year, 1, 1);
                        filterTo = new DateOnly(egyptToday.Year, 12, 31);
                        break;
                    case TreasuryPeriod.Custom:
                        break;
                }
            }

            if (filterFrom.HasValue)
            {
                query = query.Where(t => t.CreatedAt >= filterFrom.Value.ToDateTime(TimeOnly.MinValue));
            }
            if (filterTo.HasValue)
            {
                query = query.Where(t => t.CreatedAt <= filterTo.Value.ToDateTime(TimeOnly.MaxValue));
            }

            query = query.OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);

            var transactions = await query
                .Select(t => new
                {
                    t.Id,
                    TypeText = t.Type == TransactionType.Income ? "إيراد" : "مصروف",
                    t.Amount,
                    Description = t.Description ?? "",
                    UserName = t.User != null ? t.User.FullName : "غير متوفر",
                    CreatedAt = t.CreatedAt.ToString("yyyy-MM-dd hh:mm tt")
                })
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Treasury Transactions");

            worksheet.RightToLeft = true;

            worksheet.Cell(1, 1).Value = "م";
            worksheet.Cell(1, 2).Value = "نوع الحركة";
            worksheet.Cell(1, 3).Value = "المبلغ";
            worksheet.Cell(1, 4).Value = "البيان / الوصف";
            worksheet.Cell(1, 5).Value = "الموظف المسؤول";
            worksheet.Cell(1, 6).Value = "تاريخ ووقت الحركة";

            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

            int rowIdx = 2;
            foreach (var item in transactions)
            {
                worksheet.Cell(rowIdx, 1).Value = item.Id;
                worksheet.Cell(rowIdx, 2).Value = item.TypeText;
                worksheet.Cell(rowIdx, 3).Value = item.Amount;
                worksheet.Cell(rowIdx, 4).Value = item.Description;
                worksheet.Cell(rowIdx, 5).Value = item.UserName;
                worksheet.Cell(rowIdx, 6).Value = item.CreatedAt;
                rowIdx++;
            }

            if (rowIdx > 2)
            {
                var dataRange = worksheet.Range(1, 1, rowIdx - 1, 6);
                dataRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                dataRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }

            worksheet.Columns().AdjustToContents();
            foreach (var col in worksheet.Columns())
            {
                if (col.Width < 18)
                {
                    col.Width = 20;
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
        public async Task<ApiResponse<TreasuryReportResponseDto>> GetTreasurySummaryAsync(TreasuryQueryParameters queryParams)
        {
            var query = _context.TreasuryTransactions.AsQueryable();

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            DateOnly egyptToday = DateOnly.FromDateTime(egyptNowTime);

            DateOnly? filterFrom = queryParams.FromDate;
            DateOnly? filterTo = queryParams.DateTo;

            if (queryParams.Period.HasValue)
            {
                switch (queryParams.Period.Value)
                {
                    case TreasuryPeriod.Today:
                        filterFrom = egyptToday;
                        filterTo = egyptToday;
                        break;

                    case TreasuryPeriod.ThisMonth:
                        filterFrom = new DateOnly(egyptToday.Year, egyptToday.Month, 1);
                        filterTo = filterFrom.Value.AddMonths(1).AddDays(-1);
                        break;

                    case TreasuryPeriod.ThisYear:
                        filterFrom = new DateOnly(egyptToday.Year, 1, 1);
                        filterTo = new DateOnly(egyptToday.Year, 12, 31);
                        break;

                    case TreasuryPeriod.Custom:
                        break;
                }
            }

            if (filterFrom.HasValue)
            {
                DateTime fromDateTime = filterFrom.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(t => t.CreatedAt >= fromDateTime);
            }

            if (filterTo.HasValue)
            {
                DateTime toDateTime = filterTo.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(t => t.CreatedAt <= toDateTime);
            }

            decimal totalIncome = await query
                .Where(t => t.Type == TransactionType.Income)
                .SumAsync(t => (decimal?)t.Amount) ?? 0m;

            decimal totalExpense = await query
                .Where(t => t.Type == TransactionType.Expense)
                .SumAsync(t => (decimal?)t.Amount) ?? 0m;

            decimal netProfit = totalIncome - totalExpense;

            decimal allTimeIncome = await _context.TreasuryTransactions
                .Where(t => t.Type == TransactionType.Income)
                .SumAsync(t => (decimal?)t.Amount) ?? 0m;

            decimal allTimeExpense = await _context.TreasuryTransactions
                .Where(t => t.Type == TransactionType.Expense)
                .SumAsync(t => (decimal?)t.Amount) ?? 0m;

            decimal currentTreasuryBalance = allTimeIncome - allTimeExpense;

            var summaryDto = new TreasuryReportResponseDto
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                NetProfit = netProfit,
                CurrentTreasuryBalance = currentTreasuryBalance
            };

            return new ApiResponse<TreasuryReportResponseDto>(summaryDto, "تم جلب الملخص المالي للخزينة بنجاح", 200, true);
        }
        
        public async Task<ApiResponse<bool>> UpdateExpenseAsync(int id, CreateExpenseDto dto, string currentUserId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);
            if (user == null)
                return new ApiResponse<bool>("المستخدم الحالي غير موجود في النظام", 404, false);

            var transaction = await _context.TreasuryTransactions
                .Include(t => t.DoctorWalletTransaction)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction == null)
                return new ApiResponse<bool>("الحركة غير موجودة في الخزينة", 404, false);

            if (transaction.AppointmentId.HasValue)
                return new ApiResponse<bool>("عذراً، لا يمكن تعديل حركة مرتبطة بحجز كشف من الخزينة", 400, false);

            if (transaction.DoctorWalletTransaction != null)
                return new ApiResponse<bool>("عذراً، لا يمكن تعديل حركة مرتبطة بمحفظة الطبيب", 400, false);

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);

            transaction.Amount = dto.Amount;
            transaction.Description = dto.Description;
            transaction.UserId = currentUserId;
            transaction.CreatedAt = egyptNow;

            _context.TreasuryTransactions.Update(transaction);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم تعديل الحركة وتحديث البيانات بنجاح", 200, true);
        }
        public async Task<ApiResponse<bool>> DeleteExpenseAsync(int id)
        {
            var transaction = await _context.TreasuryTransactions
                .Include(t => t.DoctorWalletTransaction)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction == null)
                return new ApiResponse<bool>("الحركة غير موجودة في الخزينة", 404, false);

            if (transaction.AppointmentId.HasValue)
                return new ApiResponse<bool>("عذراً، لا يمكن حذف حركة مرتبطة بحجز كشف بشكل مباشر من الخزينة", 400, false);

            if (transaction.DoctorWalletTransaction != null)
                return new ApiResponse<bool>("عذراً، لا يمكن حذف حركة مرتبطة بمحفظة الطبيب", 400, false);

            _context.TreasuryTransactions.Remove(transaction);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم حذف الحركة من الخزينة بنجاح", 200, true);
        }
    }
}