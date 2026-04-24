using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Core.Entities
{
    public class UserSession
    {
        public Guid Id { get; set; } 
        public Guid UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string? UserAgent { get; set; } 
        public string? IpAddress { get; set; }
    }
}
