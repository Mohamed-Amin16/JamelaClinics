using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Company
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string Phone { get; set; } = string.Empty;

       public ICollection<OfferOrder> OfferOrders { get; set; } = new HashSet<OfferOrder>();
    }
}
