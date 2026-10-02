using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.AppointmentMaterial
{
    public class AppointmentMaterialDetailsDto
    {
        public int Id { get; set; }
        public int MaterialId { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPriceAtUsage { get; set; }
        public decimal TotalPrice => Quantity * UnitPriceAtUsage; 
    }
}
