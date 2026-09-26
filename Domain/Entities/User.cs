using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class User: IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public Doctor? Doctor { get; set; }
        public Employee? Employee { get; set; }
        public ICollection<UserLoginLog> LoginLogs { get; set; } = new List<UserLoginLog>();
        public ICollection<TreasuryTransaction> TreasuryTransactions { get; set; } = new List<TreasuryTransaction>();
    }
}
