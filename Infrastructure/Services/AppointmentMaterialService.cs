using Application.DTOs.AppointmentMaterial;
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
    public class AppointmentMaterialService : IAppointmentMaterialService
    {
        private readonly ApplicationDbContext _context;

        public AppointmentMaterialService(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<ApiResponse<bool>> AddMaterialToAppointmentAsync(AddMaterialToAppointmentDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var appointment = await _context.Appointments
                    .Include(a => a.AppointmentMaterials)
                    .FirstOrDefaultAsync(a => a.Id == dto.AppointmentId);

                if (appointment == null)
                    return new ApiResponse<bool>(false, "الموعد غير موجود", 404, false);

                if (appointment.Status == AppointmentStatus.Cancelled)
                    return new ApiResponse<bool>(false, "لا يمكن إضافة أدوات لحجز ملغي", 400, false);

                if (appointment.Status == AppointmentStatus.Completed)
                    return new ApiResponse<bool>(false, "لا يمكن تعديل أدوات لحجز مكتمل بالفعل", 400, false);

                var material = await _context.Materials
                    .FirstOrDefaultAsync(m => m.Id == dto.MaterialId);

                if (material == null)
                    return new ApiResponse<bool>(false, "الأداة غير موجودة", 404, false);

                if (!material.IsActive)
                    return new ApiResponse<bool>(false, "عذراً، هذه الأداة معطلة ولا يمكن استخدامها في الحجوزات", 400, false);

                var existingRecord = appointment.AppointmentMaterials
                    .FirstOrDefault(am => am.MaterialId == dto.MaterialId);

                if (existingRecord != null)
                {
                    existingRecord.Quantity += dto.Quantity;
                }
                else
                {
                    var appointmentMaterial = new AppointmentMaterial
                    {
                        AppointmentId = dto.AppointmentId,
                        MaterialId = dto.MaterialId,
                        Quantity = dto.Quantity,
                        UnitPriceAtUsage = material.Price
                    };
                    appointment.AppointmentMaterials.Add(appointmentMaterial);
                }

                var financialCheck = RecalculateAndValidateFinancials(appointment);
                if (!financialCheck.IsSuccess)
                {
                    await transaction.RollbackAsync();
                    return new ApiResponse<bool>(false, financialCheck.ErrorMessage, 400, false);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تمت إضافة الأداة وإعادة حساب النسب بنجاح", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>(false, $"حدث خطأ غير متوقع: {ex.Message}", 500, false);
            }
        }

        public async Task<ApiResponse<bool>> RemoveMaterialFromAppointmentAsync(int appointmentMaterialId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var appointmentMaterial = await _context.AppointmentMaterials
                    .Include(am => am.Appointment)
                        .ThenInclude(a => a.AppointmentMaterials)
                    .FirstOrDefaultAsync(am => am.Id == appointmentMaterialId);

                if (appointmentMaterial == null)
                    return new ApiResponse<bool>(false, "سجل الأداة غير موجود", 404, false);

                var appointment = appointmentMaterial.Appointment;

                if (appointment.Status == AppointmentStatus.Cancelled)
                    return new ApiResponse<bool>(false, "لا يمكن تعديل أدوات لحجز ملغي", 400, false);

                if (appointment.Status == AppointmentStatus.Completed)
                    return new ApiResponse<bool>(false, "لا يمكن تعديل أدوات لحجز مكتمل بالفعل", 400, false);

                _context.AppointmentMaterials.Remove(appointmentMaterial);
                appointment.AppointmentMaterials.Remove(appointmentMaterial);

                var financialCheck = RecalculateAndValidateFinancials(appointment);
                if (!financialCheck.IsSuccess)
                {
                    await transaction.RollbackAsync();
                    return new ApiResponse<bool>(false, financialCheck.ErrorMessage, 400, false);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ApiResponse<bool>(true, "تم حذف الأداة وإعادة ضبط النسب المالية والأرباح بنجاح", 200, true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>(false, $"حدث خطأ غير متوقع: {ex.Message}", 500, false);
            }
        }
        public async Task<ApiResponse<IEnumerable<AppointmentMaterialDetailsDto>>> GetAppointmentMaterialsAsync(int appointmentId)
        {
            var appointmentExists = await _context.Appointments.AnyAsync(a => a.Id == appointmentId);
            if (!appointmentExists)
                return new ApiResponse<IEnumerable<AppointmentMaterialDetailsDto>>(null, "الموعد غير موجود", 404, false);

            var materialsList = await _context.AppointmentMaterials
                .AsNoTracking()
                .Where(am => am.AppointmentId == appointmentId)
                .Include(am => am.Material)
                .Select(am => new AppointmentMaterialDetailsDto
                {
                    Id = am.Id,
                    MaterialId = am.MaterialId,
                    MaterialName = am.Material.Name,
                    Description=am.Material.Description,
                    Quantity = am.Quantity,
                    UnitPriceAtUsage = am.UnitPriceAtUsage
                })
                .ToListAsync();

            return new ApiResponse<IEnumerable<AppointmentMaterialDetailsDto>>(materialsList, "تم جلب أدوات الموعد بنجاح", 200, true);
        }

        private (bool IsSuccess, string ErrorMessage) RecalculateAndValidateFinancials(Appointment appointment)
        {
            decimal totalMaterialsCost = appointment.AppointmentMaterials
                .Sum(am => am.Quantity * am.UnitPriceAtUsage);

            if (appointment.ConsultationFee < totalMaterialsCost)
            {
                return (false, "عذراً، تكلفة الأدوات المطلوبة تتجاوز إجمالي قيمة الكشف ولا يمكن إتمام الإضافة");
            }

            decimal baseNet = appointment.ConsultationFee - totalMaterialsCost;

            decimal centerEarnings = baseNet * (appointment.CenterPercentage / 100m);

            decimal initialDoctorEarnings = baseNet * (appointment.DoctorPercentage / 100m);
            decimal doctorEarnings = initialDoctorEarnings - appointment.DiscountAmount;

            if (doctorEarnings < 0)
            {
                return (false, $"عذراً، قيمة الخصم ({appointment.DiscountAmount}) أكبر من إجمالي نصيب الطبيب المستحق من الكشف ({initialDoctorEarnings:N2})");
            }

            decimal netAppointmentAmount = baseNet - appointment.DiscountAmount;

            appointment.TotalMaterialsCost = totalMaterialsCost;
            appointment.NetAppointmentAmount = netAppointmentAmount;
            appointment.DoctorEarnings = doctorEarnings;
            appointment.CenterEarnings = centerEarnings;

            return (true, string.Empty);
        }
    }
}
