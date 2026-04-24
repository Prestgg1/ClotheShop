using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Enums;

namespace App.Core.Entities.Common
{
    public class User:BaseEntity
    {
     
       
        
        public string Username { get; set; } = null!;
        [Required(ErrorMessage = "Şifrə mütləq daxil edilməlidir")]
        [DataType(DataType.Password)] // Bu, sahənin şifrə tipli olduğunu bildirir
        [StringLength(20, MinimumLength = 6, ErrorMessage = "Şifrə 6-20 simvol arası olmalıdır")]

        public string PasswordHash { get; set; } = null!;
        [Required(ErrorMessage = "Email boş ola bilməz")]
        [EmailAddress(ErrorMessage = "Düzgün email formatı daxil edin")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;
        public UserRole Role { get; set; } = UserRole.User;
    }
}
