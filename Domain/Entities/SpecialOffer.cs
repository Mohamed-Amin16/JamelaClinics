using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class SpecialOffer
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal OfferPrice { get; set; } 
        public bool IsActive { get; set; } = true;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public ICollection<SpecialOfferBooking> Bookings { get; set; } = new HashSet<SpecialOfferBooking>();
    }
}
