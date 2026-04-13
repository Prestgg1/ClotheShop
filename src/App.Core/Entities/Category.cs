using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities.Common;

namespace App.Core.Entities;

public class Category : AuditableEntity
{

    public Guid Id { get; set; }
    public string Name { get; set; }

    public List<Product> Products { get; set; }

}
