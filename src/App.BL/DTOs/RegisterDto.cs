using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.BL.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Email ünvanı duzgun deyil ")]
        [EmailAddress(ErrorMessage = "Daxil edilən email formatı düzgün deyil.")]
        public required string Email { get; set; }
        [Required(ErrorMessage = "Şifrə boş qala bilməz. veyaxud sifre yalnisdir")]
        [DataType(DataType.Password)]   
        public required string Password { get; set; }
        public required string Username { get; set; }
    }
}
