using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.OfferOrder
{
    public class OfferOrderResponseDto
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty; // لو حابب تعرض اسم الموظف
        public DateTime CreatedAt { get; set; }
        public int? TreasuryTransactionId { get; set; }
    }
}
