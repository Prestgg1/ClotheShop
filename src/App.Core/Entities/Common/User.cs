using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Enums;

namespace App.Core.Entities.Common
{
    public class User:BaseEntity
    {
     
       
        
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Email { get; set; }
        public string? AvatarUrl { get; set; }
   
        public UserRole Role { get; set; }
    }
}
