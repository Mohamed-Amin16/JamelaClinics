using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Auth
{
    public class RegisterDoctorDto
    {
        public required string Username { get; set; }
        public required string FullName { get; set; }
        public required string Password { get; set; }
        public int ClinicId { get; set; } = 0;
    }
}
