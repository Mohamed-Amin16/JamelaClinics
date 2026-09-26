using Application.DTOs;
using Application.DTOs.Appointment;
using Application.Interface;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApplicationDbContext _context;

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<bool>> CreateAppointmentAsync(CreateAppointmentDto model, string currentUserId)
        {
            var schedule = await _context.DoctorSchedules
                .Include(ds => ds.Doctor)
                .FirstOrDefaultAsync(ds => ds.Id == model.DoctorScheduleId);

            if (schedule == null)
                return new ApiResponse<bool>("جدول الموعد غير موجود", 404, false);

            if (!schedule.IsActive || !schedule.Doctor.IsActive)
                return new ApiResponse<bool>("عذراً، الطبيب أو جدول الموعد غير مفعل حالياً", 400, false);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.UserId == currentUserId);

            if (employee == null)
                return new ApiResponse<bool>("المستخدم الحالي ليس موظفاً مسجلاً في النظام", 403, false);

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptCurrentTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);

            decimal baseDoctorEarnings = model.ConsultationFee * (schedule.Doctor.DoctorPercentage / 100);
            
            if (model.DiscountAmount > baseDoctorEarnings)
            {
                return new ApiResponse<bool>($"عذراً، قيمة الخصم ({model.DiscountAmount}) أكبر من أرباح الدكتور المستحقة من الكشف. أقصى مسموح للخصم هو: {baseDoctorEarnings} جنيه", 400, false);
            }

            decimal doctorEarnings = baseDoctorEarnings - model.DiscountAmount;

            decimal centerEarnings = model.ConsultationFee - baseDoctorEarnings;
            
            int existingAppointmentsCount = await _context.Appointments
                .CountAsync(a => a.DoctorScheduleId == model.DoctorScheduleId);

            int nextQueueNumber = existingAppointmentsCount + 1;

            AppointmentStatus initialStatus = model.IsPaid
                ? AppointmentStatus.InProgress
                : AppointmentStatus.Unpaid;

            var appointment = new Appointment
            {
                PatientName = model.PatientName,
                PatientPhoneNumber = model.PatientPhoneNumber,
                PatientAddress = model.PatientAddress,
                VisitType = model.VisitType,
                DoctorScheduleId = model.DoctorScheduleId,
                EmployeeId = employee.UserId,
                AppointmentDate = schedule.Date,
                ConsultationFee = model.ConsultationFee,
                DiscountAmount = model.DiscountAmount,
                DoctorPercentage = schedule.Doctor.DoctorPercentage,
                CenterPercentage = schedule.Doctor.CenterPercentage,

                DoctorEarnings = doctorEarnings,       
                CenterEarnings = centerEarnings,
                DoctorId = schedule.DoctorId,
                QueueNumber = nextQueueNumber,
                Status = initialStatus,
                CreatedAt = egyptCurrentTime
            };

            await _context.Appointments.AddAsync(appointment);
            await _context.SaveChangesAsync();

            if (model.IsPaid)
            {
                decimal netPaidAmount = model.ConsultationFee - model.DiscountAmount;

                var treasuryTransaction = new TreasuryTransaction
                {
                    Type = TransactionType.Income,
                    Amount = netPaidAmount,
                    Description = $"إيراد كشف المريض: {model.PatientName} (رقم الحجز: {appointment.Id})",
                    AppointmentId = appointment.Id,
                    UserId = currentUserId,
                    CreatedAt = egyptCurrentTime
                };

                await _context.TreasuryTransactions.AddAsync(treasuryTransaction);
                await _context.SaveChangesAsync();
            }

            return new ApiResponse<bool>(true, $"تم إضافة الحجز بنجاح، رقم الدور في الطابور: {nextQueueNumber}", 201, true);
        }

        public async Task<ApiResponse<PagedResult<AppointmentResponseDto>>> GetAppointmentsReportAsync(AppointmentQueryParameters queryParams)
        {
            var query = _context.Appointments
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.User)
                .Include(a => a.Employee)
                    .ThenInclude(e => e.User)
                .Include(a => a.CancelledByEmployee)
                    .ThenInclude(ce => ce.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(queryParams.DoctorId))
            {
                query = query.Where(a => a.DoctorId == queryParams.DoctorId);
            }

            if (!string.IsNullOrEmpty(queryParams.EmployeeId))
            {
                query = query.Where(a => a.EmployeeId == queryParams.EmployeeId);
            }


            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            DateOnly egyptToday = DateOnly.FromDateTime(egyptNowTime);

            DateOnly? filterFrom = queryParams.FromDate;
            DateOnly? filterTo = queryParams.ToDate;

            if (queryParams.Period.HasValue)
            {
                switch (queryParams.Period.Value)
                {
                    case AppointmentPeriod.Today:
                        filterFrom = egyptToday;
                        filterTo = egyptToday;
                        break;

                    case AppointmentPeriod.ThisMonth:
                        filterFrom = new DateOnly(egyptToday.Year, egyptToday.Month, 1);
                        filterTo = filterFrom.Value.AddMonths(1).AddDays(-1);
                        break;

                    case AppointmentPeriod.ThisYear:
                        filterFrom = new DateOnly(egyptToday.Year, 1, 1);
                        filterTo = new DateOnly(egyptToday.Year, 12, 31);
                        break;

                    case AppointmentPeriod.Custom:
                        break;
                }
            }

            if (filterFrom.HasValue)
            {
                DateTime fromDateTime = filterFrom.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(a => a.CreatedAt >= fromDateTime);
            }

            if (filterTo.HasValue)
            {
                DateTime toDateTime = filterTo.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(a => a.CreatedAt <= toDateTime);
            }

            query = query.OrderByDescending(a => a.CreatedAt);
            int totalCount = await query.CountAsync();

            var pagedData = await query
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .Select(a => new AppointmentResponseDto
                {
                    Id = a.Id,
                    PatientName = a.PatientName,
                    PatientPhoneNumber = a.PatientPhoneNumber,
                    PatientAddress = a.PatientAddress ?? "",
                    VisitType = a.VisitType,
                    QueueNumber = a.QueueNumber,
                    AppointmentDate = a.AppointmentDate,
                    CreatedAt = a.CreatedAt,
                    DoctorScheduleId = a.DoctorScheduleId,
                    DoctorName = a.Doctor.User != null ? a.Doctor.User.FullName : "غير متوفر",
                    EmployeeName = a.Employee.User != null ? a.Employee.User.FullName : "غير متوفر",
                    CancelledByEmployeeName = a.CancelledByEmployee != null && a.CancelledByEmployee.User != null
                        ? a.CancelledByEmployee.User.FullName
                        : "",
                    Status = a.Status,
                    ConsultationFee = a.ConsultationFee,
                    DiscountAmount = a.DiscountAmount,
                    DoctorPercentage = a.DoctorPercentage,
                    CenterPercentage = a.CenterPercentage,
                    DoctorEarnings = a.DoctorEarnings,
                    CenterEarnings = a.CenterEarnings,
                })
                .ToListAsync();

            var pagedResult = new PagedResult<AppointmentResponseDto>
            {
                Items = pagedData,
                PageNumber = queryParams.PageNumber,
                PageSize = queryParams.PageSize,
                TotalCount = totalCount
            };

            return new ApiResponse<PagedResult<AppointmentResponseDto>>(pagedResult, "تم جلب الحجوزات بنجاح", 200, true);
        }
        public async Task<byte[]> ExportAppointmentsToExcelAsync(AppointmentQueryParameters queryParams)
        {
            var query = _context.Appointments
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.User)
                .Include(a => a.Employee)
                    .ThenInclude(e => e.User)
                .Include(a => a.CancelledByEmployee)
                    .ThenInclude(ce => ce.User)
                .Where(a => a.Status != AppointmentStatus.Cancelled)
                .AsQueryable();

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            DateOnly egyptToday = DateOnly.FromDateTime(egyptNowTime);

            DateOnly? filterFrom = queryParams.FromDate;
            DateOnly? filterTo = queryParams.ToDate;

            if (queryParams.Period.HasValue)
            {
                switch (queryParams.Period.Value)
                {
                    case AppointmentPeriod.Today:
                        filterFrom = egyptToday;
                        filterTo = egyptToday;
                        break;
                    case AppointmentPeriod.ThisMonth:
                        filterFrom = new DateOnly(egyptToday.Year, egyptToday.Month, 1);
                        filterTo = filterFrom.Value.AddMonths(1).AddDays(-1);
                        break;
                    case AppointmentPeriod.ThisYear:
                        filterFrom = new DateOnly(egyptToday.Year, 1, 1);
                        filterTo = new DateOnly(egyptToday.Year, 12, 31);
                        break;
                    case AppointmentPeriod.Custom:
                        break;
                }
            }

            if (filterFrom.HasValue)
            {
                query = query.Where(a => a.CreatedAt >= filterFrom.Value.ToDateTime(TimeOnly.MinValue));
            }
            if (filterTo.HasValue)
            {
                query = query.Where(a => a.CreatedAt <= filterTo.Value.ToDateTime(TimeOnly.MaxValue));
            }

            var appointments = await query
                .Select(a => new
                {
                    a.Id,
                    PatientName = a.PatientName ?? "",
                    PatientPhone = a.PatientPhoneNumber ?? "",
                    PatientAddress = a.PatientAddress ?? "",
                    VisitType = a.VisitType.ToString(),
                    QueueNumber = a.QueueNumber,
                    AppointmentDate = a.AppointmentDate.ToString("yyyy-MM-dd"),
                    DoctorName = a.Doctor.User != null ? a.Doctor.User.FullName : "غير متوفر",
                    EmployeeName = a.Employee.User != null ? a.Employee.User.FullName : "غير متوفر",

                    StatusText = a.Status == AppointmentStatus.Unpaid ? "غير مدفوع" :
                                 a.Status == AppointmentStatus.InProgress ? "مدفوع (قيد التنفيذ)" :
                                 a.Status == AppointmentStatus.Completed ? "مكتمل" : a.Status.ToString(),
                    a.ConsultationFee,
                    a.DiscountAmount, // <-- إضافة الخصم
                    NetFee = a.ConsultationFee - a.DiscountAmount, // الصافي المحصل
                    a.DoctorPercentage,
                    a.CenterPercentage,
                    a.DoctorEarnings,
                    a.CenterEarnings,
                    CreatedAt = a.CreatedAt.ToString("yyyy-MM-dd hh:mm tt")
                })
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Appointments");

            worksheet.RightToLeft = true;

            // تحديث العناوين وإضافة أعمدة الخصم والصافي
            worksheet.Cell(1, 1).Value = "م";
            worksheet.Cell(1, 2).Value = "اسم المريض";
            worksheet.Cell(1, 3).Value = "رقم الهاتف";
            worksheet.Cell(1, 4).Value = "عنوان المريض";
            worksheet.Cell(1, 5).Value = "نوع الزيارة";
            worksheet.Cell(1, 6).Value = "تاريخ الحجز";
            worksheet.Cell(1, 7).Value = "الطبيب";
            worksheet.Cell(1, 8).Value = "الموظف المسئول";
            worksheet.Cell(1, 9).Value = "الحالة ودفع الكشف";
            worksheet.Cell(1, 10).Value = "سعر الكشف";
            worksheet.Cell(1, 11).Value = "قيمة الخصم";    // عمود جديد
            worksheet.Cell(1, 12).Value = "الصافي المحصل"; // عمود جديد
            worksheet.Cell(1, 13).Value = "نسبة الطبيب %";
            worksheet.Cell(1, 14).Value = "أرباح الطبيب";
            worksheet.Cell(1, 15).Value = "نسبة العيادة %";
            worksheet.Cell(1, 16).Value = "أرباح العيادة";
            worksheet.Cell(1, 17).Value = "تاريخ الإنشاء";

            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

            int rowIdx = 2;
            foreach (var item in appointments)
            {
                worksheet.Cell(rowIdx, 1).Value = item.Id;
                worksheet.Cell(rowIdx, 2).Value = item.PatientName;
                worksheet.Cell(rowIdx, 3).Value = item.PatientPhone;
                worksheet.Cell(rowIdx, 4).Value = item.PatientAddress;
                worksheet.Cell(rowIdx, 5).Value = item.VisitType;
                worksheet.Cell(rowIdx, 6).Value = item.AppointmentDate;
                worksheet.Cell(rowIdx, 7).Value = item.DoctorName;
                worksheet.Cell(rowIdx, 8).Value = item.EmployeeName;
                worksheet.Cell(rowIdx, 9).Value = item.StatusText;
                worksheet.Cell(rowIdx, 10).Value = item.ConsultationFee;
                worksheet.Cell(rowIdx, 11).Value = item.DiscountAmount; // تعبئة الخصم
                worksheet.Cell(rowIdx, 12).Value = item.NetFee;
                worksheet.Cell(rowIdx, 13).Value = item.DoctorPercentage;
                worksheet.Cell(rowIdx, 14).Value = item.DoctorEarnings;
                worksheet.Cell(rowIdx, 15).Value = item.CenterPercentage;
                worksheet.Cell(rowIdx, 16).Value = item.CenterEarnings;
                worksheet.Cell(rowIdx, 17).Value = item.CreatedAt;
                rowIdx++;
            }

            if (rowIdx > 2)
            {
                // تم تعديل النطاق ليناسب إجمالي الـ 17 عموداً
                var dataRange = worksheet.Range(1, 1, rowIdx - 1, 17);
                dataRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                dataRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }

            worksheet.Columns().AdjustToContents();
            foreach (var col in worksheet.Columns())
            {
                if (col.Width < 15)
                {
                    col.Width = 18;
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
        public async Task<ApiResponse<bool>> CancelAppointmentAsync(int appointmentId, string currentUserId)
        {
            var appointment = await _context.Appointments
                    .Include(a => a.TreasuryTransaction)
                    .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null)
                return new ApiResponse<bool>("الحجز غير موجود", 404, false);

            if (appointment.Status == AppointmentStatus.Cancelled)
                return new ApiResponse<bool>("هذا الحجز ملغي بالفعل", 400, false);


            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.UserId == currentUserId);

            if (employee == null)
                return new ApiResponse<bool>("المستخدم الحالي ليس موظفاً مسجلاً في النظام", 403, false);

            if (appointment.TreasuryTransaction != null)
            {
                _context.TreasuryTransactions.Remove(appointment.TreasuryTransaction);
            }

            appointment.Status = AppointmentStatus.Cancelled;

            appointment.CancelledByEmployeeId = employee.UserId;
            
            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم إلغاء الحجز بنجاح", 200, true);
        }

        public async Task<ApiResponse<bool>> MarkAppointmentAsPaidAsync(int appointmentId, string currentUserId)
        {
            var appointment = await _context.Appointments
                     .Include(a => a.TreasuryTransaction)
                     .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null)
                return new ApiResponse<bool>("الحجز غير موجود", 404, false);

            if (appointment.Status == AppointmentStatus.Cancelled)
                return new ApiResponse<bool>("لا يمكن تعديل حجز ملغي", 400, false);

            if (appointment.Status == AppointmentStatus.Completed)
                return new ApiResponse<bool>("هذا الحجز مكتمل بالفعل", 400, false);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.UserId == currentUserId);

            if (employee == null)
                return new ApiResponse<bool>("المستخدم الحالي ليس موظفاً مسجلاً في النظام", 403, false);

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptCurrentTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            if (appointment.TreasuryTransaction == null)
            {
                decimal netPaidAmount = appointment.ConsultationFee - appointment.DiscountAmount;

                var treasuryTransaction = new TreasuryTransaction
                {
                    Type = TransactionType.Income,
                    Amount = netPaidAmount,
                    Description = $"إيراد كشف المريض: {appointment.PatientName} (رقم الحجز: {appointment.Id})",
                    AppointmentId = appointment.Id,
                    UserId = currentUserId,
                    CreatedAt = egyptCurrentTime
                };

                await _context.TreasuryTransactions.AddAsync(treasuryTransaction);
            }
            else
            {
                appointment.TreasuryTransaction.Amount = appointment.ConsultationFee - appointment.DiscountAmount;
                appointment.TreasuryTransaction.Description = $"إيراد كشف المريض: {appointment.PatientName} (رقم الحجز: {appointment.Id})";
                appointment.TreasuryTransaction.UserId = currentUserId;
                appointment.TreasuryTransaction.CreatedAt = egyptCurrentTime;

                _context.TreasuryTransactions.Update(appointment.TreasuryTransaction);
            }

            appointment.Status = AppointmentStatus.InProgress;

            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم تحديث حالة الحجز إلى مدفوع (قيد التنفيذ) بنجاح", 200, true);
        }

        public async Task<ApiResponse<bool>> CompleteAppointmentAsync(int appointmentId, string currentUserId)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null)
                return new ApiResponse<bool>("الحجز غير موجود", 404, false);

            if (appointment.Status == AppointmentStatus.Cancelled)
                return new ApiResponse<bool>("لا يمكن إتمام حجز ملغي", 400, false);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.UserId == currentUserId);

            if (employee == null)
                return new ApiResponse<bool>("المستخدم الحالي ليس موظفاً مسجلاً في النظام", 403, false);

            appointment.Status = AppointmentStatus.Completed;

            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم إتمام الحجز بنجاح", 200, true);
        }
        public async Task<ApiResponse<List<AppointmentResponseDto>>> GetAppointmentsByScheduleIdAsync(int scheduleId)
        {
            var scheduleExists = await _context.DoctorSchedules.AnyAsync(ds => ds.Id == scheduleId);
            if (!scheduleExists)
                return new ApiResponse<List<AppointmentResponseDto>>("جدول الموعد غير موجود", 404, false);

            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.User)
                .Include(a => a.Employee)
                    .ThenInclude(e => e.User)
                .Include(a => a.CancelledByEmployee)
                    .ThenInclude(ce => ce.User)
                .Where(a => a.DoctorScheduleId == scheduleId)
                .Select(a => new AppointmentResponseDto
                {
                    Id = a.Id,
                    PatientName = a.PatientName,
                    PatientPhoneNumber = a.PatientPhoneNumber,
                    PatientAddress = a.PatientAddress ?? "",
                    VisitType = a.VisitType,
                    QueueNumber = a.QueueNumber,
                    AppointmentDate = a.AppointmentDate,
                    CreatedAt = a.CreatedAt,
                    DoctorScheduleId = a.DoctorScheduleId,
                    DoctorName = a.Doctor.User != null ? a.Doctor.User.FullName : "غير متوفر",
                    EmployeeName = a.Employee.User != null ? a.Employee.User.FullName : "غير متوفر",
                    CancelledByEmployeeName = a.CancelledByEmployee != null && a.CancelledByEmployee.User != null
                        ? a.CancelledByEmployee.User.FullName
                        : "",
                    Status = a.Status,
                    ConsultationFee = a.ConsultationFee,
                    DoctorPercentage = a.DoctorPercentage,
                    CenterPercentage = a.CenterPercentage,
                    DoctorEarnings = a.DoctorEarnings,
                    CenterEarnings = a.CenterEarnings,
                })
                .ToListAsync();

            return new ApiResponse<List<AppointmentResponseDto>>(appointments, "تم جلب حجوزات الجدول بنجاح", 200, true);
        }

        public async Task<ApiResponse<bool>> UpdateAppointmentAsync(UpdateAppointmentDto model, string currentUserId)
        {
            var appointment = await _context.Appointments
                .Include(a => a.DoctorSchedule)
                    .ThenInclude(ds => ds.Doctor)
                .Include(a => a.TreasuryTransaction)
                .FirstOrDefaultAsync(a => a.Id == model.Id);

            if (appointment == null)
                return new ApiResponse<bool>("الحجز غير موجود", 404, false);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.UserId == currentUserId);

            if (employee == null)
                return new ApiResponse<bool>("المستخدم الحالي ليس موظفاً مسجلاً في النظام", 403, false);

            decimal doctorPercentage = appointment.DoctorPercentage;

            if (appointment.DoctorScheduleId != model.DoctorScheduleId)
            {
                var newSchedule = await _context.DoctorSchedules
                    .Include(ds => ds.Doctor)
                    .FirstOrDefaultAsync(ds => ds.Id == model.DoctorScheduleId);

                if (newSchedule == null)
                    return new ApiResponse<bool>("جدول الموعد الجديد غير موجود", 404, false);

                if (!newSchedule.IsActive || !newSchedule.Doctor.IsActive)
                    return new ApiResponse<bool>("عذراً، الطبيب أو جدول الموعد الجديد غير مفعل حالياً", 400, false);

                int existingAppointmentsCount = await _context.Appointments
                    .CountAsync(a => a.DoctorScheduleId == model.DoctorScheduleId
                                && a.Id != appointment.Id);
                int nextQueueNumber = existingAppointmentsCount + 1;

                appointment.DoctorScheduleId = model.DoctorScheduleId;
                appointment.DoctorId = newSchedule.DoctorId;
                appointment.AppointmentDate = newSchedule.Date;
                appointment.QueueNumber = nextQueueNumber;

                doctorPercentage = newSchedule.Doctor.DoctorPercentage;
                appointment.DoctorPercentage = doctorPercentage;
                appointment.CenterPercentage = newSchedule.Doctor.CenterPercentage;
            }

            decimal baseDoctorEarnings = model.ConsultationFee * (doctorPercentage / 100);

            if (model.DiscountAmount > baseDoctorEarnings)
            {
                return new ApiResponse<bool>($"عذراً، قيمة الخصم ({model.DiscountAmount}) أكبر من أرباح الدكتور المستحقة من الكشف. أقصى مسموح للخصم هو: {baseDoctorEarnings} جنيه", 400, false);
            }

            decimal doctorEarnings = baseDoctorEarnings - model.DiscountAmount;
            decimal centerEarnings = model.ConsultationFee - baseDoctorEarnings;

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptCurrentTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);

            appointment.PatientName = model.PatientName;
            appointment.PatientPhoneNumber = model.PatientPhoneNumber;
            appointment.PatientAddress = model.PatientAddress;
            appointment.VisitType = model.VisitType;
            appointment.ConsultationFee = model.ConsultationFee;
            appointment.DiscountAmount = model.DiscountAmount;
            appointment.DoctorEarnings = doctorEarnings;
            appointment.CenterEarnings = centerEarnings;

            appointment.EmployeeId = employee.UserId;
            appointment.CreatedAt = egyptCurrentTime;
            appointment.CancelledByEmployeeId = null;

            bool wasPaid = appointment.Status != AppointmentStatus.Unpaid;
            bool isNowPaid = model.IsPaid;                                

            if (wasPaid && !isNowPaid)
            {
                if (appointment.TreasuryTransaction != null)
                {
                    _context.TreasuryTransactions.Remove(appointment.TreasuryTransaction);
                }
                appointment.Status = AppointmentStatus.Unpaid;
            }
            else if (!wasPaid && isNowPaid)
            {
                decimal netPaidAmount = model.ConsultationFee - model.DiscountAmount;

                var treasuryTransaction = new TreasuryTransaction
                {
                    Type = TransactionType.Income,
                    Amount = netPaidAmount,
                    Description = $"إيراد كشف المريض: {model.PatientName} (رقم الحجز: {appointment.Id})",
                    AppointmentId = appointment.Id,
                    UserId = currentUserId,
                    CreatedAt = egyptCurrentTime
                };

                await _context.TreasuryTransactions.AddAsync(treasuryTransaction);
                appointment.Status = AppointmentStatus.InProgress;
            }
            else if (wasPaid && isNowPaid)
            {
                decimal netPaidAmount = model.ConsultationFee - model.DiscountAmount;

                if (appointment.TreasuryTransaction != null)
                {
                    appointment.TreasuryTransaction.Amount = netPaidAmount;
                    appointment.TreasuryTransaction.Description = $"إيراد كشف المريض: {model.PatientName} (رقم الحجز: {appointment.Id})";
                    appointment.TreasuryTransaction.UserId = currentUserId;
                    appointment.TreasuryTransaction.CreatedAt = egyptCurrentTime;

                    _context.TreasuryTransactions.Update(appointment.TreasuryTransaction);
                }
                else
                {
                    var treasuryTransaction = new TreasuryTransaction
                    {
                        Type = TransactionType.Income,
                        Amount = netPaidAmount,
                        Description = $"إيراد كشف المريض: {model.PatientName} (رقم الحجز: {appointment.Id})",
                        AppointmentId = appointment.Id,
                        UserId = currentUserId,
                        CreatedAt = egyptCurrentTime
                    };
                    await _context.TreasuryTransactions.AddAsync(treasuryTransaction);
                }
                appointment.Status = AppointmentStatus.InProgress;
            }
            else
            {
                appointment.Status = AppointmentStatus.Unpaid;
            }

            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم تحديث بيانات الحجز والخزينة بنجاح", 200, true);
        }
       
       
        public async Task<ApiResponse<AppointmentStatisticsResponseDto>> GetAppointmentsStatisticsAsync(AppointmentStatisticsQueryParameters queryParams)
        {
            var query = _context.Appointments.AsQueryable();

            if (!string.IsNullOrEmpty(queryParams.DoctorId))
            {
                query = query.Where(a => a.DoctorId == queryParams.DoctorId);
            }

            if (!string.IsNullOrEmpty(queryParams.EmployeeId))
            {
                query = query.Where(a => a.EmployeeId == queryParams.EmployeeId);
            }

            if (queryParams.Status.HasValue)
            {
                query = query.Where(a => a.Status == queryParams.Status.Value);
            }

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            DateOnly egyptToday = DateOnly.FromDateTime(egyptNowTime);

            DateOnly? filterFrom = queryParams.FromDate;
            DateOnly? filterTo = queryParams.ToDate;

            if (queryParams.Period.HasValue)
            {
                switch (queryParams.Period.Value)
                {
                    case AppointmentPeriod.Today:
                        filterFrom = egyptToday;
                        filterTo = egyptToday;
                        break;

                    case AppointmentPeriod.ThisMonth:
                        filterFrom = new DateOnly(egyptToday.Year, egyptToday.Month, 1);
                        filterTo = filterFrom.Value.AddMonths(1).AddDays(-1);
                        break;

                    case AppointmentPeriod.ThisYear:
                        filterFrom = new DateOnly(egyptToday.Year, 1, 1);
                        filterTo = new DateOnly(egyptToday.Year, 12, 31);
                        break;

                    case AppointmentPeriod.Custom:
                        break;
                }
            }

            if (filterFrom.HasValue)
            {
                DateTime fromDateTime = filterFrom.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(a => a.CreatedAt >= fromDateTime);
            }

            if (filterTo.HasValue)
            {
                DateTime toDateTime = filterTo.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(a => a.CreatedAt <= toDateTime);
            }

            var stats = new AppointmentStatisticsResponseDto
            {
                TotalAppointments = await query.CountAsync(),
                UnpaidCount = await query.CountAsync(a => a.Status == AppointmentStatus.Unpaid),
                InProgressCount = await query.CountAsync(a => a.Status == AppointmentStatus.InProgress),
                CompletedCount = await query.CountAsync(a => a.Status == AppointmentStatus.Completed),
                CancelledCount = await query.CountAsync(a => a.Status == AppointmentStatus.Cancelled),

                TotalConsultationFees = await query.SumAsync(a => (decimal?)(a.Status != AppointmentStatus.Cancelled && a.Status != AppointmentStatus.Unpaid ? a.ConsultationFee : 0)) ?? 0,
                TotalDoctorEarnings = await query.SumAsync(a => (decimal?)(a.Status != AppointmentStatus.Cancelled && a.Status != AppointmentStatus.Unpaid ? a.DoctorEarnings : 0)) ?? 0,
                TotalCenterEarnings = await query.SumAsync(a => (decimal?)(a.Status != AppointmentStatus.Cancelled && a.Status != AppointmentStatus.Unpaid ? a.CenterEarnings : 0)) ?? 0
            };

            return new ApiResponse<AppointmentStatisticsResponseDto>(stats, "تم جلب إحصائيات الحجوزات بنجاح", 200, true);
        }
    }
}