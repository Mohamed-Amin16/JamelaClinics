using Application.DTOs.SpecialOfferBooking;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface ISpecialOfferBookingService
    {
        Task<ApiResponse<SpecialOfferBookingResponseDto>> CreateBookingAsync(CreateSpecialOfferBookingDto dto, string employeeId);
        //Task<ApiResponse<SpecialOfferBookingResponseDto>> GetBookingByIdAsync(int id);
        Task<ApiResponse<IEnumerable<SpecialOfferBookingResponseDto>>> GetAllBookingsAsync();
        Task<ApiResponse<SpecialOfferBookingResponseDto>> UpdateBookingAsync(UpdateSpecialOfferBookingDto dto, string employeeId);
        Task<ApiResponse<bool>> DeleteBookingAsync(int id);
        Task<ApiResponse<bool>> CreateAppointmentFromSpecialOfferAsync(CreateAppointmentFromOfferDto dto, string userId);


    }
}
