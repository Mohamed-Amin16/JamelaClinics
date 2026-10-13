using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class SpecialOfferBooking
    {
        public int Id { get; set; }
        public required string PatientName { get; set; }
        public required string PatientPhoneNumber { get; set; }
        public string PatientAddress { get; set; } = string.Empty;

        public int SpecialOfferId { get; set; }
        public SpecialOffer SpecialOffer { get; set; }
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
        public decimal PaidAmount { get; set; }
        public bool IsRedeemed { get; set; } = false; 

        public required string EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public int? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
