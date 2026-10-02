using Application.DTOs.Company;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class CompanyService: ICompanyService
{
    private readonly ApplicationDbContext _context; 

    public CompanyService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<IEnumerable<CompanyResponseDto>>> GetAllCompaniesAsync()
    {
        var query = _context.Companies
            .Include(c => c.OfferOrders)
            .AsQueryable();

        
        var companies = await query.OrderBy(c => c.Name).ToListAsync();

        var result = companies.Select(c => new CompanyResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Phone = c.Phone,
            OfferOrdersCount = c.OfferOrders.Count
        });

        return new ApiResponse<IEnumerable<CompanyResponseDto>>(result, "تم جلب قائمة الشركات بنجاح", 200, true);
    }

    public async Task<ApiResponse<CompanyResponseDto>> GetCompanyByIdAsync(int id)
    {
        var company = await _context.Companies
            .Include(c => c.OfferOrders)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (company == null)
        {
            return new ApiResponse<CompanyResponseDto>(null!, "الشركة غير موجودة", 404, false);
        }

        var result = new CompanyResponseDto
        {
            Id = company.Id,
            Name = company.Name,
            Phone = company.Phone,
            OfferOrdersCount = company.OfferOrders.Count
        };

        return new ApiResponse<CompanyResponseDto>(result, "تم جلب بيانات الشركة بنجاح", 200, true);
    }

    public async Task<ApiResponse<CompanyResponseDto>> CreateCompanyAsync(UpsertCompanyDto dto)
    {
        var company = new Company
        {
            Name = dto.Name,
            Phone = dto.Phone
        };

        _context.Companies.Add(company);
        await _context.SaveChangesAsync();

        var result = new CompanyResponseDto
        {
            Id = company.Id,
            Name = company.Name,
            Phone = company.Phone,
            OfferOrdersCount = 0
        };

        return new ApiResponse<CompanyResponseDto>(result, "تم إضافة الشركة بنجاح", 201, true);
    }

    public async Task<ApiResponse<bool>> UpdateCompanyAsync(int id, UpsertCompanyDto dto)
    {
        var company = await _context.Companies.FindAsync(id);

        if (company == null)
        {
            return new ApiResponse<bool>(false, "الشركة غير موجودة", 404, false);
        }

        company.Name = dto.Name;
        company.Phone = dto.Phone;

        _context.Companies.Update(company);
        await _context.SaveChangesAsync();

        return new ApiResponse<bool>(true, "تم تعديل بيانات الشركة بنجاح", 200, true);
    }

    public async Task<ApiResponse<bool>> DeleteCompanyAsync(int id)
    {
        var company = await _context.Companies
            .Include(c => c.OfferOrders)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (company == null)
        {
            return new ApiResponse<bool>(false, "الشركة غير موجودة", 404, false);
        }

        if (company.OfferOrders.Any())
        {
            return new ApiResponse<bool>(false, "لا يمكن حذف هذه الشركة لوجود أوردرات مرتبطة بها", 400, false);
        }

        _context.Companies.Remove(company);
        await _context.SaveChangesAsync();

        return new ApiResponse<bool>(true, "تم حذف الشركة بنجاح", 200, true);
    }
}