using Application.DTOs;
using Application.DTOs.DoctorWalletTransaction;
using Application.Interface;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class DoctorWalletService : IDoctorWalletService
    {
        private readonly ApplicationDbContext _context;

        public DoctorWalletService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<PagedResult<DoctorWalletTransactionDto>>> GetDoctorWalletTransactionsPagedAsync(DoctorWalletFilterDto filter)
        {
            var query = _context.DoctorWalletTransactions
                .Include(t => t.Employee)
                    .ThenInclude(e => e.User)
                .Include(t => t.Doctor)
                    .ThenInclude(d => d.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.DoctorId))
            {
                var doctorExists = await _context.Doctors.AnyAsync(d => d.UserId == filter.DoctorId);
                if (!doctorExists)
                    return new ApiResponse<PagedResult<DoctorWalletTransactionDto>>(null, "الطبيب المحدد غير موجود", 404, false);

                query = query.Where(t => t.DoctorId == filter.DoctorId);
            }

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            DateOnly egyptToday = DateOnly.FromDateTime(egyptNowTime);

            DateOnly? filterFrom = filter.FromDate;
            DateOnly? filterTo = filter.ToDate;

            if (filter.Period.HasValue)
            {
                switch (filter.Period.Value)
                {
                    case WalletReportPeriod.Today:
                        filterFrom = egyptToday;
                        filterTo = egyptToday;
                        break;

                    case WalletReportPeriod.ThisMonth:
                        filterFrom = new DateOnly(egyptToday.Year, egyptToday.Month, 1);
                        filterTo = filterFrom.Value.AddMonths(1).AddDays(-1);
                        break;

                    case WalletReportPeriod.ThisYear:
                        filterFrom = new DateOnly(egyptToday.Year, 1, 1);
                        filterTo = new DateOnly(egyptToday.Year, 12, 31);
                        break;

                    case WalletReportPeriod.Custom:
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

            if (filter.Type.HasValue)
                query = query.Where(t => t.Type == filter.Type.Value);

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(t => new DoctorWalletTransactionDto
                {
                    Id = t.Id,
                    DoctorId = t.DoctorId,
                    DoctorName = t.Doctor != null && t.Doctor.User != null ? t.Doctor.User.FullName : "طبيب غير محدد",
                    Type = t.Type,
                    Amount = t.Amount,
                    AppointmentId = t.AppointmentId,
                    EmployeeName = t.Employee != null && t.Employee.User != null ? t.Employee.User.FullName : null,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync();

            var pagedResult = new PagedResult<DoctorWalletTransactionDto>
            {
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalCount = totalCount,
                Items = items
            };

            return new ApiResponse<PagedResult<DoctorWalletTransactionDto>>(pagedResult, "تم جلب تقرير حركات المحفظة بنجاح", 200, true);
        }

        public async Task<ApiResponse<DoctorWalletSummaryResultDto>> GetDoctorWalletSummaryAsync(DoctorWalletFilterDto filter)
        {
            var allTransactionsQuery = _context.DoctorWalletTransactions.AsQueryable();
            var periodTransactionsQuery = _context.DoctorWalletTransactions.AsQueryable();

            string reportTitle = "ملخص محفظة جميع الأطباء";

            if (!string.IsNullOrEmpty(filter.DoctorId))
            {
                var doctor = await _context.Doctors
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.UserId == filter.DoctorId);

                if (doctor == null)
                    return new ApiResponse<DoctorWalletSummaryResultDto>(null, "الطبيب غير موجود", 404, false);

                allTransactionsQuery = allTransactionsQuery.Where(t => t.DoctorId == filter.DoctorId);
                periodTransactionsQuery = periodTransactionsQuery.Where(t => t.DoctorId == filter.DoctorId);
                reportTitle = $"ملخص محفظة الطبيب: {doctor.User?.FullName}";
            }

            var allTransactions = await allTransactionsQuery.ToListAsync();
            decimal totalDepositsAll = allTransactions.Where(t => t.Type == WalletTransactionType.Deposit).Sum(t => t.Amount);
            decimal totalWithdrawalsAll = allTransactions.Where(t => t.Type == WalletTransactionType.Withdrawal).Sum(t => t.Amount);
            decimal overallBalance = totalDepositsAll - totalWithdrawalsAll;

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            DateOnly egyptToday = DateOnly.FromDateTime(egyptNowTime);

            DateOnly? filterFrom = filter.FromDate;
            DateOnly? filterTo = filter.ToDate;

            if (filter.Period.HasValue)
            {
                switch (filter.Period.Value)
                {
                    case WalletReportPeriod.Today:
                        filterFrom = egyptToday;
                        filterTo = egyptToday;
                        break;

                    case WalletReportPeriod.ThisMonth:
                        filterFrom = new DateOnly(egyptToday.Year, egyptToday.Month, 1);
                        filterTo = filterFrom.Value.AddMonths(1).AddDays(-1);
                        break;

                    case WalletReportPeriod.ThisYear:
                        filterFrom = new DateOnly(egyptToday.Year, 1, 1);
                        filterTo = new DateOnly(egyptToday.Year, 12, 31);
                        break;

                    case WalletReportPeriod.Custom:
                        break;
                }
            }

            if (filterFrom.HasValue)
            {
                DateTime fromDateTime = filterFrom.Value.ToDateTime(TimeOnly.MinValue);
                periodTransactionsQuery = periodTransactionsQuery.Where(t => t.CreatedAt >= fromDateTime);
            }

            if (filterTo.HasValue)
            {
                DateTime toDateTime = filterTo.Value.ToDateTime(TimeOnly.MaxValue);
                periodTransactionsQuery = periodTransactionsQuery.Where(t => t.CreatedAt <= toDateTime);
            }

            var periodTransactions = await periodTransactionsQuery.ToListAsync();

            decimal periodDeposits = periodTransactions.Where(t => t.Type == WalletTransactionType.Deposit).Sum(t => t.Amount);
            decimal periodWithdrawals = periodTransactions.Where(t => t.Type == WalletTransactionType.Withdrawal).Sum(t => t.Amount);
            decimal periodNetBalance = periodDeposits - periodWithdrawals;

            var result = new DoctorWalletSummaryResultDto
            {
                DoctorId = filter.DoctorId ?? "ALL",
                DoctorName = reportTitle,
                PeriodDeposits = periodDeposits,
                PeriodWithdrawals = periodWithdrawals,
                PeriodNetBalance = periodNetBalance,
                TotalOverallBalance = overallBalance
            };

            return new ApiResponse<DoctorWalletSummaryResultDto>(result, "تم جلب ملخص محفظة الطبيب للفترة المحددة بنجاح", 200, true);
        }

        public async Task<ApiResponse<DoctorWalletTransactionDto>> GetWalletTransactionByIdAsync(int id)
        {
            var transaction = await _context.DoctorWalletTransactions
                .Include(t => t.Doctor)
                    .ThenInclude(d => d.User)
                .Include(t => t.Appointment)
                .Include(t => t.Employee)
                    .ThenInclude(d => d.User)
                .Include(t => t.TreasuryTransaction)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction == null)
                return new ApiResponse<DoctorWalletTransactionDto>("حركة المحفظة غير موجودة", 404, false);

            var transactionDto = new DoctorWalletTransactionDto
            {
                Id = transaction.Id,
                DoctorId = transaction.DoctorId,
                DoctorName = transaction.Doctor.User.FullName, 
                Type = transaction.Type,
                Amount = transaction.Amount,
                AppointmentId = transaction.AppointmentId,
                
                EmployeeName = transaction.Employee?.User.FullName, 
                Description = transaction.Description,
                CreatedAt = transaction.CreatedAt,
            };

            return new ApiResponse<DoctorWalletTransactionDto>(transactionDto, "تم جلب تفاصيل حركة المحفظة بنجاح", 200, true);
        }
        public async Task<ApiResponse<bool>> DepositToWalletAsync(DoctorDepositDto dto, string employeeUserId)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == employeeUserId);
            if (employee == null)
                return new ApiResponse<bool>(false, "الموظف غير موجود أو ليس لديه صلاحية", 401, false);

            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.UserId == dto.DoctorId);

            if (doctor == null)
                return new ApiResponse<bool>(false, "الطبيب المحدد غير موجود", 404, false);

            if (dto.Amount <= 0)
                return new ApiResponse<bool>(false, "مبلغ الإيداع يجب أن يكون أكبر من الصفر", 400, false);

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            var walletTransaction = new DoctorWalletTransaction
            {
                DoctorId = dto.DoctorId,
                EmployeeId = employee.UserId,
                Type = WalletTransactionType.Deposit,
                Amount = dto.Amount,
                Description = string.IsNullOrEmpty(dto.Description) ? $"إيداع يدوي لمحفظة الطبيب: {doctor.User?.FullName}" : dto.Description,
                CreatedAt = egyptNowTime
            };

            await _context.DoctorWalletTransactions.AddAsync(walletTransaction);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم إيداع المبلغ في محفظة الطبيب وتسجيل الحركة المالية بنجاح", 200, true);
        }


        public async Task<ApiResponse<bool>> WithdrawFromWalletAsync(DoctorWithdrawDto dto, string employeeUserId)
        {
            var employee = await _context.Employees
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.UserId == employeeUserId);

            if (employee == null)
                return new ApiResponse<bool>(false, "الموظف غير موجود أو ليس لديه صلاحية", 401, false);

            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.UserId == dto.DoctorId);

            if (doctor == null)
                return new ApiResponse<bool>(false, "الطبيب المحدد غير موجود", 404, false);

            if (dto.Amount <= 0)
                return new ApiResponse<bool>(false, "مبلغ السحب يجب أن يكون أكبر من الصفر", 400, false);

            var transactions = await _context.DoctorWalletTransactions
                .Where(t => t.DoctorId == dto.DoctorId)
                .ToListAsync();

            decimal totalDeposits = transactions.Where(t => t.Type == WalletTransactionType.Deposit).Sum(t => t.Amount);
            decimal totalWithdrawals = transactions.Where(t => t.Type == WalletTransactionType.Withdrawal).Sum(t => t.Amount);
            decimal currentBalance = totalDeposits - totalWithdrawals;

            if (currentBalance < dto.Amount)
                return new ApiResponse<bool>(false, $"عذراً، رصيد الدكتور الحالي ({currentBalance:N2}) لا يفي بالمبلغ المطلوب سحبه ({dto.Amount:N2})", 400, false);

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);

            string baseDescription = string.IsNullOrEmpty(dto.Description)
                ? $"سحب مستحقات مالية للطبيب: {doctor.User?.FullName}"
                : dto.Description;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var treasuryTransaction = new TreasuryTransaction
                {
                    Type = TransactionType.Expense,
                    Amount = dto.Amount,
                    Description = $"{baseDescription} (دكتور: {doctor.User?.FullName} - بواسطة موظف: {employee.User?.FullName})",
                    UserId = employeeUserId,
                    CreatedAt = egyptNowTime
                };

                await _context.TreasuryTransactions.AddAsync(treasuryTransaction);
                await _context.SaveChangesAsync();

                string finalDescription = $"{baseDescription} (بواسطة الموظف: {employee.User?.FullName})";

                var walletTransaction = new DoctorWalletTransaction
                {
                    DoctorId = dto.DoctorId,
                    EmployeeId = employee.UserId,
                    Type = WalletTransactionType.Withdrawal,
                    Amount = dto.Amount,
                    Description = finalDescription,
                    TreasuryTransactionId = treasuryTransaction.Id,
                    CreatedAt = egyptNowTime
                };

                await _context.DoctorWalletTransactions.AddAsync(walletTransaction);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تم سحب المبلغ من محفظة الطبيب وتسجيل الحركة المالية بنجاح", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return new ApiResponse<bool>(false, "حدثت مشكلة أثناء تنفيذ العملية المالية، تم التراجع عن التغييرات", 500, false);
            }
        }
        public async Task<ApiResponse<bool>> DeleteWalletTransactionAsync(int transactionId)
        {
            var walletTransaction = await _context.DoctorWalletTransactions
                .Include(t => t.TreasuryTransaction)
                .FirstOrDefaultAsync(t => t.Id == transactionId);

            if (walletTransaction == null)
                return new ApiResponse<bool>(false, "حركة المحفظة غير موجودة", 404, false);

            if (walletTransaction.AppointmentId.HasValue)
                return new ApiResponse<bool>(false, "لا يمكن حذف هذه الحركة لأنها مرتبطة بموعد طبي ولا يُسمح بتعديلها يدوياً", 400, false);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (walletTransaction.TreasuryTransaction != null)
                {
                    _context.TreasuryTransactions.Remove(walletTransaction.TreasuryTransaction);
                }

                _context.DoctorWalletTransactions.Remove(walletTransaction);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تم حذف الحركة بنجاح وتحديث الخزينة ومحفظة الطبيب", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>(false, "حدث خطأ أثناء محاولة حذف الحركة المالية", 500, false);
            }
        }

    }
}