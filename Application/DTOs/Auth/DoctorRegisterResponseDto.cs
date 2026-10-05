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
            public string DoctorId { get; set; } = string.Empty;
            public string Username { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
        }
    }
}
