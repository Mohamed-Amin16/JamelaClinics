using Domain.Enums;

namespace Application.DTOs.Appointment
{
    public class AppointmentResponseDto
    {
        public int Id { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientPhoneNumber { get; set; } = string.Empty;
        public string PatientAddress { get; set; } = string.Empty;
        public string ClinicName { get; set; } = string.Empty;


        public int QueueNumber { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public DateTime CreatedAt { get; set; }

        public int DoctorScheduleId { get; set; }
        public string DoctorName { get; set; } = string.Empty;

        public string EmployeeName { get; set; } = string.Empty;

        public AppointmentStatus Status { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public string PaymentMethodText { get; set; } = string.Empty;
        public decimal ConsultationFee { get; set; }

        public decimal DiscountAmount { get; set; }
        public decimal DoctorPercentage { get; set; }
        public decimal CenterPercentage { get; set; }
        public decimal DoctorEarnings { get; set; }
        public decimal CenterEarnings { get; set; }
        public decimal TotalMaterialsCost { get; set; }
        public string? MaterialsDescription { get; set; }
        public decimal NetAppointmentAmount { get; set; }
        public decimal FinalPaidAmount => ConsultationFee - DiscountAmount;
        public string CancelledByEmployeeName { get; set; } = string.Empty;
    }
}
