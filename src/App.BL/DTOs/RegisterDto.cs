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
        public string Username { get; set; }
        [Required(ErrorMessage = "Email boş ola bilməz")]
        [EmailAddress(ErrorMessage = "Düzgün email formatı daxil edin")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required(ErrorMessage = "Şifrə mütləq daxil edilməlidir")]
        [DataType(DataType.Password)] // Bu, sahənin şifrə tipli olduğunu bildirir
        [StringLength(20, MinimumLength = 6, ErrorMessage = "Şifrə 6-20 simvol arası olmalıdır")]
        public string Password { get; set; }
    }
}
