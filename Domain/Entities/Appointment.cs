using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
        public class Appointment
        {
            public int Id { get; set; }

            public required string PatientName { get; set; }
            public required string PatientPhoneNumber { get; set; }
            public string PatientAddress { get; set; } = string.Empty;

            
            public int DoctorScheduleId { get; set; }
            public DoctorSchedule DoctorSchedule { get; set; }

            public required string EmployeeId { get; set; }
            public Employee Employee { get; set; }
            public string? CancelledByEmployeeId { get; set; }
            public Employee? CancelledByEmployee { get; set; }
            public DateOnly AppointmentDate { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.Now;
            public required string DoctorId { get; set; }
            public Doctor Doctor { get; set; }

            public int DoctorClinicId { get; set; } 
            public DoctorClinic DoctorClinic { get; set; } = null!;

            public AppointmentStatus Status { get; set; }
            public int QueueNumber { get; set; }
            public decimal ConsultationFee { get; set; }

            public decimal TotalMaterialsCost { get; set; } = 0m;
            public string? MaterialsDescription { get; set; }
            public decimal NetAppointmentAmount { get; set; } = 0m;
            public decimal DoctorPercentage { get; set; }
            public decimal CenterPercentage { get; set; }
            public decimal DoctorEarnings { get; set; }
            public decimal CenterEarnings { get; set; }
            public decimal DiscountAmount { get; set; } = 0m;

            public PaymentMethod? PaymentMethod { get; set; }
            public TreasuryTransaction? TreasuryTransaction { get; set; }
            public DoctorWalletTransaction? DoctorWalletTransaction { get; set; }
            public SpecialOfferBooking? SpecialOfferBooking { get; set; }
        }
    }
