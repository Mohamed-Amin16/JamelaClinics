using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class DoctorWalletTransaction
    {
        public int Id { get; set; }

        public required string DoctorId { get; set; } 
        public Doctor Doctor { get; set; }

        public WalletTransactionType Type { get; set; } 

        public decimal Amount { get; set; }

        public int? AppointmentId { get; set; }
        public  Appointment? Appointment { get; set; }

        public string? EmployeeId { get; set; } 
        public  Employee? Employee { get; set; }

        public required string Description { get; set; }

        public DateTime CreatedAt { get; set; }
        public int? TreasuryTransactionId { get; set; }
        public TreasuryTransaction? TreasuryTransaction { get; set; }
    }
}
