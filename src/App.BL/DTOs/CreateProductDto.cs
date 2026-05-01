using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities;
using Microsoft.AspNetCore.Http;

namespace App.BL.DTOs
{
    public class CreateProductDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string About { get; set; }
        public IFormFile ImgUrl { get; set; }
        public Guid CategoryId { get; set; }

    }
}
