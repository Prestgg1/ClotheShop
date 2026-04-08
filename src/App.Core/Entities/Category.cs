using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities.Common;

namespace App.Core.Entities;

public class Category : AuditableEntity
{

    public string Name { get; set; } = null!;
    public Product[]? Product {  get; set; }
 
}
