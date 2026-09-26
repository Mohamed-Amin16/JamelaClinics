using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class UserLoginLog
    {
        public int Id { get; set; }
        public string UserId { get; set; }=null!;
        public User User { get; set; } = null!;
        public string Username { get; set; } = string.Empty;
        public string Roles { get; set; } = string.Empty;   
        public DateTime LoginTime { get; set; } 
        public string? DeviceInfo { get; set; }
        public bool IsSuccessful { get; set; } 
        public string? FailureReason { get; set; }
    }
}
