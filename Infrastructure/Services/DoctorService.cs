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
        private readonly UserManager<User> _userManager;

        public DoctorService(UserManager<User> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;

            _context = context;
        }

        public async Task<ApiResponse<IEnumerable<DoctorResponseDto>>> GetAllDoctorsAsync(bool? isActive = null, int? clinicId = null)
        {
            var query = _context.Doctors
                .AsNoTracking()
                .Include(d => d.User)
                .Include(d => d.DoctorClinics)
                    .ThenInclude(dc => dc.Clinic)
                .AsQueryable();

            if (isActive.HasValue)
            {
                query = query.Where(d => d.IsActive == isActive.Value);
            }

            if (clinicId.HasValue)
            {
                query = query.Where(d => d.DoctorClinics.Any(dc => dc.ClinicId == clinicId.Value));
            }

            var doctors = await query.ToListAsync();
            var result = doctors.Select(d => new DoctorResponseDto
            {
                UserId = d.UserId,
                Username = d.User.UserName ?? string.Empty,
                FullName = d.User.FullName,
                IsActive = d.IsActive,
                Clinics = d.DoctorClinics
                    .Where(dc => !clinicId.HasValue || dc.ClinicId == clinicId.Value) 
                    .Select(dc => new DoctorClinicSummaryDto
                    {
                        ClinicId = dc.ClinicId,
                        ClinicName = dc.Clinic.Name,
                        DoctorPercentage = dc.DoctorPercentage,
                        CenterPercentage = dc.CenterPercentage
                    }).ToList()
            });

            return new ApiResponse<IEnumerable<DoctorResponseDto>>(result, "تم جلب الأطباء بنجاح", 200, true);
        }
        public async Task<ApiResponse<DoctorResponseDto>> GetDoctorByIdAsync(string userId)
        {
            var doctor = await _context.Doctors
                .AsNoTracking()
                .Include(d => d.User)
                .Include(d => d.DoctorClinics)
                    .ThenInclude(dc => dc.Clinic)
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (doctor == null)
                return new ApiResponse<DoctorResponseDto>("الطبيب غير موجود", 404, false);

            var response = new DoctorResponseDto
            {
                UserId = doctor.UserId,
                Username = doctor.User.UserName ?? string.Empty,
                FullName = doctor.User.FullName,
                IsActive = doctor.IsActive,
                Clinics = doctor.DoctorClinics.Select(dc => new DoctorClinicSummaryDto
                {
                    ClinicId = dc.ClinicId,
                    ClinicName = dc.Clinic.Name,
                    DoctorPercentage = dc.DoctorPercentage,
                    CenterPercentage = dc.CenterPercentage
                }).ToList()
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

            doctor.User.FullName = model.FullName;
            doctor.IsActive = model.IsActive;

            try
            {
                _context.Doctors.Update(doctor);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return new ApiResponse<bool>($"حدث خطأ أثناء تحديث بيانات الطبيب: {errorMessage}", 500, false);
            }

            return new ApiResponse<bool>(true, "تم تحديث بيانات الطبيب بنجاح", 200, true);
        }

        public async Task<ApiResponse<bool>> DeleteOrDeactivateDoctorByUserIdAsync(string userId)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Appointments)
                .Include(d => d.Schedules)
                .Include(d => d.DoctorClinics)
                    .ThenInclude(dc => dc.Schedules)
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (doctor == null)
                return new ApiResponse<bool>("هذا المستخدم ليس طبيباً أو غير موجود", 404, false);

            bool hasAppointments = doctor.Appointments != null && doctor.Appointments.Any();
            bool hasSchedules = (doctor.Schedules != null && doctor.Schedules.Any()) ||
                                  (doctor.DoctorClinics != null && doctor.DoctorClinics.SelectMany(dc => dc.Schedules).Any());

            bool hasClinics = doctor.DoctorClinics != null && doctor.DoctorClinics.Any();

            if (hasAppointments || hasSchedules || hasClinics)
            {
                if (!doctor.IsActive)
                {
                    return new ApiResponse<bool>(false, "هذا الطبيب مرتبط بعيادات أو مواعيد مسجلة وهو معطل بالفعل.", 400, false);
                }

                doctor.IsActive = false;
                if (doctor.DoctorClinics != null)
                {
                    foreach (var clinicRelation in doctor.DoctorClinics)
                    {
                        clinicRelation.IsActive = false;
                    }
                }
                _context.Doctors.Update(doctor);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "الطبيب مرتبط بعيادات أو مواعيد سابقة، لذلك تم تعطيله وتعطيل ارتباطاته لسلامة البيانات.", 200, true);
            }
            else
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var loginLogs = await _context.Set<UserLoginLog>().Where(l => l.UserId == userId).ToListAsync();
                    if (loginLogs.Any())
                    {
                        _context.Set<UserLoginLog>().RemoveRange(loginLogs);
                    }

                    var result = await _userManager.DeleteAsync(doctor.User);
                    if (!result.Succeeded)
                    {
                        await transaction.RollbackAsync();
                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                        return new ApiResponse<bool>(errors, 400, false);
                    }

                    await transaction.CommitAsync();
                    return new ApiResponse<bool>(true, "لم يكن الطبيب مرتبطاً بأي عيادات أو مواعيد، وتم حذفه وسجلاته بنجاح.", 200, true);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    return new ApiResponse<bool>($"حدث خطأ أثناء محاولة حذف الطبيب: {errorMessage}", 500, false);
                }
            }
        }
        public async Task<ApiResponse<bool>> ToggleUserStatusAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new ApiResponse<bool>("المستخدم غير موجود", 404, false);

            bool statusChanged = false;
            string userType = "";
            bool currentStatus = false;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var doctor = await _context.Doctors
                    .Include(d => d.DoctorClinics)
                    .FirstOrDefaultAsync(d => d.UserId == userId);

                if (doctor != null)
                {
                    doctor.IsActive = !doctor.IsActive;
                    currentStatus = doctor.IsActive;

                    if (!currentStatus && doctor.DoctorClinics != null)
                    {
                        foreach (var clinicRelation in doctor.DoctorClinics)
                        {
                            clinicRelation.IsActive = false;
                        }
                    }

                    _context.Doctors.Update(doctor);
                    statusChanged = true;
                    userType = "الطبيب";
                }

                var employee = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == userId);
                if (employee != null)
                {
                    employee.IsActive = !employee.IsActive;
                    currentStatus = employee.IsActive;

                    _context.Employees.Update(employee);
                    statusChanged = true;
                    userType = "الموظف";
                }

                if (!statusChanged)
                {
                    await transaction.RollbackAsync();
                    return new ApiResponse<bool>("هذا المستخدم ليس له صفة طبيب أو موظف في النظام", 400, false);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                string statusMessage = currentStatus ? $"تم تفعيل {userType} بنجاح" : $"تم تعطيل {userType} وتعطيل عياداته المرتبطة بنجاح";

                return new ApiResponse<bool>(true, statusMessage, 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return new ApiResponse<bool>($"حدث خطأ أثناء تغيير حالة المستخدم: {errorMessage}", 500, false);
            }
        }
    }
}
