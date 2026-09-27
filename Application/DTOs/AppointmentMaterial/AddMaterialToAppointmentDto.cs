using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.AppointmentMaterial
{
    public class AddMaterialToAppointmentDto
    {
        public required int AppointmentId { get; set; }

        public required int MaterialId { get; set; }

        public required int Quantity { get; set; } = 1;
    }
}
