using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.SpecialOffer
{
    public class SpecialOfferReportDto
    {
        public int OfferId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal OfferPrice { get; set; }
        public bool IsActive { get; set; }
        public int TotalBookingsCount { get; set; } // إجمالي عدد الأشخاص اللي حجزوا العرض
        public decimal TotalRevenue { get; set; } // إجمالي الفلوس اللي دخلت من العرض ده
        public List<OfferBookingDetailsDto> Bookings { get; set; } = new();
    }
    public class OfferBookingDetailsDto
    {
        public int BookingId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientPhoneNumber { get; set; } = string.Empty;
        public string PatientAddress { get; set; } = string.Empty;
        public decimal PaidAmount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public bool IsRedeemed { get; set; }
        public string CreatedByEmployeeName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
