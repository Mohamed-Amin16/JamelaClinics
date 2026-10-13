using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Appointment
{
    public class AppointmentQueryParameters : PaginationParams

    {
        public AppointmentPeriod? Period { get; set; }

        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }

        public string? DoctorId { get; set; }
        public string? EmployeeId { get; set; }
        public int? DoctorScheduleId { get; set; }
        public int? ClinicId { get; set; }
        public AppointmentStatus? Status { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
    }
}
