using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.DoctorSchedules
{
    public class DoctorScheduleResponseDto
    {
        public int Id { get; set; }
        public required string DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public required string DayName { get; set; }
        public int ClinicId { get; set; }
        public string ClinicName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int AppointmentsCount { get; set; }
    }
    public class DoctorScheduleDayResponseDto: DoctorScheduleResponseDto
    {
        //public string ClinicName { get; set; } = string.Empty;
    }
}
