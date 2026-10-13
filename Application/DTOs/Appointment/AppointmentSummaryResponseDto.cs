using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Appointment
{
    public class AppointmentSummaryResponseDto
    {
        public int Id { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string ClinicName { get; set; } = string.Empty;
        public VisitType? VisitType { get; set; }

        public int QueueNumber { get; set; }
        public AppointmentStatus Status { get; set; }
        public DateOnly AppointmentDate { get; set; }

        public PaymentMethod? PaymentMethod { get; set; }
    }
}
