using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Employees
{
    public class UpdateEmployeeDto
    {
        public required string UserId { get; set; }
         public required string FullName { get; set; }

        public bool IsActive { get; set; }
    }
}
