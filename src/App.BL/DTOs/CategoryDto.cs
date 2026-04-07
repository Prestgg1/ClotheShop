using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities;

namespace App.BL.DTOs
{
    public class CategoryDto
    {
        public string Name { get; set; }
        public List<Product>? Products { get; set; }

    }
}
