using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TreasuryTransaction
    {
        public int Id { get; set; }

        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        
        public string Description { get; set; } = string.Empty;

        public int? AppointmentId { get; set; }
        public virtual Appointment? Appointment { get; set; }
        public string? UserId { get; set; }
        public User? User { get; set; }
        public int? OfferOrderId { get; set; }
        public OfferOrder? OfferOrder { get; set; }
        public DateTime CreatedAt { get; set; }
        public  DoctorWalletTransaction? DoctorWalletTransaction { get; set; }
    }

    
}

