using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities;

namespace App.BL.DTOs
{
    public class ProductDto
    {
        public string Title { get; set; }
        public int Stock {  get; set; }
        public double Price { get; set; }
        public string About { get; set; }
        public Guid CategoryId { get; set; }
   
    }
}
