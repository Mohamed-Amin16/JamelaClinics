using Application.DTOs;
using Application.DTOs.Appointment;
using Application.DTOs.DoctorSchedules;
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
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            if (model.IsPaid && model.PaymentMethod == null)
            {
                return new ApiResponse<bool>("عذراً، يجب تحديد طريقة الدفع طالما أن الحجز مدفوع", 400, false);
            }

            if (!model.IsPaid)
            {
                model.PaymentMethod = null;
            }
            try
            {
                var schedule = await _context.DoctorSchedules
                    .Include(ds => ds.Doctor)
                    .FirstOrDefaultAsync(ds => ds.Id == model.DoctorScheduleId);

                if (schedule == null)
                    return new ApiResponse<bool>("جدول الموعد غير موجود", 404, false);

                if (!schedule.IsActive || !schedule.Doctor.IsActive)
                    return new ApiResponse<bool>("عذراً، الطبيب أو جدول الموعد غير مفعل حالياً", 400, false);

                var doctorClinic = await _context.DoctorClinics
                    .FirstOrDefaultAsync(dc => dc.Id == model.DoctorClinicId && dc.DoctorId == schedule.DoctorId);

                if (doctorClinic == null || !doctorClinic.IsActive)
                    return new ApiResponse<bool>("عيادة الطبيب المحددة غير صالحة، أو غير مرتبطة بهذا الطبيب، أو غير مفعلة", 400, false);

                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.UserId == currentUserId);

                if (employee == null)
                    return new ApiResponse<bool>("المستخدم الحالي ليس موظفاً مسجلاً في النظام", 403, false);

                TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
                DateTime egyptCurrentTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);

                decimal totalMaterialsCost = model.TotalMaterialsCost >= 0 ? model.TotalMaterialsCost : 0m;
                string? materialsDescription = model.MaterialsDescription;

                decimal baseNet = model.ConsultationFee - totalMaterialsCost;

                if (baseNet < 0)
                {
                    return new ApiResponse<bool>("عذراً، تكلفة المواد لا يمكن أن تكون أكبر من إجمالي سعر الكشف", 400, false);
                }

                decimal centerEarnings = baseNet * (doctorClinic.CenterPercentage / 100m);
                decimal baseDoctorEarnings = baseNet * (doctorClinic.DoctorPercentage / 100m);

                if (model.DiscountAmount > baseDoctorEarnings)
                {
                    return new ApiResponse<bool>($"عذراً، قيمة الخصم ({model.DiscountAmount}) أكبر من أرباح الدكتور المستحقة من الكشف. أقصى مسموح للخصم هو: {baseDoctorEarnings:N2} جنيه", 400, false);
                }

                decimal doctorEarnings = baseDoctorEarnings - model.DiscountAmount;
                decimal netAppointmentAmount = baseNet - model.DiscountAmount;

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
                    DoctorScheduleId = model.DoctorScheduleId,
                    DoctorId = schedule.DoctorId,
                    DoctorClinicId = doctorClinic.Id,
                    EmployeeId = employee.UserId,
                    AppointmentDate = schedule.Date,
                    ConsultationFee = model.ConsultationFee,
                    DiscountAmount = model.DiscountAmount,
                    TotalMaterialsCost = totalMaterialsCost,
                    MaterialsDescription = materialsDescription,
                    NetAppointmentAmount = netAppointmentAmount,

                    DoctorPercentage = doctorClinic.DoctorPercentage,
                    CenterPercentage = doctorClinic.CenterPercentage,

                    DoctorEarnings = doctorEarnings,
                    CenterEarnings = centerEarnings,
                    QueueNumber = nextQueueNumber,
                    Status = initialStatus,

                    PaymentMethod = model.IsPaid ? model.PaymentMethod : null,

                    CreatedAt = egyptCurrentTime
                };

                await _context.Appointments.AddAsync(appointment);
                await _context.SaveChangesAsync();

                if (model.IsPaid)
                {
                    decimal treasuryAmount = model.ConsultationFee - model.DiscountAmount;

                    var treasuryTransaction = new TreasuryTransaction
                    {
                        Type = TransactionType.Income,
                        Amount = treasuryAmount,
                        Description = $"إيراد كشف المريض: {model.PatientName} (رقم الحجز: {appointment.Id})",
                        // تم شطب PaymentMethod من هنا لأنها غير موجودة في جدول TreasuryTransaction
                        AppointmentId = appointment.Id,
                        UserId = currentUserId,
                        CreatedAt = egyptCurrentTime
                    };

                    await _context.TreasuryTransactions.AddAsync(treasuryTransaction);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, $"تم إضافة الحجز بنجاح، رقم الدور في الطابور: {nextQueueNumber}", 201, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>($"حدث خطأ أثناء حفظ الحجز: {ex.Message}", 500, false);
            }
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
                .Include(a => a.DoctorClinic)
                    .ThenInclude(dc => dc.Clinic)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(queryParams.DoctorId))
            {
                query = query.Where(a => a.DoctorId == queryParams.DoctorId);
            }

            if (!string.IsNullOrEmpty(queryParams.EmployeeId))
            {
                query = query.Where(a => a.EmployeeId == queryParams.EmployeeId);
            }

            if (queryParams.ClinicId.HasValue)
            {
                query = query.Where(a => a.DoctorClinic.ClinicId == queryParams.ClinicId.Value);
            }

            if (queryParams.Status.HasValue)
            {
                query = query.Where(a => a.Status == queryParams.Status.Value);
            }

            if (queryParams.PaymentMethod.HasValue)
            {
                query = query.Where(a => a.PaymentMethod == queryParams.PaymentMethod.Value);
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

                    QueueNumber = a.QueueNumber,
                    AppointmentDate = a.AppointmentDate,
                    CreatedAt = a.CreatedAt,
                    DoctorScheduleId = a.DoctorScheduleId,
                    DoctorName = a.Doctor.User != null ? a.Doctor.User.FullName : "غير متوفر",

                    ClinicName = a.DoctorClinic.Clinic != null ? a.DoctorClinic.Clinic.Name : "غير متوفر",

                    EmployeeName = a.Employee.User != null ? a.Employee.User.FullName : "غير متوفر",
                    CancelledByEmployeeName = a.CancelledByEmployee != null && a.CancelledByEmployee.User != null
                        ? a.CancelledByEmployee.User.FullName
                        : "",
                    Status = a.Status,

                    // إضافة طريقة الدفع للـ Response DTO
                    PaymentMethod = a.PaymentMethod,
                    PaymentMethodText = a.PaymentMethod == PaymentMethod.Cash ? "نقدي (كاش)" :
                                        a.PaymentMethod == PaymentMethod.VodafoneCash ? "فودافون كاش" :
                                        a.PaymentMethod == PaymentMethod.InstaPay ? "إنستا باي" : "غير محدد",

                    ConsultationFee = a.ConsultationFee,
                    DiscountAmount = a.DiscountAmount,
                    TotalMaterialsCost = a.TotalMaterialsCost,
                    MaterialsDescription = a.MaterialsDescription,
                    NetAppointmentAmount = a.NetAppointmentAmount,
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
                .Include(a => a.DoctorClinic)
                    .ThenInclude(dc => dc.Clinic)
                .Where(a => a.Status != AppointmentStatus.Cancelled)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(queryParams.DoctorId))
            {
                query = query.Where(a => a.DoctorId == queryParams.DoctorId);
            }

            if (!string.IsNullOrEmpty(queryParams.EmployeeId))
            {
                query = query.Where(a => a.EmployeeId == queryParams.EmployeeId);
            }

            if (queryParams.ClinicId.HasValue)
            {
                query = query.Where(a => a.DoctorClinic.ClinicId == queryParams.ClinicId.Value);
            }

            if (queryParams.Status.HasValue)
            {
                query = query.Where(a => a.Status == queryParams.Status.Value);
            }

            if (queryParams.PaymentMethod.HasValue)
            {
                query = query.Where(a => a.PaymentMethod == queryParams.PaymentMethod.Value);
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

                    ClinicServiceName = a.DoctorClinic.Clinic != null ? a.DoctorClinic.Clinic.Name : "غير متوفر",

                    QueueNumber = a.QueueNumber,
                    AppointmentDate = a.AppointmentDate.ToString("yyyy-MM-dd"),
                    DoctorName = a.Doctor.User != null ? a.Doctor.User.FullName : "غير متوفر",
                    EmployeeName = a.Employee.User != null ? a.Employee.User.FullName : "غير متوفر",

                    StatusText = a.Status == AppointmentStatus.Unpaid ? "غير مدفوع" :
                                 a.Status == AppointmentStatus.InProgress ? "مدفوع (قيد التنفيذ)" :
                                 a.Status == AppointmentStatus.Completed ? "مكتمل" : a.Status.ToString(),

                    PaymentMethodText = a.PaymentMethod == PaymentMethod.Cash ? "نقدي (كاش)" :
                                        a.PaymentMethod == PaymentMethod.VodafoneCash ? "فودافون كاش" :
                                        a.PaymentMethod == PaymentMethod.InstaPay ? "إنستا باي" : "غير محدد",

                    a.ConsultationFee,
                    a.DiscountAmount,
                    NetFee = a.ConsultationFee - a.DiscountAmount,
                    a.TotalMaterialsCost,
                    a.NetAppointmentAmount,
                    a.DoctorPercentage,
                    a.DoctorEarnings,
                    a.CenterPercentage,
                    a.CenterEarnings,
                    CreatedAt = a.CreatedAt.ToString("yyyy-MM-dd hh:mm tt")
                })
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Appointments Report");

            worksheet.RightToLeft = true;

            worksheet.Cell(1, 1).Value = "م";
            worksheet.Cell(1, 2).Value = "اسم المريض";
            worksheet.Cell(1, 3).Value = "رقم الهاتف";
            worksheet.Cell(1, 4).Value = "عنوان المريض";
            worksheet.Cell(1, 5).Value = "العيادة / الخدمة";
            worksheet.Cell(1, 6).Value = "رقم الدور";
            worksheet.Cell(1, 7).Value = "تاريخ الحجز";
            worksheet.Cell(1, 8).Value = "الطبيب";
            worksheet.Cell(1, 9).Value = "الموظف المسئول";
            worksheet.Cell(1, 10).Value = "حالة الحجز";
            worksheet.Cell(1, 11).Value = "طريقة الدفع";
            worksheet.Cell(1, 12).Value = "سعر الكشف";
            worksheet.Cell(1, 13).Value = "قيمة الخصم";
            worksheet.Cell(1, 14).Value = "صافي الكشف";
            worksheet.Cell(1, 15).Value = "تكلفة الأدوات";
            worksheet.Cell(1, 16).Value = "الإجمالي المحصل";
            worksheet.Cell(1, 17).Value = "نسبة الطبيب %";
            worksheet.Cell(1, 18).Value = "أرباح الطبيب";
            worksheet.Cell(1, 19).Value = "نسبة العيادة %";
            worksheet.Cell(1, 20).Value = "أرباح العيادة";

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
                worksheet.Cell(rowIdx, 5).Value = item.ClinicServiceName;
                worksheet.Cell(rowIdx, 6).Value = item.QueueNumber;
                worksheet.Cell(rowIdx, 7).Value = item.AppointmentDate;
                worksheet.Cell(rowIdx, 8).Value = item.DoctorName;
                worksheet.Cell(rowIdx, 9).Value = item.EmployeeName;
                worksheet.Cell(rowIdx, 10).Value = item.StatusText;
                worksheet.Cell(rowIdx, 11).Value = item.PaymentMethodText; 
                worksheet.Cell(rowIdx, 12).Value = item.ConsultationFee;
                worksheet.Cell(rowIdx, 13).Value = item.DiscountAmount;
                worksheet.Cell(rowIdx, 14).Value = item.NetFee;
                worksheet.Cell(rowIdx, 15).Value = item.TotalMaterialsCost;
                worksheet.Cell(rowIdx, 16).Value = item.NetAppointmentAmount;
                worksheet.Cell(rowIdx, 17).Value = item.DoctorPercentage;
                worksheet.Cell(rowIdx, 18).Value = item.DoctorEarnings;
                worksheet.Cell(rowIdx, 19).Value = item.CenterPercentage;
                worksheet.Cell(rowIdx, 20).Value = item.CenterEarnings;
                rowIdx++;
            }

            if (rowIdx > 2)
            {
                var dataRange = worksheet.Range(1, 1, rowIdx - 1, 20);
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
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var appointment = await _context.Appointments
                  .Include(a => a.TreasuryTransaction)
                  .Include(a => a.DoctorWalletTransaction) 
                  .FirstOrDefaultAsync(a => a.Id == appointmentId);

                if (appointment == null)
                    return new ApiResponse<bool>("الحجز غير موجود", 404, false);

                if (appointment.Status == AppointmentStatus.Cancelled)
                    return new ApiResponse<bool>("هذا الحجز ملغي بالفعل", 400, false);

                if (appointment.Status == AppointmentStatus.Completed)
                    return new ApiResponse<bool>("عذراً، لا يمكن إلغاء حجز تم إتمامه بالفعل", 400, false);

                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.UserId == currentUserId);

                if (employee == null)
                    return new ApiResponse<bool>("المستخدم الحالي ليس موظفاً مسجلاً في النظام", 403, false);

                if (appointment.TreasuryTransaction != null)
                {
                    _context.TreasuryTransactions.Remove(appointment.TreasuryTransaction);
                }

                if (appointment.DoctorWalletTransaction != null)
                {
                    _context.DoctorWalletTransactions.Remove(appointment.DoctorWalletTransaction);
                }

                appointment.Status = AppointmentStatus.Cancelled;
                appointment.CancelledByEmployeeId = employee.UserId;

                _context.Appointments.Update(appointment);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تم إلغاء الحجز بنجاح", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return new ApiResponse<bool>($"حدث خطأ أثناء إلغاء الحجز: {ex.Message}", 500, false);
            }
        }
        public async Task<ApiResponse<bool>> HardDeleteAppointmentAsync(int appointmentId, string currentUserId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var appointment = await _context.Appointments
                    .Include(a => a.TreasuryTransaction)
                    .Include(a => a.DoctorWalletTransaction)
                    .Include(a => a.SpecialOfferBooking)
                    .FirstOrDefaultAsync(a => a.Id == appointmentId);

                if (appointment == null)
                    return new ApiResponse<bool>("الحجز غير موجود", 404, false);


                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.UserId == currentUserId);

                if (employee == null)
                    return new ApiResponse<bool>("المستخدم الحالي ليس موظفاً مسجلاً في النظام", 403, false);

                if (appointment.TreasuryTransaction != null)
                {
                    _context.TreasuryTransactions.Remove(appointment.TreasuryTransaction);
                }

                if (appointment.DoctorWalletTransaction != null)
                {
                    _context.DoctorWalletTransactions.Remove(appointment.DoctorWalletTransaction);
                }

                if (appointment.SpecialOfferBooking != null)
                {
                    appointment.SpecialOfferBooking.AppointmentId = null;
                    appointment.SpecialOfferBooking.IsRedeemed = false;
                }

                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تم حذف الحجز نهائياً وإعادة تفعيل العرض الخاص بنجاح", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>($"حدث خطأ أثناء حذف الحجز: {ex.Message}", 500, false);
            }
        }
        public async Task<ApiResponse<bool>> MarkAppointmentAsPaidAsync(int appointmentId, PaymentMethod paymentMethod, string currentUserId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var appointment = await _context.Appointments
                         .Include(a => a.TreasuryTransaction)
                         .Include(a => a.DoctorWalletTransaction)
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

                decimal netPaidAmount = appointment.ConsultationFee - appointment.DiscountAmount;

                if (appointment.TreasuryTransaction == null)
                {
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
                    appointment.TreasuryTransaction.Type = TransactionType.Income;
                    appointment.TreasuryTransaction.Amount = netPaidAmount;
                    appointment.TreasuryTransaction.Description = $"إيراد كشف المريض: {appointment.PatientName} (رقم الحجز: {appointment.Id})";
                    appointment.TreasuryTransaction.UserId = currentUserId;
                    appointment.TreasuryTransaction.CreatedAt = egyptCurrentTime;

                    _context.TreasuryTransactions.Update(appointment.TreasuryTransaction);
                }

                appointment.Status = AppointmentStatus.InProgress;

                appointment.PaymentMethod = paymentMethod;

                _context.Appointments.Update(appointment);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تم تحديث حالة الحجز إلى مدفوع وتسجيل طريقة الدفع بنجاح", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return new ApiResponse<bool>($"حدث خطأ أثناء تحديث حالة الدفع: {ex.Message}", 500, false);
            }
        }
        public async Task<ApiResponse<bool>> CompleteAppointmentAsync(int appointmentId, string currentUserId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var appointment = await _context.Appointments
                    .FirstOrDefaultAsync(a => a.Id == appointmentId);

                if (appointment == null)
                    return new ApiResponse<bool>("الحجز غير موجود", 404, false);

                if (appointment.Status == AppointmentStatus.Cancelled)
                    return new ApiResponse<bool>("لا يمكن إتمام حجز ملغي", 400, false);

                if (appointment.Status == AppointmentStatus.Completed)
                    return new ApiResponse<bool>("هذا الحجز مكتمل بالفعل", 400, false);

                if (appointment.Status == AppointmentStatus.Unpaid)
                    return new ApiResponse<bool>("عذراً، لا يمكن إتمام الحجز وتحويل المستحقات لمحفظة الطبيب إلا بعد سداد قيمته المالية أولاً", 400, false);

                bool walletTransactionExists = await _context.DoctorWalletTransactions
                    .AnyAsync(w => w.AppointmentId == appointmentId);

                if (walletTransactionExists)
                    return new ApiResponse<bool>("تم تحويل مستحقات هذا الحجز لمحفظة الطبيب مسبقاً", 400, false);

                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.UserId == currentUserId);

                bool isAuthorized = (employee != null) || (appointment.DoctorId == currentUserId);

                if (!isAuthorized)
                    return new ApiResponse<bool>("ليس لديك صلاحية لإتمام هذا الحجز", 403, false);

                appointment.Status = AppointmentStatus.Completed;

                TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
                DateTime egyptNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);

                var doctorWalletDeposit = new DoctorWalletTransaction
                {
                    DoctorId = appointment.DoctorId,
                    Type = WalletTransactionType.Deposit,
                    Amount = appointment.DoctorEarnings,
                    AppointmentId = appointment.Id,
                    EmployeeId = appointment.EmployeeId, 
                    Description = $"إيداع أرباح الكشف حجز رقم #{appointment.Id}",
                    CreatedAt = egyptNow
                };

                await _context.DoctorWalletTransactions.AddAsync(doctorWalletDeposit);
                _context.Appointments.Update(appointment);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تم إتمام الحجز وتحويل المستحقات لمحفظة الطبيب بنجاح", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return new ApiResponse<bool>($"خطأ قاعدة البيانات: {errorMessage}", 500, false);
            }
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
                .Include(a => a.DoctorClinic)
                    .ThenInclude(dc => dc.Clinic)
                .Where(a => a.DoctorScheduleId == scheduleId)
                .AsNoTracking()
                .Select(a => new AppointmentResponseDto
                {
                    Id = a.Id,
                    PatientName = a.PatientName,
                    PatientPhoneNumber = a.PatientPhoneNumber,
                    PatientAddress = a.PatientAddress ?? "",

                    QueueNumber = a.QueueNumber,
                    AppointmentDate = a.AppointmentDate,
                    CreatedAt = a.CreatedAt,
                    DoctorScheduleId = a.DoctorScheduleId,
                    DoctorName = a.Doctor.User != null ? a.Doctor.User.FullName : "غير متوفر",

                    ClinicName = a.DoctorClinic.Clinic != null ? a.DoctorClinic.Clinic.Name : "غير متوفر",

                    EmployeeName = a.Employee.User != null ? a.Employee.User.FullName : "غير متوفر",
                    CancelledByEmployeeName = a.CancelledByEmployee != null && a.CancelledByEmployee.User != null
                        ? a.CancelledByEmployee.User.FullName
                        : "",
                    Status = a.Status,

                    PaymentMethod = a.PaymentMethod,
                    PaymentMethodText = a.PaymentMethod == PaymentMethod.Cash ? "نقدي (كاش)" :
                                   a.PaymentMethod == PaymentMethod.VodafoneCash ? "فودافون كاش" :
                                   a.PaymentMethod == PaymentMethod.InstaPay ? "إنستا باي" : "غير محدد",
                 
                    ConsultationFee = a.ConsultationFee,
                    DiscountAmount = a.DiscountAmount,
                    TotalMaterialsCost = a.TotalMaterialsCost,
                    MaterialsDescription = a.MaterialsDescription,
                    NetAppointmentAmount = a.NetAppointmentAmount,
                    DoctorPercentage = a.DoctorPercentage,
                    CenterPercentage = a.CenterPercentage,
                    DoctorEarnings = a.DoctorEarnings,
                    CenterEarnings = a.CenterEarnings,
                })
                .ToListAsync();

            return new ApiResponse<List<AppointmentResponseDto>>(appointments, "تم جلب حجوزات الجدول بنجاح", 200, true);
        }
        //************************================= عايزة تتراجع كويس====================
        public async Task<ApiResponse<bool>> UpdateAppointmentAsync(UpdateAppointmentDto model, string currentUserId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var appointment = await _context.Appointments
                    .Include(a => a.DoctorSchedule)
                        .ThenInclude(ds => ds.Doctor)
                    .Include(a => a.DoctorClinic)
                    .Include(a => a.TreasuryTransaction)
                    .FirstOrDefaultAsync(a => a.Id == model.Id);

                if (appointment == null)
                    return new ApiResponse<bool>("الحجز غير موجود", 404, false);

                if (appointment.Status == AppointmentStatus.Completed || appointment.Status == AppointmentStatus.Cancelled)
                    return new ApiResponse<bool>("عذراً، لا يمكن تعديل هذا الحجز لأنه مكتمل أو ملغي بالفعل", 400, false);

                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.UserId == currentUserId);

                if (employee == null)
                    return new ApiResponse<bool>("المستخدم الحالي ليس موظفاً مسجلاً في النظام", 403, false);

                decimal totalMaterialsCost = appointment.TotalMaterialsCost;

                if (model.ConsultationFee < totalMaterialsCost)
                {
                    return new ApiResponse<bool>("عذراً، إجمالي سعر الكشف الجديد أقل من تكلفة الأدوات المسجلة في هذا الحجز", 400, false);
                }

                decimal doctorPercentage = appointment.DoctorPercentage;
                decimal centerPercentage = appointment.CenterPercentage;
                int doctorClinicId = appointment.DoctorClinicId;

                // لو العيادة اتغيرت
                if (model.DoctorClinicId != 0 && model.DoctorClinicId != appointment.DoctorClinicId)
                {
                    var newDoctorClinic = await _context.DoctorClinics
                        .FirstOrDefaultAsync(dc => dc.Id == model.DoctorClinicId && dc.IsActive);

                    if (newDoctorClinic == null)
                        return new ApiResponse<bool>("عيادة الطبيب المحددة غير صالحة أو غير مفعلة", 400, false);

                    doctorClinicId = newDoctorClinic.Id;
                    doctorPercentage = newDoctorClinic.DoctorPercentage;
                    centerPercentage = newDoctorClinic.CenterPercentage;

                    appointment.DoctorClinicId = doctorClinicId;
                    appointment.DoctorPercentage = doctorPercentage;
                    appointment.CenterPercentage = centerPercentage;
                }

                // لو جدول الموعد اتغير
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
                        .CountAsync(a => a.DoctorScheduleId == model.DoctorScheduleId && a.Id != appointment.Id);

                    int nextQueueNumber = existingAppointmentsCount + 1;

                    appointment.DoctorScheduleId = model.DoctorScheduleId;
                    appointment.DoctorId = newSchedule.DoctorId;
                    appointment.AppointmentDate = newSchedule.Date;
                    appointment.QueueNumber = nextQueueNumber;
                }

                decimal baseNet = model.ConsultationFee - totalMaterialsCost;

                decimal centerEarnings = baseNet * (centerPercentage / 100m);

                decimal baseDoctorEarnings = baseNet * (doctorPercentage / 100m);

                if (model.DiscountAmount > baseDoctorEarnings)
                {
                    return new ApiResponse<bool>($"عذراً، قيمة الخصم ({model.DiscountAmount}) أكبر من أرباح الدكتور المستحقة. أقصى مسموح للخصم هو: {baseDoctorEarnings:N2} جنيه", 400, false);
                }

                decimal doctorEarnings = baseDoctorEarnings - model.DiscountAmount;
                decimal netAppointmentAmount = baseNet - model.DiscountAmount;

                TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
                DateTime egyptCurrentTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);

                appointment.PatientName = model.PatientName;
                appointment.PatientPhoneNumber = model.PatientPhoneNumber;
                appointment.PatientAddress = model.PatientAddress;

                appointment.ConsultationFee = model.ConsultationFee;
                appointment.DiscountAmount = model.DiscountAmount;
                appointment.NetAppointmentAmount = netAppointmentAmount;
                appointment.DoctorEarnings = doctorEarnings;
                appointment.CenterEarnings = centerEarnings;

                appointment.EmployeeId = employee.UserId;
                appointment.CreatedAt = egyptCurrentTime;
                appointment.CancelledByEmployeeId = null;

                bool isPaid = appointment.Status != AppointmentStatus.Unpaid;
                var existingIncomeTransaction = appointment.TreasuryTransaction;

                if (isPaid)
                {
                    appointment.PaymentMethod = model.PaymentMethod;
                    decimal treasuryAmount = model.ConsultationFee - model.DiscountAmount;

                    if (existingIncomeTransaction != null)
                    {
                        existingIncomeTransaction.Amount = treasuryAmount;
                        existingIncomeTransaction.Description = $"إيراد كشف المريض: {model.PatientName} (رقم الحجز: {appointment.Id})";
                        existingIncomeTransaction.UserId = currentUserId;
                        existingIncomeTransaction.CreatedAt = egyptCurrentTime;

                        _context.TreasuryTransactions.Update(existingIncomeTransaction);
                    }
                    else
                    {
                        var treasuryTransaction = new TreasuryTransaction
                        {
                            Type = TransactionType.Income,
                            Amount = treasuryAmount,
                            Description = $"إيراد كشف المريض: {model.PatientName} (رقم الحجز: {appointment.Id})",
                            AppointmentId = appointment.Id,
                            UserId = currentUserId,
                            CreatedAt = egyptCurrentTime
                        };
                        await _context.TreasuryTransactions.AddAsync(treasuryTransaction);
                    }
                }
                else
                {
                    appointment.PaymentMethod = null;
                    if (existingIncomeTransaction != null)
                    {
                        _context.TreasuryTransactions.Remove(existingIncomeTransaction);
                    }
                }

                _context.Appointments.Update(appointment);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تم تحديث بيانات الحجز والماليات بنجاح", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>($"حدث خطأ أثناء تحديث الحجز: {ex.Message}", 500, false);
            }
        }
        ///=====================================
        public async Task<ApiResponse<AppointmentStatisticsResponseDto>> GetAppointmentsStatisticsAsync(AppointmentStatisticsQueryParameters queryParams)
        {
            var query = _context.Appointments
                .AsNoTracking() 
                .AsQueryable();

            if (!string.IsNullOrEmpty(queryParams.DoctorId))
            {
                query = query.Where(a => a.DoctorId == queryParams.DoctorId);
            }

            if (!string.IsNullOrEmpty(queryParams.EmployeeId))
            {
                query = query.Where(a => a.EmployeeId == queryParams.EmployeeId);
            }

            if (queryParams.ClinicId.HasValue)
            {
                query = query.Where(a => a.DoctorClinicId == queryParams.ClinicId.Value);
            }

            if (queryParams.Status.HasValue)
            {
                query = query.Where(a => a.Status == queryParams.Status.Value);
            }
            if (queryParams.PaymentMethod.HasValue)
            {
                query = query.Where(a => a.PaymentMethod == queryParams.PaymentMethod.Value);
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

            var activeAppointmentsQuery = query.Where(a => a.Status != AppointmentStatus.Cancelled && a.Status != AppointmentStatus.Unpaid);

            var stats = new AppointmentStatisticsResponseDto
            {
                TotalAppointments = await query.CountAsync(),
                UnpaidCount = await query.CountAsync(a => a.Status == AppointmentStatus.Unpaid),
                InProgressCount = await query.CountAsync(a => a.Status == AppointmentStatus.InProgress),
                CompletedCount = await query.CountAsync(a => a.Status == AppointmentStatus.Completed),
                CancelledCount = await query.CountAsync(a => a.Status == AppointmentStatus.Cancelled),

                TotalNetConsultationFees = await activeAppointmentsQuery
                    .SumAsync(a => (decimal?)(a.ConsultationFee - a.DiscountAmount)) ?? 0,

                TotalMaterialsCost = await activeAppointmentsQuery
                    .SumAsync(a => (decimal?)a.TotalMaterialsCost) ?? 0,

                TotalDoctorEarnings = await activeAppointmentsQuery
                    .SumAsync(a => (decimal?)a.DoctorEarnings) ?? 0,
                TotalCenterEarnings = await activeAppointmentsQuery
                    .SumAsync(a => (decimal?)a.CenterEarnings) ?? 0
            };

            return new ApiResponse<AppointmentStatisticsResponseDto>(stats, "تم جلب إحصائيات الحجوزات بنجاح", 200, true);
        }

        public async Task<ApiResponse<AppointmentDetailsWithMaterialsDto>> GetAppointmentDetailsWithMaterialsAsync(int appointmentId)
        {
            var appointment = await _context.Appointments
                .Include(a => a.DoctorClinic)
                    .ThenInclude(dc => dc.Clinic)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null)
                return new ApiResponse<AppointmentDetailsWithMaterialsDto>(null, "الموعد غير موجود", 404, false);

            var resultDto = new AppointmentDetailsWithMaterialsDto
            {
                Id = appointment.Id,
                PatientName = appointment.PatientName,
                PatientPhoneNumber = appointment.PatientPhoneNumber,
                PatientAddress = appointment.PatientAddress ?? "",

                QueueNumber = appointment.QueueNumber,
                AppointmentDate = appointment.AppointmentDate.ToString("yyyy-MM-dd"),
                Status = appointment.Status.ToString(),

                ClinicName = appointment.DoctorClinic?.Clinic?.Name ?? "غير متوفر",

                PaymentMethod = appointment.PaymentMethod,

                ConsultationFee = appointment.ConsultationFee,
                DiscountAmount = appointment.DiscountAmount,
                FinalPaidAmount = appointment.ConsultationFee - appointment.DiscountAmount,
                TotalMaterialsCost = appointment.TotalMaterialsCost,
                MaterialsDescription = appointment.MaterialsDescription,
                NetAppointmentAmount = appointment.NetAppointmentAmount,
                DoctorPercentage = appointment.DoctorPercentage,
                CenterPercentage = appointment.CenterPercentage,
                DoctorEarnings = appointment.DoctorEarnings,
                CenterEarnings = appointment.CenterEarnings,

            };

            return new ApiResponse<AppointmentDetailsWithMaterialsDto>(resultDto, "تم جلب تفاصيل الحجز والأدوات بنجاح", 200, true);
        }

        public async Task<ApiResponse<List<AppointmentSummaryResponseDto>>> GetMyTodayAppointmentsSummaryAsync(string userId)
        {
            var doctor = await _context.Doctors
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (doctor == null)
                return new ApiResponse<List<AppointmentSummaryResponseDto>>(null, "حساب الطبيب غير موجود", 404, false);

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            DateOnly egyptToday = DateOnly.FromDateTime(egyptNowTime);

            var appointments = await _context.Appointments
                .Include(a => a.DoctorClinic)
                    .ThenInclude(dc => dc.Clinic)
                .Where(a => a.DoctorId == doctor.UserId && a.AppointmentDate == egyptToday)
                .AsNoTracking()
                .Select(a => new AppointmentSummaryResponseDto
                {
                    Id = a.Id,
                    PatientName = a.PatientName,
                    PaymentMethod = a.PaymentMethod,
                    ClinicName = a.DoctorClinic.Clinic != null ? a.DoctorClinic.Clinic.Name : "غير متوفر",
                    QueueNumber = a.QueueNumber,
                    Status = a.Status,
                    AppointmentDate = a.AppointmentDate
                })
                .OrderBy(a => a.QueueNumber)
                .ToListAsync();

            return new ApiResponse<List<AppointmentSummaryResponseDto>>(appointments, "تم جلب حجوزات اليوم بنجاح", 200, true);
        }

        public async Task<ApiResponse<bool>> UpdateAppointmentMaterialsAsync(UpdateAppointmentMaterialsDto model)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var appointment = await _context.Appointments
                    .FirstOrDefaultAsync(a => a.Id == model.AppointmentId);

                if (appointment == null)
                    return new ApiResponse<bool>("الحجز غير موجود", 404, false);

                if (appointment.Status == AppointmentStatus.Completed || appointment.Status == AppointmentStatus.Cancelled)
                    return new ApiResponse<bool>("عذراً، لا يمكن تعديل أدوات هذا الحجز لأنه مكتمل أو ملغي بالفعل", 400, false);

                if (appointment.ConsultationFee < model.TotalMaterialsCost)
                {
                    return new ApiResponse<bool>("عذراً، إجمالي سعر الكشف أقل من تكلفة الأدوات الجديدة", 400, false);
                }

                appointment.TotalMaterialsCost = model.TotalMaterialsCost;
                appointment.MaterialsDescription = model.MaterialsDescription;

                decimal baseNet = appointment.ConsultationFee - appointment.TotalMaterialsCost;

                appointment.CenterEarnings = baseNet * (appointment.CenterPercentage / 100m);

                decimal baseDoctorEarnings = baseNet * (appointment.DoctorPercentage / 100m);
                if (appointment.DiscountAmount > baseDoctorEarnings)
                {
                    return new ApiResponse<bool>($"عذراً، قيمة الخصم الحالية أكبر من أرباح الدكتور الجديدة بعد حساب تكلفة الأدوات", 400, false);
                }

                appointment.DoctorEarnings = baseDoctorEarnings - appointment.DiscountAmount;
                appointment.NetAppointmentAmount = baseNet - appointment.DiscountAmount;

                _context.Appointments.Update(appointment);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تم تحديث أدوات وتكلفة الحجز بنجاح", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>($"حدث خطأ أثناء تحديث أدوات الحجز: {ex.Message}", 500, false);
            }
        }
        public async Task<ApiResponse<bool>> ClearAppointmentMaterialsAsync(int appointmentId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var appointment = await _context.Appointments
                    .FirstOrDefaultAsync(a => a.Id == appointmentId);

                if (appointment == null)
                    return new ApiResponse<bool>("الحجز غير موجود", 404, false);

                if (appointment.Status == AppointmentStatus.Completed || appointment.Status == AppointmentStatus.Cancelled)
                    return new ApiResponse<bool>("عذراً، لا يمكن تعديل أدوات هذا الحجز لأنه مكتمل أو ملغي بالفعل", 400, false);

                appointment.TotalMaterialsCost = 0m;
                appointment.MaterialsDescription = null;

                decimal baseNet = appointment.ConsultationFee;

                appointment.CenterEarnings = baseNet * (appointment.CenterPercentage / 100m);

                decimal baseDoctorEarnings = baseNet * (appointment.DoctorPercentage / 100m);

                if (appointment.DiscountAmount > baseDoctorEarnings)
                {
                    return new ApiResponse<bool>($"عذراً، قيمة الخصم أكبر من أرباح الدكتور المستحقة بعد تصفير الماتريال", 400, false);
                }

                appointment.DoctorEarnings = baseDoctorEarnings - appointment.DiscountAmount;
                appointment.NetAppointmentAmount = baseNet - appointment.DiscountAmount;

                _context.Appointments.Update(appointment);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تم إزالة وتصفير أدوات الحجز بنجاح", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>($"حدث خطأ أثناء إزالة أدوات الحجز: {ex.Message}", 500, false);
            }
        }
    }
}