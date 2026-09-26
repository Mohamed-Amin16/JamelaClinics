using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Auth
{
    namespace Application.DTOs.Auth
    {
        public class DoctorRegisterResponseDto
        {
            public int DoctorId { get; set; }
            public int ClinicId { get; set; }
            public string ClinicName { get; set; } = string.Empty;
            public string Username { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
        }
    }
}
