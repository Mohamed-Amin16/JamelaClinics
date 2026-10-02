using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Employee
    {
        public required string UserId { get; set; }
        public required User User { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Appointment> CreatedAppointments { get; set; } = new List<Appointment>();
        public ICollection<Appointment> CancelledAppointments { get; set; } = new List<Appointment>();
        public  ICollection<DoctorWalletTransaction> WalletTransactions { get; set; } = new List<DoctorWalletTransaction>();
        public ICollection<SpecialOfferBooking> SpecialOfferBookings { get; set; } = new List<SpecialOfferBooking>();
        public ICollection<OfferOrder> OfferOrders { get; set; } = new List<OfferOrder>();
    }
}
