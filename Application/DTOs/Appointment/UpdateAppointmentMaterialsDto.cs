using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Appointment
{
    public class UpdateAppointmentMaterialsDto
    {
        public int AppointmentId { get; set; }
        public decimal TotalMaterialsCost { get; set; }
        public string? MaterialsDescription { get; set; }
    }
}
