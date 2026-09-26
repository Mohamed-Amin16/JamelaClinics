using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Doctors
{
    public class UpdateDoctorDto
    {
        public required string UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        
        public int ClinicId { get; set; }
        public decimal DoctorPercentage { get; set; }
        public bool IsActive { get; set; }
    }
}
