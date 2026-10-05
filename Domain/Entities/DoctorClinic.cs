using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class DoctorClinic
    {
        public int Id { get; set; }

        public required string DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = null!;

        public decimal DoctorPercentage { get; set; }
        public decimal CenterPercentage { get; set; }

        public bool IsActive { get; set; } = true;
        public ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
