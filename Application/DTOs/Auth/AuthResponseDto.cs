using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Auth
{
    public class AuthResponseDto
    {
        public required string Token { get; set; } 
        public required string Username { get; set; }
        public required string FullName { get; set; }
    }
}
