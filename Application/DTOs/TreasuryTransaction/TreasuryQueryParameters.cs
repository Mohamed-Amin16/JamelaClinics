using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.TreasuryTransaction
{
    public class TreasuryQueryParameters : PaginationParams 
    {
        public TransactionType? Type { get; set; } 
        public TreasuryPeriod? Period { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? DateTo { get; set; }
    }
}
