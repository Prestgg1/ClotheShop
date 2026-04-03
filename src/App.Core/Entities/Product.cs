using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities.Common;

namespace App.Core.Entities;

public class Product:AuditableEntity
{
    public string Titke {  get; set; }
    public double Price {  get; set; }
    public string About { get; set; }
    public Guid CategoryId {  get; set; }
    public Order[]? Order { get; set; }
}
