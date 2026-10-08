using Application.DTOs.DoctorClinic;
using Application.Interface;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class DoctorClinicService : IDoctorClinicService
    {
        private readonly ApplicationDbContext _context;

        public DoctorClinicService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<DoctorClinicResponseDto>> AssignDoctorToClinicAsync(AssignDoctorToClinicDto dto)
        {
            if (dto.DoctorPercentage < 0 || dto.DoctorPercentage > 100)
            {
                return new ApiResponse<DoctorClinicResponseDto>("نسبة الدكتور يجب أن تكون بين 0 و 100", 400, false);
            }

            var doctorExists = await _context.Doctors.AnyAsync(d => d.UserId == dto.DoctorId);
            if (!doctorExists)
                return new ApiResponse<DoctorClinicResponseDto>("الطبيب غير موجود", 404, false);

            var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == dto.ClinicId);
            if (!clinicExists)
                return new ApiResponse<DoctorClinicResponseDto>("العيادة غير موجودة", 404, false);

            var existingRelation = await _context.DoctorClinics
                .FirstOrDefaultAsync(dc => dc.DoctorId == dto.DoctorId && dc.ClinicId == dto.ClinicId);

            if (existingRelation != null)
            {
                return new ApiResponse<DoctorClinicResponseDto>("هذا الطبيب مضاف بالفعل إلى هذه العيادة", 400, false);
            }

            decimal centerPercentage = 100 - dto.DoctorPercentage;

            var doctorClinic = new DoctorClinic
            {
                DoctorId = dto.DoctorId,
                ClinicId = dto.ClinicId,
                DoctorPercentage = dto.DoctorPercentage,
                CenterPercentage = centerPercentage, 
                IsActive = true
            };
            try
            {
                await _context.DoctorClinics.AddAsync(doctorClinic);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return new ApiResponse<DoctorClinicResponseDto>($"حدث خطأ أثناء حفظ البيانات: {errorMessage}", 500, false);
            }

            var response = await GetDoctorClinicDetailsAsync(doctorClinic.Id);
            return new ApiResponse<DoctorClinicResponseDto>(response.Data, "تم ربط الطبيب بالعيادة بنجاح", 201, true);
        }
        public async Task<ApiResponse<DoctorClinicResponseDto>> UpdateDoctorClinicAsync(int id, UpdateDoctorClinicDto dto)
        {
            if (dto.DoctorPercentage < 0 || dto.DoctorPercentage > 100)
            {
                return new ApiResponse<DoctorClinicResponseDto>("نسبة الدكتور يجب أن تكون بين 0 و 100", 400, false);
            }

            var doctorClinic = await _context.DoctorClinics.FindAsync(id);
            if (doctorClinic == null)
            {
                return new ApiResponse<DoctorClinicResponseDto>("علاقة الطبيب بالعيادة غير موجودة", 404, false);
            }

            doctorClinic.DoctorPercentage = dto.DoctorPercentage;
            doctorClinic.CenterPercentage = 100 - dto.DoctorPercentage;
            doctorClinic.IsActive = dto.IsActive;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return new ApiResponse<DoctorClinicResponseDto>($"حدث خطأ أثناء تعديل البيانات: {errorMessage}", 500, false);
            }

            var response = await GetDoctorClinicDetailsAsync(doctorClinic.Id);
            return new ApiResponse<DoctorClinicResponseDto>(response.Data, "تم تعديل بيانات النسب بنجاح", 200, true);
        }

        public async Task<ApiResponse<IEnumerable<DoctorClinicResponseDto>>> GetClinicsByDoctorIdAsync(string doctorId)
        {
            var list = await _context.DoctorClinics
                .AsNoTracking()
                .Where(dc => dc.DoctorId == doctorId)
                .Select(dc => new DoctorClinicResponseDto
                {
                    Id = dc.Id,
                    DoctorId = dc.DoctorId,
                    DoctorName = dc.Doctor.User.FullName, 
                    ClinicId = dc.ClinicId,
                    ClinicName = dc.Clinic.Name,
                    DoctorPercentage = dc.DoctorPercentage,
                    CenterPercentage = dc.CenterPercentage,
                    IsActive = dc.IsActive
                })
                .ToListAsync();

            return new ApiResponse<IEnumerable<DoctorClinicResponseDto>>(list, "تم جلب عيادات الطبيب بنجاح", 200, true);
        }

        public async Task<ApiResponse<IEnumerable<DoctorClinicResponseDto>>> GetDoctorsByClinicIdAsync(int clinicId)
        {
            var list = await _context.DoctorClinics
                .AsNoTracking()
                .Where(dc => dc.ClinicId == clinicId)
                .Select(dc => new DoctorClinicResponseDto
                {
                    Id = dc.Id,
                    DoctorId = dc.DoctorId,
                    DoctorName = dc.Doctor.User.FullName,
                    ClinicId = dc.ClinicId,
                    ClinicName = dc.Clinic.Name,
                    DoctorPercentage = dc.DoctorPercentage,
                    CenterPercentage = dc.CenterPercentage,
                    IsActive = dc.IsActive
                })
                .ToListAsync();

            return new ApiResponse<IEnumerable<DoctorClinicResponseDto>>(list, "تم جلب أطباء العيادة بنجاح", 200, true);
        }


        public async Task<ApiResponse<bool>> RemoveDoctorFromClinicAsync(string doctorId, int clinicId)
        {
            var doctorClinic = await _context.DoctorClinics
                .FirstOrDefaultAsync(dc => dc.DoctorId == doctorId && dc.ClinicId == clinicId);

            if (doctorClinic == null)
            {
                return new ApiResponse<bool>("علاقة الطبيب بهذه العيادة غير موجودة", 404, false);
            }

            bool hasAppointments = await _context.Appointments
                .AnyAsync(a => a.DoctorClinicId == doctorClinic.Id && a.DoctorId == doctorId);

            if (hasAppointments)
            {
                return new ApiResponse<bool>("لا يمكن إزالة الطبيب من هذه العيادة لوجود حجوزات مسجلة مرتبطة بها", 400, false);
            }

            try
            {
                _context.DoctorClinics.Remove(doctorClinic);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return new ApiResponse<bool>($"حدث خطأ أثناء إزالة الربط: {errorMessage}", 500, false);
            }

            return new ApiResponse<bool>(true, "تم إزالة ربط الطبيب بالعيادة بنجاح", 200, true);
        }
        private async Task<ApiResponse<DoctorClinicResponseDto>> GetDoctorClinicDetailsAsync(int id)
        {
            var dto = await _context.DoctorClinics
                .AsNoTracking()
                .Where(dc => dc.Id == id)
                .Select(dc => new DoctorClinicResponseDto
                {
                    Id = dc.Id,
                    DoctorId = dc.DoctorId,
                    DoctorName = dc.Doctor.User.FullName,
                    ClinicId = dc.ClinicId,
                    ClinicName = dc.Clinic.Name,
                    DoctorPercentage = dc.DoctorPercentage,
                    CenterPercentage = dc.CenterPercentage,
                    IsActive = dc.IsActive
                })
                .FirstOrDefaultAsync();

            if (dto == null)
                return new ApiResponse<DoctorClinicResponseDto>(null, "غير موجود", 404, false);

            return new ApiResponse<DoctorClinicResponseDto>(dto, "Success", 200, true);
        }
    }
}
