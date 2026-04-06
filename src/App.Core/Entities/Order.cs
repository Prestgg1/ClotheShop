using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities.Common;

namespace App.Core.Entities;

public class Order:AuditableEntity
{

    public int Count {  get; set; }
    public Guid ProductId { get; set; }

}
