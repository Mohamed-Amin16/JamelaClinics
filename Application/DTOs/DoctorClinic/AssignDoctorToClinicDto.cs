using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.DoctorClinic
{
    public class AssignDoctorToClinicDto
    {
        public required string DoctorId { get; set; }
        public int ClinicId { get; set; }
        public decimal DoctorPercentage { get; set; }

    }
}
