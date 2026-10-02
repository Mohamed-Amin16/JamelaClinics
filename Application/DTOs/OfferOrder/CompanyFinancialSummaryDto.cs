using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.OfferOrder
{
    public class CompanyFinancialSummaryDto
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public int TotalOrdersCount { get; set; }     
        public decimal TotalOrdersAmount { get; set; }
        public decimal TotalPaidAmount { get; set; }  
        public decimal TotalRemainingAmount { get; set; }
    }
}
