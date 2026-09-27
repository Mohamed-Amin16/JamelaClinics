using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Material
{
    public class UpdateMaterialDto : CreateMaterialDto
    {
        public required int Id { get; set; }
    }
}
