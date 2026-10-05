using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Clinic
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public ICollection<DoctorClinic> DoctorClinics { get; set; } = new List<DoctorClinic>();

    }
}
