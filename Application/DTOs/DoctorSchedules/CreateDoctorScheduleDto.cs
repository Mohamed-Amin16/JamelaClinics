using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.DoctorSchedules
{
    public class CreateDoctorScheduleDto
    {
        public required string DoctorId { get; set; }
        public int DoctorClinicId { get; set; }
        public DateOnly Date { get; set; }
    }
}
