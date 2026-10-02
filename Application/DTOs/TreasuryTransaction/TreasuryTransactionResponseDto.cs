using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.TreasuryTransaction
{
    public class TreasuryTransactionResponseDto
    {
        public int Id { get; set; }
        public TransactionType Type { get; set; }
        public string TypeName => Type.ToString(); 
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public int? AppointmentId { get; set; }
        public int? DoctorWalletTransactionId { get; set; }
        public int? OfferOrderId { get; set; }
        public string? UserName { get; set; } 
        public DateTime CreatedAt { get; set; }
    }
}
