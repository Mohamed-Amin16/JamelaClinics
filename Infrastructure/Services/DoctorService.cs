using Application.DTOs.Doctors;
using Application.Interface;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class DoctorService: IDoctorService
    {
        private readonly ApplicationDbContext _context;
        private readonly IDocumentService _documentService;
        private readonly UserManager<User> _userManager;

        public DoctorService(UserManager<User> userManager, ApplicationDbContext context, IDocumentService documentService)
        {
            _userManager = userManager;

            _context = context;
            _documentService = documentService;
        }

        public async Task<ApiResponse<IEnumerable<DoctorResponseDto>>> GetAllDoctorsAsync(bool? isActive = null)
        {
            var query = _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Clinic)
                .AsQueryable();

            if (isActive.HasValue)
            {
                query = query.Where(d => d.IsActive == isActive.Value);
            }

            var doctors = await query.ToListAsync();

            var result = doctors.Select(d => new DoctorResponseDto
            {
                UserId = d.UserId,
                Username = d.User.UserName ?? string.Empty,
                FullName = d.User.FullName,
                ClinicId = d.ClinicId,
                ClinicName = d.Clinic.Name,
                DoctorPercentage = d.DoctorPercentage,
                CenterPercentage = d.CenterPercentage,
                IsActive = d.IsActive
            });

            return new ApiResponse<IEnumerable<DoctorResponseDto>>(result, "تم جلب الأطباء بنجاح", 200, true);
        }
        public async Task<ApiResponse<DoctorResponseDto>> GetDoctorByIdAsync( string Userid)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Clinic)
                .FirstOrDefaultAsync(d => d.UserId == Userid);

            if (doctor == null)
                return new ApiResponse<DoctorResponseDto>("الطبيب غير موجود", 404, false);

            var response = new DoctorResponseDto
            {
                UserId = doctor.UserId,
                Username = doctor.User.UserName ?? string.Empty,
                FullName = doctor.User.FullName,
                ClinicId = doctor.ClinicId,
                ClinicName = doctor.Clinic.Name,
                DoctorPercentage = doctor.DoctorPercentage,
                CenterPercentage = doctor.CenterPercentage,
                IsActive = doctor.IsActive
            };

            return new ApiResponse<DoctorResponseDto>(response, "تم جلب بيانات الطبيب بنجاح", 200, true);
        }
        public async Task<ApiResponse<bool>> UpdateDoctorAsync(UpdateDoctorDto model)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.UserId == model.UserId);

            if (doctor == null)
                return new ApiResponse<bool>("الطبيب غير موجود", 404, false);

            if (doctor.ClinicId != model.ClinicId)
            {
                var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == model.ClinicId);
                if (!clinicExists)
                    return new ApiResponse<bool>("العيادة المحددة غير موجودة", 400, false);

                doctor.ClinicId = model.ClinicId;
            }

            doctor.User.FullName = model.FullName;

            doctor.DoctorPercentage = model.DoctorPercentage;

            doctor.CenterPercentage = 100 - model.DoctorPercentage;

            doctor.IsActive = model.IsActive;

            _context.Doctors.Update(doctor);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم تحديث بيانات الطبيب بنجاح", 200, true);
        }
        public async Task<ApiResponse<bool>> DeleteOrDeactivateDoctorByUserIdAsync(string userId)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Appointments)
                .Include(d => d.Schedules)
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (doctor == null)
                return new ApiResponse<bool>("هذا المستخدم ليس طبيباً أو غير موجود", 404, false);

            bool hasAppointments = doctor.Appointments != null && doctor.Appointments.Any();
            bool hasSchedules = doctor.Schedules != null && doctor.Schedules.Any();

            if (hasAppointments || hasSchedules)
            {
                if (!doctor.IsActive)
                {
                    return new ApiResponse<bool>(false, "هذا الطبيب مرتبط بمواعيد أو جداول عمل مسجلة وهو معطل بالفعل.", 400, false);
                }

                // تعطيل الطبيب بدلاً من حذفه لوجود ارتباطات سابقة
                doctor.IsActive = false;
                _context.Doctors.Update(doctor);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "الطبيب مرتبط بجداول مواعيد أو حجوزات سابقة، لذلك تم تعطيله بدلاً من حذفه لسلامة البيانات.", 200, true);
            }
            else
            {

                var loginLogs = await _context.Set<UserLoginLog>().Where(l => l.UserId == userId).ToListAsync();
                if (loginLogs.Any())
                {
                    _context.Set<UserLoginLog>().RemoveRange(loginLogs);
                    await _context.SaveChangesAsync();
                }

                var result = await _userManager.DeleteAsync(doctor.User);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return new ApiResponse<bool>(errors, 400, false);
                }

                return new ApiResponse<bool>(true, "لم يكن الطبيب مرتبطاً بأي مواعيد، وتم حذفه وسجلاته بنجاح.", 200, true);
            }

        }
        public async Task<ApiResponse<bool>> ToggleUserStatusAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new ApiResponse<bool>("المستخدم غير موجود", 404, false);

            bool statusChanged = false;
            string userType = "";

            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
            if (doctor != null)
            {
                doctor.IsActive = !doctor.IsActive;
                _context.Doctors.Update(doctor);
                statusChanged = true;
                userType = "الطبيب";
            }

            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == userId);
            if (employee != null)
            {
                employee.IsActive = !employee.IsActive;
                _context.Employees.Update(employee);
                statusChanged = true;
                userType = "الموظف";
            }

            if (!statusChanged)
            {
                return new ApiResponse<bool>("هذا المستخدم ليس له صفة طبيب أو موظف في النظام", 400, false);
            }

            await _context.SaveChangesAsync();

            bool currentStatus = doctor?.IsActive ?? employee!.IsActive;
            string statusMessage = currentStatus ? $"تم تفعيل {userType} بنجاح" : $"تم تعطيل {userType} بنجاح";

            return new ApiResponse<bool>(true, statusMessage, 200, true);
        }
    }
}
