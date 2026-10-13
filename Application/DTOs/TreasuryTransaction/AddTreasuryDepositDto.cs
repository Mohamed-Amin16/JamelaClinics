using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.TreasuryTransaction
{
    public class AddTreasuryDepositDto
    {
        public decimal Amount { get; set; }
        public required string Description { get; set; }
    }
}
