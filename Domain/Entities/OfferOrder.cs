using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class OfferOrder
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        public decimal TotalAmount { get; set; }      // إجمالي المبلغ المتفق عليه مع الشركة
        public decimal PaidAmount { get; set; }       // المبلغ المدفوع
        public decimal RemainingAmount { get; set; }  // المبلغ المتبقي (محسوب تلقائياً)

        public required string EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public ICollection<TreasuryTransaction> TreasuryTransactions { get; set; } = new HashSet<TreasuryTransaction>();
    }
}
