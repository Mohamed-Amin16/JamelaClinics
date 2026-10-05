using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class DoctorSchedule
    {
        public int Id { get; set; }

        public required string DoctorId { get; set; }
        public  Doctor Doctor { get; set; } = null!;
        public DateOnly Date { get; set; }
        public required string DayName { get; set; }
        public int DoctorClinicId { get; set; }
        public DoctorClinic DoctorClinic { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}