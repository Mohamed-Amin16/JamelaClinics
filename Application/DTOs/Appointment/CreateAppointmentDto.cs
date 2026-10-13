using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Appointment
{
    public class CreateAppointmentDto
    {
        public required string PatientName { get; set; }

        public required string PatientPhoneNumber { get; set; }
        public string PatientAddress { get; set; } = string.Empty;

        public int DoctorClinicId { get; set; }

        public int DoctorScheduleId { get; set; }

        public decimal ConsultationFee { get; set; }
        public decimal DiscountAmount { get; set; } = 0m;
        public bool IsPaid { get; set; }

        public PaymentMethod? PaymentMethod { get; set; }
        public decimal TotalMaterialsCost { get; set; } = 0m;
        public string? MaterialsDescription { get; set; }
    }
}
