using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.DoctorWalletTransaction
{
    public class DoctorWalletTransactionDto
    {
        public int Id { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public WalletTransactionType Type { get; set; }
        public string TypeName => Type.ToString(); 
        public decimal Amount { get; set; }
        public int? AppointmentId { get; set; }
        public string? EmployeeName { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
