using Application.DTOs.Company;
using Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICompanyService
{
    Task<ApiResponse<IEnumerable<CompanyResponseDto>>> GetAllCompaniesAsync();
    Task<ApiResponse<CompanyResponseDto>> GetCompanyByIdAsync(int id);
    Task<ApiResponse<CompanyResponseDto>> CreateCompanyAsync(UpsertCompanyDto dto);
    Task<ApiResponse<bool>> UpdateCompanyAsync(int id, UpsertCompanyDto dto);
    Task<ApiResponse<bool>> DeleteCompanyAsync(int id);
}