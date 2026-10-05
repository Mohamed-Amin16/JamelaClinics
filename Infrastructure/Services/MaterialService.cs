using Application.DTOs;
using Application.DTOs.Material;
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
    public class MaterialService : IMaterialService
    {
        private readonly ApplicationDbContext _context;

        public MaterialService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<PagedResult<MaterialResponseDto>>> GetAllMaterialsAsync(PaginationParams queryParams, bool? isActive = null)
        {
            var query = _context.Materials.AsQueryable();

            if (isActive.HasValue)
            {
                query = query.Where(m => m.IsActive == isActive.Value);
            }

            

            query = query.OrderByDescending(m => m.Id);

            int totalCount = await query.CountAsync();

            var pagedData = await query
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .Select(m => new MaterialResponseDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Price = m.Price,
                    Description = m.Description ?? string.Empty,
                    IsActive = m.IsActive
                })
                .ToListAsync();

            var pagedResult = new PagedResult<MaterialResponseDto>
            {
                Items = pagedData,
                PageNumber = queryParams.PageNumber,
                PageSize = queryParams.PageSize,
                TotalCount = totalCount
            };

            return new ApiResponse<PagedResult<MaterialResponseDto>>(pagedResult, "تم جلب البيانات بنجاح", 200, true);
        }
        public async Task<ApiResponse<MaterialResponseDto>> GetMaterialByIdAsync(int id)
        {
            var material = await _context.Materials.FindAsync(id);
            if (material == null)
                return new ApiResponse<MaterialResponseDto>(null, "الأداة غير موجودة", 404, false);

            var dto = new MaterialResponseDto
            {
                Id = material.Id,
                Name = material.Name,
                Price = material.Price,
                Description = material.Description ?? string.Empty,
                IsActive = material.IsActive
            };

            return new ApiResponse<MaterialResponseDto>(dto, "تم جلب الأداة بنجاح", 200, true);
        }

        public async Task<ApiResponse<MaterialResponseDto>> CreateMaterialAsync(CreateMaterialDto dto)
        {
            var material = new Material
            {
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                IsActive = dto.IsActive
            };

            _context.Materials.Add(material);
            await _context.SaveChangesAsync();

            var responseDto = new MaterialResponseDto
            {
                Id = material.Id,
                Name = material.Name,
                Price = material.Price,
                Description = material.Description ?? string.Empty,
                IsActive = material.IsActive
            };

            return new ApiResponse<MaterialResponseDto>(responseDto, "تم إضافة الأداة بنجاح", 201, true);
        }

        public async Task<ApiResponse<bool>> UpdateMaterialAsync(UpdateMaterialDto dto)
        {
            var material = await _context.Materials.FindAsync(dto.Id);
            if (material == null)
                return new ApiResponse<bool>(false, "الأداة غير موجودة", 404, false);

            material.Name = dto.Name;
            material.Price = dto.Price;
            material.Description = dto.Description;
            material.IsActive = dto.IsActive;

            _context.Materials.Update(material);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم تحديث بيانات الأداة بنجاح", 200, true);
        }

        public async Task<ApiResponse<bool>> DeleteMaterialAsync(int id)
        {
            var material = await _context.Materials
                .Include(m => m.AppointmentMaterials) 
                .FirstOrDefaultAsync(m => m.Id == id);

            if (material == null)
                return new ApiResponse<bool>(false, "الأداة غير موجودة", 404, false);

            if (material.AppointmentMaterials != null && material.AppointmentMaterials.Any())
            {
                material.IsActive = false;
                _context.Materials.Update(material);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "هذه الأداة مرتبطة بمواعيد سابقة، لذلك تم إلغاء تفعيلها (IsActive = false) بدلاً من حذفها بنجاح", 200, true);
            }

            _context.Materials.Remove(material);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم حذف الأداة بنجاح", 200, true);
        }
        public async Task<ApiResponse<bool>> ToggleStatusAsync(int id)
        {
            var material = await _context.Materials.FindAsync(id);
            if (material == null)
                return new ApiResponse<bool>(false, "الأداة غير موجودة", 404, false);

            // عكس الحالة الحالية
            material.IsActive = !material.IsActive;

            _context.Materials.Update(material);
            await _context.SaveChangesAsync();

            string statusMessage = material.IsActive ? "تم تفعيل الأداة بنجاح" : "تم تعطيل الأداة بنجاح";
            return new ApiResponse<bool>(true, statusMessage, 200, true);
        }
    }
}
