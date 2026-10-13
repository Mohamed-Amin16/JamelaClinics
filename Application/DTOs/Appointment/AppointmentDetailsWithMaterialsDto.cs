using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Appointment
{
    public class AppointmentDetailsWithMaterialsDto
    {
        public int Id { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientPhoneNumber { get; set; } = string.Empty;
        public string PatientAddress { get; set; } = string.Empty;
        public string ClinicName { get; set; } = string.Empty;
        public VisitType? VisitType { get; set; }

        public PaymentMethod? PaymentMethod { get; set; }
        public int QueueNumber { get; set; }
        public string AppointmentDate { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        public decimal ConsultationFee { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalPaidAmount { get; set; }
        public decimal TotalMaterialsCost { get; set; }
        public string ?MaterialsDescription { get; set; } = string.Empty;
        public decimal NetAppointmentAmount { get; set; }
        public decimal DoctorPercentage { get; set; }
        public decimal CenterPercentage { get; set; }
        public decimal DoctorEarnings { get; set; }
        public decimal CenterEarnings { get; set; }

    }

    
}
