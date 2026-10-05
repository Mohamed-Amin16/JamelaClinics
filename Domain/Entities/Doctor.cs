using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Doctor
    {
        public required string UserId { get; set; } 
        public required User User { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<DoctorClinic> DoctorClinics { get; set; } = new List<DoctorClinic>();
        public  ICollection<DoctorWalletTransaction> WalletTransactions { get; set; } = new List<DoctorWalletTransaction>();
        public ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
