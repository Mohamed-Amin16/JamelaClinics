using Application.DTOs.SpecialOfferBooking;
using Application.Interface;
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
    public class SpecialOfferBookingService : ISpecialOfferBookingService
    {
        private readonly ApplicationDbContext _context;

        public SpecialOfferBookingService(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<ApiResponse<SpecialOfferBookingResponseDto>> CreateBookingAsync(CreateSpecialOfferBookingDto dto, string employeeId)
        {
            try
            {
                var offer = await _context.SpecialOffers.FindAsync(dto.SpecialOfferId);
                if (offer == null)
                    return new ApiResponse<SpecialOfferBookingResponseDto>("العرض المطلوب غير موجود.", 404, false);

                var employee = await _context.Employees
                    .Include(e => e.User)
                    .FirstOrDefaultAsync(e => e.UserId == employeeId);

                if (employee == null)
                    return new ApiResponse<SpecialOfferBookingResponseDto>("الموظف المسؤول غير مسجل في النظام.", 404, false);

                var cairoTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
                var cairoTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, cairoTimeZone);

                var booking = new SpecialOfferBooking
                {
                    PatientName = dto.PatientName,
                    PatientPhoneNumber = dto.PatientPhoneNumber,
                    PatientAddress = dto.PatientAddress,
                    SpecialOfferId = dto.SpecialOfferId,
                    PaidAmount = offer.OfferPrice,

                    PaymentMethod = dto.PaymentMethod,

                    EmployeeId = employeeId,
                    IsRedeemed = false,
                    CreatedAt = cairoTime
                };

                await _context.SpecialOfferBookings.AddAsync(booking);
                await _context.SaveChangesAsync();

                var responseDto = new SpecialOfferBookingResponseDto
                {
                    Id = booking.Id,
                    PatientName = booking.PatientName,
                    PatientPhoneNumber = booking.PatientPhoneNumber,
                    PatientAddress = booking.PatientAddress,
                    SpecialOfferId = offer.Id,
                    SpecialOfferTitle = offer.Title,
                    PaidAmount = booking.PaidAmount,

                    PaymentMethod = booking.PaymentMethod,

                    IsRedeemed = booking.IsRedeemed,
                    EmployeeId = employee.UserId,
                    EmployeeName = employee.User?.FullName ?? "غير معروف",
                    AppointmentId = booking.AppointmentId,
                    CreatedAt = booking.CreatedAt
                };

                return new ApiResponse<SpecialOfferBookingResponseDto>(responseDto, "تم تسجيل حجز العرض بنجاح.", 200, true);
            }
            catch (Exception ex)
            {
                var detailedError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return new ApiResponse<SpecialOfferBookingResponseDto>(null!, $"Database Error: {detailedError}", 500, false);
            }
        }

        public async Task<ApiResponse<SpecialOfferBookingResponseDto>> UpdateBookingAsync(UpdateSpecialOfferBookingDto dto, string employeeId)
        {
            var booking = await _context.SpecialOfferBookings
                .Include(b => b.SpecialOffer)
                .Include(b => b.Employee)
                    .ThenInclude(e => e.User)
                .FirstOrDefaultAsync(b => b.Id == dto.Id);

            if (booking == null)
                return new ApiResponse<SpecialOfferBookingResponseDto>("حجز العرض غير موجود.", 404, false);

            if (booking.IsRedeemed)
                return new ApiResponse<SpecialOfferBookingResponseDto>("لا يمكن تعديل هذا الحجز لأنه تم استخدامه بالفعل.", 400, false);

            var employee = await _context.Employees
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.UserId == employeeId);

            if (employee == null)
                return new ApiResponse<SpecialOfferBookingResponseDto>("الموظف المسؤول غير مسجل في النظام.", 404, false);

            var offer = await _context.SpecialOffers.FindAsync(dto.SpecialOfferId);
            if (offer == null)
                return new ApiResponse<SpecialOfferBookingResponseDto>("العرض المطلوب غير موجود.", 404, false);

            booking.PatientName = dto.PatientName;
            booking.PatientPhoneNumber = dto.PatientPhoneNumber;
            booking.PatientAddress = dto.PatientAddress;
            booking.SpecialOfferId = dto.SpecialOfferId;
            booking.PaidAmount = offer.OfferPrice;

            booking.PaymentMethod = dto.PaymentMethod;

            booking.EmployeeId = employeeId;

            _context.SpecialOfferBookings.Update(booking);
            await _context.SaveChangesAsync();

            var responseDto = new SpecialOfferBookingResponseDto
            {
                Id = booking.Id,
                PatientName = booking.PatientName,
                PatientPhoneNumber = booking.PatientPhoneNumber,
                PatientAddress = booking.PatientAddress,
                SpecialOfferId = offer.Id,
                SpecialOfferTitle = offer.Title,
                PaidAmount = booking.PaidAmount,

                PaymentMethod = booking.PaymentMethod,

                IsRedeemed = booking.IsRedeemed,
                EmployeeId = employee.UserId,
                EmployeeName = employee.User?.FullName ?? "غير معروف",
                AppointmentId = booking.AppointmentId,
                CreatedAt = booking.CreatedAt
            };

            return new ApiResponse<SpecialOfferBookingResponseDto>(responseDto, "تم تحديث حجز العرض بنجاح.", 200, true);
        }
        public async Task<ApiResponse<bool>> DeleteBookingAsync(int id)
        {
            var booking = await _context.SpecialOfferBookings.FindAsync(id);
            if (booking == null)
                return new ApiResponse<bool>("حجز العرض غير موجود.", 404, false);

            if (booking.IsRedeemed)
            {
                return new ApiResponse<bool>("لا يمكن حذف هذا الحجز لأنه تم استخدامه بالفعل.", 400, false);
            }

            _context.SpecialOfferBookings.Remove(booking);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم حذف حجز العرض بنجاح.", 200, true);
        }

        public async Task<ApiResponse<IEnumerable<SpecialOfferBookingResponseDto>>> GetAllBookingsAsync()
        {
            var bookings = await _context.SpecialOfferBookings
                .Include(b => b.SpecialOffer)
                .Include(b => b.Employee)
                    .ThenInclude(e => e.User)
                .Select(b => new SpecialOfferBookingResponseDto
                {
                    Id = b.Id,
                    PatientName = b.PatientName,
                    PatientPhoneNumber = b.PatientPhoneNumber,
                    PatientAddress = b.PatientAddress,
                    SpecialOfferId = b.SpecialOfferId,
                    SpecialOfferTitle = b.SpecialOffer != null ? b.SpecialOffer.Title : string.Empty,
                    PaidAmount = b.PaidAmount,
                    PaymentMethod = b.PaymentMethod,
                    IsRedeemed = b.IsRedeemed,
                    EmployeeId = b.EmployeeId,
                    EmployeeName = b.Employee != null && b.Employee.User != null ? b.Employee.User.FullName : "غير معروف",
                    AppointmentId = b.AppointmentId,
                    CreatedAt = b.CreatedAt
                })
                .ToListAsync();

            return new ApiResponse<IEnumerable<SpecialOfferBookingResponseDto>>(bookings, "تم جلب جميع حجوزات العروض بنجاح.", 200, true);
        }


        public async Task<ApiResponse<bool>> CreateAppointmentFromSpecialOfferAsync(CreateAppointmentFromOfferDto dto, string userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (string.IsNullOrEmpty(userId))
                    return new ApiResponse<bool>("معرف المستخدم (User) غير موجود.", 400, false);

                var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
                if (!userExists)
                    return new ApiResponse<bool>("المستخدم الحالي غير مسجل في النظام.", 404, false);

                var booking = await _context.SpecialOfferBookings
                    .Include(b => b.SpecialOffer)
                    .FirstOrDefaultAsync(b => b.Id == dto.BookingId);

                if (booking == null)
                    return new ApiResponse<bool>("حجز العرض غير موجود.", 404, false);

                if (booking.IsRedeemed || booking.AppointmentId != null)
                    return new ApiResponse<bool>("هذا العرض تم استخدامه مسبقاً وتم تحويله لموعد من قبل.", 400, false);

                var doctorClinic = await _context.DoctorClinics
                    .FirstOrDefaultAsync(dc => dc.Id == dto.DoctorClinicId && dc.DoctorId == dto.DoctorId && dc.IsActive);

                if (doctorClinic == null)
                    return new ApiResponse<bool>("عذراً، الطبيب المختار لا يمتلك هذه العيادة أو العيادة غير مفعلة حالياً.", 400, false);

                var schedule = await _context.DoctorSchedules
                    .Include(s => s.Doctor)
                    .FirstOrDefaultAsync(s => s.Id == dto.DoctorScheduleId);

                if (schedule == null)
                    return new ApiResponse<bool>("ميعاد جدول الدكتور غير موجود.", 404, false);

                if (schedule.DoctorId != dto.DoctorId)
                    return new ApiResponse<bool>("الدكتور المحدد غير مطابق لجدول الموعد المرسل.", 400, false);

                if (!schedule.IsActive || !schedule.Doctor.IsActive)
                    return new ApiResponse<bool>("عذراً، الطبيب أو جدول الموعد غير مفعل حالياً", 400, false);

                decimal consultationFee = booking.SpecialOffer.OfferPrice;
                decimal discountAmount = 0m;
                decimal totalMaterialsCost = 0m;

                decimal baseNet = consultationFee - totalMaterialsCost;

                decimal docPercentage = doctorClinic.DoctorPercentage;
                decimal centerPercentage = doctorClinic.CenterPercentage;

                decimal centerEarnings = baseNet * (centerPercentage / 100m);
                decimal baseDoctorEarnings = baseNet * (docPercentage / 100m);
                decimal docEarnings = baseDoctorEarnings - discountAmount;
                decimal netAmount = baseNet - discountAmount;

                int lastQueueNumber = await _context.Appointments
                    .Where(a => a.DoctorId == dto.DoctorId && a.AppointmentDate == schedule.Date)
                    .MaxAsync(a => (int?)a.QueueNumber) ?? 0;
                int nextQueueNumber = lastQueueNumber + 1;

                var cairoTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
                var cairoTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, cairoTimeZone);

                var appointment = new Appointment
                {
                    PatientName = booking.PatientName,
                    PatientPhoneNumber = booking.PatientPhoneNumber,
                    PatientAddress = booking.PatientAddress,
                    EmployeeId = userId,

                    DoctorId = dto.DoctorId,
                    DoctorScheduleId = dto.DoctorScheduleId,
                    DoctorClinicId = dto.DoctorClinicId, 
                    AppointmentDate = schedule.Date,

                    ConsultationFee = consultationFee,
                    DiscountAmount = discountAmount,
                    NetAppointmentAmount = netAmount,

                    QueueNumber = nextQueueNumber,
                    DoctorPercentage = docPercentage,
                    CenterPercentage = centerPercentage,
                    DoctorEarnings = docEarnings,
                    CenterEarnings = centerEarnings,
                    TotalMaterialsCost = totalMaterialsCost,

                    Status = AppointmentStatus.InProgress,
                    PaymentMethod = booking.PaymentMethod,
                    CreatedAt = cairoTime,

                    SpecialOfferBooking = booking
                };

                await _context.Appointments.AddAsync(appointment);
                await _context.SaveChangesAsync();

                var treasuryTransaction = new TreasuryTransaction
                {
                    Type = TransactionType.Income,
                    Amount = netAmount,
                    Description = $"تحصيل قيمة عرض خاص: {booking.SpecialOffer.Title} للمريض: {booking.PatientName}",
                    AppointmentId = appointment.Id,
                    UserId = appointment.EmployeeId,
                    CreatedAt = cairoTime
                };

                await _context.TreasuryTransactions.AddAsync(treasuryTransaction);

                booking.IsRedeemed = true;
                booking.AppointmentId = appointment.Id;

                _context.SpecialOfferBookings.Update(booking);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تم تحويل حجز العرض إلى موعد كشف وتسجيل المبلغ في الخزينة بنجاح.", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>($"حدث خطأ أثناء تنفيذ العملية: {ex.Message}", 500, false);
            }
        }
    }
}
