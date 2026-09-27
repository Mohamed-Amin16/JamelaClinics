using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Employees
{
    public class RegisterEmployeeDto
    {
        public required string Username { get; set; }
        public required string FullName { get; set; }
        public required string Password { get; set; } 
        public required string RoleName { get; set; }
        
    }
}
