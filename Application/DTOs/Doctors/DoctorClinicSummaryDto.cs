using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Doctors
{
    public class DoctorClinicSummaryDto
    {
        public int ClinicId { get; set; }
        public string ClinicName { get; set; } = string.Empty;
        public decimal DoctorPercentage { get; set; }
        public decimal CenterPercentage { get; set; }
    }
}
