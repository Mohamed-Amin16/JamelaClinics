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
        public string VisitType { get; set; } = string.Empty;
        public int QueueNumber { get; set; }
        public string AppointmentDate { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        // البيانات المالية وأدوات الموعد
        public decimal ConsultationFee { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalPaidAmount { get; set; }
        public decimal TotalMaterialsCost { get; set; }
        public decimal NetAppointmentAmount { get; set; }
        public decimal DoctorPercentage { get; set; }
        public decimal CenterPercentage { get; set; }
        public decimal DoctorEarnings { get; set; }
        public decimal CenterEarnings { get; set; }

        public IEnumerable<AppointmentMaterialItemDto> Materials { get; set; } = new List<AppointmentMaterialItemDto>();
    }

    public class AppointmentMaterialItemDto
    {
        public int AppointmentMaterialId { get; set; }
        public int MaterialId { get; set; }
        public string MaterialName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPriceAtUsage { get; set; }
        public decimal TotalPrice => Quantity * UnitPriceAtUsage;
    }
}
