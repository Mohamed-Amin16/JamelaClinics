using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Auth
{
    public class AdminChangePasswordDto
    {
        public string TargetUserId { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}
