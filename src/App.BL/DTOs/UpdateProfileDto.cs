using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
namespace App.BL.DTOs
{
    public class UpdateProfileDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
