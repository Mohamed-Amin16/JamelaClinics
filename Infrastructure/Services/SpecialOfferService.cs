using Application.DTOs.SpecialOffer;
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
    public class SpecialOfferService : ISpecialOfferService
    {
        private readonly ApplicationDbContext _context;

        public SpecialOfferService(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. إنشاء عرض جديد
        public async Task<ApiResponse<SpecialOfferResponseDto>> CreateSpecialOfferAsync(CreateSpecialOfferDto dto)
        {
            var specialOffer = new SpecialOffer
            {
                Title = dto.Title,
                Description = dto.Description,
                OfferPrice = dto.OfferPrice,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsActive = true
            };

            await _context.SpecialOffers.AddAsync(specialOffer);
            await _context.SaveChangesAsync();

            var responseDto = new SpecialOfferResponseDto
            {
                Id = specialOffer.Id,
                Title = specialOffer.Title,
                Description = specialOffer.Description,
                OfferPrice = specialOffer.OfferPrice,
                IsActive = specialOffer.IsActive,
                StartDate = specialOffer.StartDate,
                EndDate = specialOffer.EndDate
            };

            return new ApiResponse<SpecialOfferResponseDto>(responseDto, "تم إنشاء العرض بنجاح.", 200, true);
        }

        public async Task<ApiResponse<SpecialOfferResponseDto>> GetSpecialOfferByIdAsync(int id)
        {
            var offer = await _context.SpecialOffers
                .FirstOrDefaultAsync(o => o.Id == id);

            if (offer == null)
                return new ApiResponse<SpecialOfferResponseDto>("العرض غير موجود.", 404, false);

            var responseDto = new SpecialOfferResponseDto
            {
                Id = offer.Id,
                Title = offer.Title,
                Description = offer.Description,
                OfferPrice = offer.OfferPrice,
                IsActive = offer.IsActive,
                StartDate = offer.StartDate,
                EndDate = offer.EndDate
            };

            return new ApiResponse<SpecialOfferResponseDto>(responseDto, "تم جلب تفاصيل العرض بنجاح.", 200, true);
        }

        public async Task<ApiResponse<IEnumerable<SpecialOfferResponseDto>>> GetAllSpecialOffersAsync(bool? onlyActive = null)
        {
            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptCurrentTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);

            var query = _context.SpecialOffers.AsQueryable();

            if (onlyActive == true)
            {
                // العروض النشطة والتي لم ينتهي وقتها بعد
                query = query.Where(o => o.IsActive && o.EndDate >= egyptCurrentTime);
            }
            else if (onlyActive == false)
            {
                // العروض غير النشطة أو التي انتهى تاريخ صلاحيتها
                query = query.Where(o => !o.IsActive || o.EndDate < egyptCurrentTime);
            }

            var offers = await query
                .Select(o => new SpecialOfferResponseDto
                {
                    Id = o.Id,
                    Title = o.Title,
                    Description = o.Description,
                    OfferPrice = o.OfferPrice,
                    IsActive = o.IsActive,
                    StartDate = o.StartDate,
                    EndDate = o.EndDate
                })
                .ToListAsync();

            return new ApiResponse<IEnumerable<SpecialOfferResponseDto>>(offers, "تم جلب العروض بنجاح.", 200, true);
        }

        public async Task<ApiResponse<SpecialOfferResponseDto>> UpdateSpecialOfferAsync(UpdateSpecialOfferDto dto)
        {
            var offer = await _context.SpecialOffers
                .FirstOrDefaultAsync(o => o.Id == dto.Id);

            if (offer == null)
                return new ApiResponse<SpecialOfferResponseDto>("العرض غير موجود.", 404, false);

            offer.Title = dto.Title;
            offer.Description = dto.Description;
            offer.OfferPrice = dto.OfferPrice;
            offer.IsActive = dto.IsActive;
            offer.StartDate = dto.StartDate;
            offer.EndDate = dto.EndDate;

            _context.SpecialOffers.Update(offer);
            await _context.SaveChangesAsync();

            var responseDto = new SpecialOfferResponseDto
            {
                Id = offer.Id,
                Title = offer.Title,
                Description = offer.Description,
                OfferPrice = offer.OfferPrice,
                IsActive = offer.IsActive,
                StartDate = offer.StartDate,
                EndDate = offer.EndDate
            };

            return new ApiResponse<SpecialOfferResponseDto>(responseDto, "تم تعديل العرض بنجاح.", 200, true);
        }

        public async Task<ApiResponse<bool>> DeleteSpecialOfferAsync(int id)
        {
            var offer = await _context.SpecialOffers
                .Include(o => o.Bookings)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (offer == null)
                return new ApiResponse<bool>("العرض غير موجود.", 404, false);

            if (offer.Bookings.Any())
                return new ApiResponse<bool>("لا يمكن حذف هذا العرض لوجود حوزات سابقة مرتبطة به.", 400, false);

            _context.SpecialOffers.Remove(offer);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "تم حذف العرض بنجاح.", 200, true);
        }

        public async Task<ApiResponse<bool>> ToggleSpecialOfferStatusAsync(int id)
        {
            var offer = await _context.SpecialOffers
                .FirstOrDefaultAsync(o => o.Id == id);

            if (offer == null)
                return new ApiResponse<bool>("العرض غير موجود.", 404, false);

            // تبديل الحالة الحالية عكس ما كانت عليه
            offer.IsActive = !offer.IsActive;

            _context.SpecialOffers.Update(offer);
            await _context.SaveChangesAsync();

            string statusMessage = offer.IsActive ? "تفعيل" : "إيقاف تفعيل";
            return new ApiResponse<bool>(true, $"تم {statusMessage} العرض بنجاح.", 200, true);
        }

        public async Task<ApiResponse<SpecialOfferReportDto>> GetSpecialOfferReportByIdAsync(int offerId)
        {
            var offer = await _context.SpecialOffers
                .Include(o => o.Bookings)
                    .ThenInclude(b => b.Employee)
                        .ThenInclude(e => e.User)
                .FirstOrDefaultAsync(o => o.Id == offerId);

            if (offer == null)
                return new ApiResponse<SpecialOfferReportDto>("العرض المطلوب غير موجود.", 404, false);

            var report = new SpecialOfferReportDto
            {
                OfferId = offer.Id,
                Title = offer.Title,
                OfferPrice = offer.OfferPrice,
                IsActive = offer.IsActive,
                TotalBookingsCount = offer.Bookings.Count,
                TotalRevenue = offer.Bookings.Sum(b => b.PaidAmount),
                Bookings = offer.Bookings.Select(b => new OfferBookingDetailsDto
                {
                    BookingId = b.Id,
                    PatientName = b.PatientName,
                    PatientPhoneNumber = b.PatientPhoneNumber,
                    PatientAddress = b.PatientAddress,
                    PaidAmount = b.PaidAmount,
                    IsRedeemed = b.IsRedeemed,
                    PaymentMethod = b.PaymentMethod,
                    CreatedByEmployeeName = b.Employee != null && b.Employee.User != null ? b.Employee.User.FullName : "غير معروف",
                    CreatedAt = b.CreatedAt
                }).ToList()
            };

            return new ApiResponse<SpecialOfferReportDto>(report, "تم جلب تقرير العرض والإحصائيات بنجاح.", 200, true);
        }
    }
}