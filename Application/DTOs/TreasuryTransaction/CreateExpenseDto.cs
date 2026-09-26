using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.TreasuryTransaction
{
    public class CreateExpenseDto
    {
        public required decimal Amount { get; set; }

        public required string Description { get; set; } = string.Empty;
    }
}
