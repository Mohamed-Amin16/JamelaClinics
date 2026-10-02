using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.SpecialOffer
{
    public class CreateSpecialOfferDto
    {
        public required string Title { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal OfferPrice { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
