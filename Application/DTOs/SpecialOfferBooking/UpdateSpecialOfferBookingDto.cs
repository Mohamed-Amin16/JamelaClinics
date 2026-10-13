using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.SpecialOfferBooking
{
    
    public class UpdateSpecialOfferBookingDto
    {
        public int Id { get; set; }
        public required string PatientName { get; set; }
        public required string PatientPhoneNumber { get; set; }
        public string PatientAddress { get; set; } = string.Empty;
        public int SpecialOfferId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
    }
}
