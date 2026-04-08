using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.BL.DTOs
{
    public class OrderDto
    {
        public int Count { get; set; }
        public Guid ProductId { get; set; }
    }
}
