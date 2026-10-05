using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.DoctorClinic
{
    public class DoctorClinicResponseDto
    {
        public int Id { get; set; }
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public int ClinicId { get; set; }
        public string ClinicName { get; set; } = string.Empty;
        public decimal DoctorPercentage { get; set; }
        public decimal CenterPercentage { get; set; }
        public bool IsActive { get; set; }
    }
}
