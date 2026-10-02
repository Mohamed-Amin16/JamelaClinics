using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.SpecialOfferBooking
{
    public class CreateAppointmentFromOfferDto
    {
        public int BookingId { get; set; }
        public required string DoctorId { get; set; }
        
        public int DoctorScheduleId { get; set; }
        public VisitType VisitType { get; set; } = VisitType.NewConsultation;

    }
}
