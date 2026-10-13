using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.SpecialOfferBooking
{
    public class SpecialOfferBookingResponseDto
    {
        public int Id { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientPhoneNumber { get; set; } = string.Empty;
        public string PatientAddress { get; set; } = string.Empty;
        public int SpecialOfferId { get; set; }
        public string SpecialOfferTitle { get; set; } = string.Empty;
        public decimal PaidAmount { get; set; }
        public bool IsRedeemed { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public int? AppointmentId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
