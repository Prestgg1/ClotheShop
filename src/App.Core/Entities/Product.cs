using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities.Common;

namespace App.Core.Entities;

public class Product:AuditableEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } 
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string About { get; set; }
    public string ImgUrl { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; }

 
}
