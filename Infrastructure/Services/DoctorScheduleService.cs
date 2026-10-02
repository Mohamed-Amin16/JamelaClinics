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
                .Include(ds => ds.Doctor)
                .ThenInclude(d => d.User)
                .Include(ds => ds.Appointments)
                .Where(ds => ds.DoctorId == doctorId)
                .AsQueryable();

            if (onlyFuture)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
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
                DoctorName = ds.Doctor.User.FullName,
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
                .Include(ds => ds.Doctor)
                .ThenInclude(d => d.User)
                .Include(ds => ds.Appointments)
                .FirstOrDefaultAsync(ds => ds.Id == scheduleId);

            if (schedule == null)
                return new ApiResponse<DoctorScheduleResponseDto>("جدول موعد الطبيب غير موجود", 404, false);

            var response = new DoctorScheduleResponseDto
            {
                Id = schedule.Id,
                DoctorId = schedule.DoctorId,
                DoctorName = schedule.Doctor.User.FullName,
                Date = schedule.Date,
                DayName = schedule.DayName,
                IsActive = schedule.IsActive,
                AppointmentsCount = schedule.Appointments.Count
            };

            return new ApiResponse<DoctorScheduleResponseDto>(response, "تم جلب بيانات جدول الموعد بنجاح", 200, true);
        }

        public async Task<ApiResponse<IEnumerable<DoctorScheduleResponseDto>>> GetDoctorSchedulesByMonthAsync(string doctorId, int month)
        {
            if (month < 1 || month > 12)
            {
                return new ApiResponse<IEnumerable<DoctorScheduleResponseDto>>(null, "رقم الشهر غير صحيح. يجب أن يكون بين 1 و 12.", 400, false);
            }

            var doctorExists = await _context.Doctors.AnyAsync(d => d.UserId == doctorId);
            if (!doctorExists)
            {
                return new ApiResponse<IEnumerable<DoctorScheduleResponseDto>>(null, $"الطبيب غير موجود.", 404, false);
            }

            var currentDate = DateOnly.FromDateTime(DateTime.Today);
            var currentYear = currentDate.Year;

            var schedules = await _context.DoctorSchedules
                .AsNoTracking()
                .Include(ds => ds.Doctor)
                .ThenInclude(d => d.User)
                .Include(ds => ds.Appointments)
                .Where(s => s.DoctorId == doctorId
                         && s.Date.Month == month
                         && s.Date.Year == currentYear
                         && s.IsActive == true
                         && s.Date >= currentDate)
                .OrderBy(s => s.Date)
                .ToListAsync();

            if (schedules == null || !schedules.Any())
            {
                return new ApiResponse<IEnumerable<DoctorScheduleResponseDto>>(new List<DoctorScheduleResponseDto>(), $"لا توجد مواعيد نشطة وقادمة لهذا الطبيب في الشهر المحدد.", 200, true);
            }

            var result = schedules.Select(ds => new DoctorScheduleResponseDto
            {
                Id = ds.Id,
                DoctorId = ds.DoctorId,
                DoctorName = ds.Doctor.User.FullName,
                Date = ds.Date,
                DayName = ds.DayName,
                IsActive = ds.IsActive,
                AppointmentsCount = ds.Appointments.Count
            });

            return new ApiResponse<IEnumerable<DoctorScheduleResponseDto>>(result, "تم جلب جدول مواعيد الطبيب للشهر المحدد بنجاح", 200, true);
        }
        public async Task<ApiResponse<bool>> CreateScheduleAsync(CreateDoctorScheduleDto model)
        {
            var doctorExists = await _context.Doctors.AnyAsync(d => d.UserId == model.DoctorId);
            if (!doctorExists)
                return new ApiResponse<bool>("الطبيب غير موجود", 404, false);

            var scheduleExists = await _context.DoctorSchedules
                .AnyAsync(ds => ds.DoctorId == model.DoctorId && ds.Date == model.Date);

            if (scheduleExists)
                return new ApiResponse<bool>("يوجد جدول مسبق لهذا الطبيب في نفس التاريخ", 400, false);

            string dayName = model.Date.ToDateTime(TimeOnly.MinValue).ToString("dddd", new CultureInfo("en-US"));

            var schedule = new DoctorSchedule
            {
                DoctorId = model.DoctorId,
                Date = model.Date,
                DayName = dayName,
                IsActive = true
            };

            await _context.DoctorSchedules.AddAsync(schedule);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم إضافة جدول الطبيب بنجاح", 200, true);
        }

        public async Task<ApiResponse<bool>> ToggleScheduleStatusAsync(int scheduleId)
        {
            var schedule = await _context.DoctorSchedules.FindAsync(scheduleId);
            if (schedule == null)
                return new ApiResponse<bool>("جدول الموعد غير موجود", 404, false);

            schedule.IsActive = !schedule.IsActive;
            _context.DoctorSchedules.Update(schedule);
            await _context.SaveChangesAsync();

            string statusMsg = schedule.IsActive ? "تم تفعيل جدول اليوم بنجاح" : "تم تعطيل جدول اليوم بنجاح";
            return new ApiResponse<bool>(true, statusMsg, 200, true);
        }

        public async Task<ApiResponse<bool>> UpdateScheduleAsync(UpdateDoctorScheduleDto model)
        {
            var schedule = await _context.DoctorSchedules
                .Include(ds => ds.Appointments)
                .FirstOrDefaultAsync(ds => ds.Id == model.Id);

            if (schedule == null)
                return new ApiResponse<bool>("جدول الموعد غير موجود", 404, false);

            if (schedule.DoctorId != model.DoctorId)
            {
                var doctorExists = await _context.Doctors.AnyAsync(d => d.UserId == model.DoctorId);
                if (!doctorExists)
                    return new ApiResponse<bool>("الطبيب الجديد غير موجود", 404, false);

                if (schedule.Appointments != null && schedule.Appointments.Any())
                {
                    return new ApiResponse<bool>(false, "لا يمكن نقل الجدول الطبيب آخر أو تغيير تاريخه لأنه يحتوي على مواعيد حجز مسجلة مسبقاً.", 400, false);
                }

                schedule.DoctorId = model.DoctorId;
            }

            if (schedule.Date != model.Date)
            {
                var scheduleExists = await _context.DoctorSchedules
                    .AnyAsync(ds => ds.DoctorId == model.DoctorId && ds.Date == model.Date && ds.Id != model.Id);

                if (scheduleExists)
                    return new ApiResponse<bool>("يوجد جدول مسبق لهذا الطبيب في نفس التاريخ الجديد", 400, false);

                if (schedule.Appointments != null && schedule.Appointments.Any())
                {
                    return new ApiResponse<bool>(false, "لا يمكن تغيير تاريخ هذا اليوم لأنه يحتوي على مواعيد حجز مسجلة مسبقاً.", 400, false);
                }

                schedule.Date = model.Date;
                schedule.DayName = model.Date.ToDateTime(TimeOnly.MinValue).ToString("dddd", new CultureInfo("en-US"));
            }

            
            _context.DoctorSchedules.Update(schedule);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم تحديث جدول الموعد بنجاح", 200, true);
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

            _context.DoctorSchedules.Remove(schedule);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم حذف جدول الموعد بنجاح", 200, true);
        }
        public async Task<ApiResponse<List<DoctorScheduleDayResponseDto>>> GetTodayDoctorSchedulesAsync()
        {
            // الحصول على تاريخ اليوم بتوقيت مصر
            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptNowTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);
            DateOnly egyptToday = DateOnly.FromDateTime(egyptNowTime);

            var schedules = await _context.DoctorSchedules
                .Include(ds => ds.Doctor)
                    .ThenInclude(d => d.User)
                .Include(ds => ds.Doctor)
                    .ThenInclude(ds => ds.Clinic) 
                .Where(ds => ds.Date == egyptToday && ds.IsActive)
                .Select(ds => new DoctorScheduleDayResponseDto
                {
                    Id = ds.Id,
                    DoctorId = ds.DoctorId,
                    DoctorName = ds.Doctor.User != null ? ds.Doctor.User.FullName : "غير متوفر",

                    ClinicName = ds.Doctor.Clinic.Name,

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
