using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Clinics
{
    public class UpdateClinicDto
    {
        public required string Name { get; set; }
        
    }
}
