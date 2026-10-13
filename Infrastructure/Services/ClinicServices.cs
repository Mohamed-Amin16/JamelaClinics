using Application.DTOs.Clinics;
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
    public class ClinicServices : IClinicServices
    {
        private readonly ApplicationDbContext _context;
        
        public ClinicServices(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ApiResponse<ClinicResponseDto>> CreateClinicAsync(CreateClinicDto dto)
        {
            
            var clinic = new Clinic
            {
                Name = dto.Name,
            };

            await _context.Clinics.AddAsync(clinic);
            await _context.SaveChangesAsync();

            var responseDto = new ClinicResponseDto
            {
                Id = clinic.Id,
                Name = clinic.Name,
            };

            return new ApiResponse<ClinicResponseDto>(responseDto, "Clinic created successfully.", 200, true);
        }

        public async Task<ApiResponse<IEnumerable<ClinicResponseDto>>> GetAllClinicsAsync()
        {
            var clinics = await _context.Clinics
                .AsNoTracking()
                .Select(clinic => new ClinicResponseDto
                {
                    Id = clinic.Id,
                    Name = clinic.Name,
                })
                .ToListAsync();

            return new ApiResponse<IEnumerable<ClinicResponseDto>>(clinics, "Clinics retrieved successfully.", 200, true);
        }


        public async Task<ApiResponse<ClinicResponseDto>> GetClinicByIdAsync(int id)
        {
            var clinicDto = await _context.Clinics
                .AsNoTracking() 
                .Where(c => c.Id == id)
                .Select(c => new ClinicResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                })
                .FirstOrDefaultAsync();

            if (clinicDto == null)
            {
                return new ApiResponse<ClinicResponseDto>("Clinic not found.", 404, false);
            }

            return new ApiResponse<ClinicResponseDto>(clinicDto, "Clinic retrieved successfully.", 200, true);
        }
        public async Task<ApiResponse<ClinicResponseDto>> UpdateClinicAsync(int id, UpdateClinicDto updateClinicDto)
        {
            var clinic = await _context.Clinics.FindAsync(id);
            if (clinic == null)
            {
                return new ApiResponse<ClinicResponseDto>("Clinic not found.", 404, false);
            }

            clinic.Name = updateClinicDto.Name;
            
            _context.Clinics.Update(clinic);
            await _context.SaveChangesAsync();

            var responseDto = new ClinicResponseDto
            {
                Id = clinic.Id,
                Name = clinic.Name,
            };

            return new ApiResponse<ClinicResponseDto>(responseDto, "Clinic updated successfully.", 200, true);
        }

        public async Task<ApiResponse<bool>> DeleteClinicAsync(int id)
        {
            var clinic = await _context.Clinics
                .Include(c => c.DoctorClinics) 
                .FirstOrDefaultAsync(c => c.Id == id);

            if (clinic == null)
            {
                return new ApiResponse<bool>("Clinic not found.", 404, false);
            }

            if (clinic.DoctorClinics != null && clinic.DoctorClinics.Any())
            {
                return new ApiResponse<bool>("Cannot delete this clinic because it is associated with doctors.", 400, false);
            }

            _context.Clinics.Remove(clinic);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Clinic deleted successfully.", 200, true);
        }
    }
}
