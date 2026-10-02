using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.OfferOrder
{
    public class CreateOfferOrderDto
    {
        public string Title { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; } 
    }
}
