using Application.DTOs.DoctorSchedules;
using Application.Interface;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class DoctorScheduleService : IDoctorScheduleService
    {
        private readonly ApplicationDbContext _context;

        public DoctorScheduleService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<IEnumerable<DoctorScheduleResponseDto>>> GetDoctorSchedulesAsync(string doctorId, bool? isActive = null, bool onlyFuture = true)
        {
            var query = _context.DoctorSchedules
                 .AsNoTracking() 
                 .Include(ds => ds.Doctor)
                       .ThenInclude(d => d.User)
                 .Include(ds => ds.DoctorClinic)
                       .ThenInclude(dc => dc.Clinic)
                 .Include(ds => ds.Appointments)
                 .Where(ds => ds.DoctorId == doctorId)
                 .AsQueryable();

            if (onlyFuture)
            {
                TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
                DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
                var today = DateOnly.FromDateTime(egyptNowTime);

                query = query.Where(ds => ds.Date >= today);
            }

            if (isActive.HasValue)
            {
                query = query.Where(ds => ds.IsActive == isActive.Value);
            }

            var schedules = await query.OrderBy(ds => ds.Date).ToListAsync();

            var result = schedules.Select(ds => new DoctorScheduleResponseDto
            {
                Id = ds.Id,
                DoctorId = ds.DoctorId,
                DoctorName = ds.Doctor.User?.FullName ?? "غير متوفر",
                ClinicId = ds.DoctorClinicId,
                ClinicName = ds.DoctorClinic?.Clinic?.Name ?? "غير متوفر",
                Date = ds.Date,
                DayName = ds.DayName,
                IsActive = ds.IsActive,
                AppointmentsCount = ds.Appointments.Count
            });

            return new ApiResponse<IEnumerable<DoctorScheduleResponseDto>>(result, "تم جلب جدول مواعيد الطبيب بنجاح", 200, true);
        }
        public async Task<ApiResponse<DoctorScheduleResponseDto>> GetScheduleByIdAsync(int scheduleId)
        {
            var schedule = await _context.DoctorSchedules
                .AsNoTracking()
                .Include(ds => ds.Doctor)
                    .ThenInclude(d => d.User)
                .Include(ds => ds.DoctorClinic) 
                    .ThenInclude(dc => dc.Clinic)
                .Include(ds => ds.Appointments)
                .FirstOrDefaultAsync(ds => ds.Id == scheduleId);

            if (schedule == null)
                return new ApiResponse<DoctorScheduleResponseDto>("جدول موعد الطبيب غير موجود", 404, false);

            var response = new DoctorScheduleResponseDto
            {
                Id = schedule.Id,
                DoctorId = schedule.DoctorId,
                DoctorName = schedule.Doctor.User?.FullName ?? "غير متوفر",
                ClinicId = schedule.DoctorClinicId,
                ClinicName = schedule.DoctorClinic?.Clinic?.Name ?? "غير متوفر", 
                Date = schedule.Date,
                DayName = schedule.DayName,
                IsActive = schedule.IsActive,
                AppointmentsCount = schedule.Appointments.Count
            };

            return new ApiResponse<DoctorScheduleResponseDto>(response, "تم جلب بيانات جدول الموعد بنجاح", 200, true);
        }

        public async Task<ApiResponse<bool>> CreateScheduleAsync(CreateDoctorScheduleDto model)
        {
            var doctorExists = await _context.Doctors.AnyAsync(d => d.UserId == model.DoctorId);
            if (!doctorExists)
                return new ApiResponse<bool>("الطبيب غير موجود", 404, false);

            var doctorClinicExists = await _context.DoctorClinics
                .AnyAsync(dc => dc.DoctorId == model.DoctorId && dc.Id == model.DoctorClinicId);

            if (!doctorClinicExists)
                return new ApiResponse<bool>("العيادة المحددة غير صالحة أو غير مرتبطة بهذا الطبيب", 400, false);

            var scheduleExists = await _context.DoctorSchedules
                .AnyAsync(ds => ds.DoctorId == model.DoctorId && ds.Date == model.Date && ds.DoctorClinicId == model.DoctorClinicId);

            if (scheduleExists)
                return new ApiResponse<bool>("يوجد جدول مسبق لهذا الطبيب في نفس العيادة والتاريخ", 400, false);

            string dayName = model.Date.ToDateTime(TimeOnly.MinValue).ToString("dddd", new CultureInfo("en-US"));

            var schedule = new DoctorSchedule
            {
                DoctorId = model.DoctorId,
                DoctorClinicId = model.DoctorClinicId, 
                Date = model.Date,
                DayName = dayName,
                IsActive = true
            };

            try
            {
                await _context.DoctorSchedules.AddAsync(schedule);
                var result = await _context.SaveChangesAsync();

                if (result > 0)
                {
                    return new ApiResponse<bool>(true, "تم إضافة جدول الطبيب بنجاح", 200, true);
                }

                return new ApiResponse<bool>(false, "فشل حفظ جدول الطبيب في قاعدة البيانات", 500, false);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, $"حدث خطأ غير متوقع أثناء حفظ البيانات: {ex.Message}", 500, false);
            }
        }
        public async Task<ApiResponse<bool>> ToggleScheduleStatusAsync(int scheduleId)
        {
            var schedule = await _context.DoctorSchedules.FindAsync(scheduleId);
            if (schedule == null)
                return new ApiResponse<bool>("جدول الموعد غير موجود", 404, false);

            schedule.IsActive = !schedule.IsActive;

            try
            {
                _context.DoctorSchedules.Update(schedule);
                var result = await _context.SaveChangesAsync();

                if (result > 0)
                {
                    string statusMsg = schedule.IsActive ? "تم تفعيل جدول اليوم بنجاح" : "تم تعطيل جدول اليوم بنجاح";
                    return new ApiResponse<bool>(true, statusMsg, 200, true);
                }

                return new ApiResponse<bool>(false, "فشل تحديث حالة جدول الموعد", 500, false);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, $"حدث خطأ غير متوقع أثناء تحديث الحالة: {ex.Message}", 500, false);
            }
        }

        public async Task<ApiResponse<bool>> UpdateScheduleDateAsync(UpdateDoctorScheduleDto model)
        {
            var schedule = await _context.DoctorSchedules
                .Include(ds => ds.Appointments)
                .FirstOrDefaultAsync(ds => ds.Id == model.Id);

            if (schedule == null)
                return new ApiResponse<bool>("جدول الموعد غير موجود", 404, false);

            if (schedule.Date == model.Date)
            {
                return new ApiResponse<bool>(true, "تم تحديث الجدول بنجاح", 200, true);
            }

            if (schedule.Appointments != null && schedule.Appointments.Any())
            {
                return new ApiResponse<bool>(false, "لا يمكن تغيير تاريخ هذا اليوم لأنه يحتوي على مواعيد حجز مسجلة مسبقاً للمرضى.", 400, false);
            }

            var scheduleExists = await _context.DoctorSchedules
                .AnyAsync(ds => ds.DoctorId == schedule.DoctorId
                             && ds.DoctorClinicId == schedule.DoctorClinicId
                             && ds.Date == model.Date
                             && ds.Id != model.Id);

            if (scheduleExists)
                return new ApiResponse<bool>("يوجد بالفعل جدول مسبق لهذا الطبيب في نفس العيادة ونفس التاريخ الجديد", 400, false);

            schedule.Date = model.Date;
            schedule.DayName = model.Date.ToDateTime(TimeOnly.MinValue).ToString("dddd", new CultureInfo("en-US"));

            try
            {
                _context.DoctorSchedules.Update(schedule);
                var result = await _context.SaveChangesAsync();

                if (result > 0)
                {
                    return new ApiResponse<bool>(true, "تم تحديث تاريخ جدول الموعد بنجاح", 200, true);
                }

                return new ApiResponse<bool>(false, "فشل حفظ التعديلات في قاعدة البيانات", 500, false);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, $"حدث خطأ غير متوقع أثناء التحديث: {ex.Message}", 500, false);
            }
        }
        public async Task<ApiResponse<bool>> DeleteScheduleAsync(int scheduleId)
        {
            var schedule = await _context.DoctorSchedules
                .Include(ds => ds.Appointments)
                .FirstOrDefaultAsync(ds => ds.Id == scheduleId);

            if (schedule == null)
                return new ApiResponse<bool>("جدول الموعد غير موجود", 404, false);

            if (schedule.Appointments != null && schedule.Appointments.Any())
            {
                return new ApiResponse<bool>(false, "لا يمكن حذف هذا اليوم لأنه يحتوي على مواعيد حجز مسجلة مسبقاً. يمكنك تعطيله بدلاً من ذلك.", 400, false);
            }

            try
            {
                _context.DoctorSchedules.Remove(schedule);
                var result = await _context.SaveChangesAsync();

                if (result > 0)
                {
                    return new ApiResponse<bool>(true, "تم حذف جدول الموعد بنجاح", 200, true);
                }

                return new ApiResponse<bool>(false, "فشل حذف جدول الموعد من قاعدة البيانات", 500, false);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, $"حدث خطأ غير متوقع أثناء الحذف: {ex.Message}", 500, false);
            }
        }
        public async Task<ApiResponse<List<DoctorScheduleDayResponseDto>>> GetTodayDoctorSchedulesAsync()
        {
            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            DateOnly egyptToday = DateOnly.FromDateTime(egyptNowTime);

            var schedules = await _context.DoctorSchedules
                .AsNoTracking() 
                .Include(ds => ds.Doctor)
                    .ThenInclude(d => d.User)
                .Include(ds => ds.DoctorClinic) 
                    .ThenInclude(dc => dc.Clinic)
                .Include(ds => ds.Appointments)
                .Where(ds => ds.Date == egyptToday && ds.IsActive)
                .Select(ds => new DoctorScheduleDayResponseDto
                {
                    Id = ds.Id,
                    DoctorId = ds.DoctorId,
                    DoctorName = ds.Doctor.User != null ? ds.Doctor.User.FullName : "غير متوفر",

                    ClinicId = ds.DoctorClinic.ClinicId,
                    ClinicName = ds.DoctorClinic != null && ds.DoctorClinic.Clinic != null ? ds.DoctorClinic.Clinic.Name : "غير متوفر",

                    Date = ds.Date,
                    DayName = ds.DayName,
                    IsActive = ds.IsActive,
                    AppointmentsCount = ds.Appointments.Count
                })
                .ToListAsync();

            return new ApiResponse<List<DoctorScheduleDayResponseDto>>(schedules, "تم جلب مواعيد اليوم بنجاح", 200, true);
        }

        
    }
}
