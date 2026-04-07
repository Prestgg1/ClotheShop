using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Core.Entities.Common
{
    public class AuditableEntity : BaseEntity
    {
        public DateTime? CreateOn { get; set; }
        public Guid? CreateById { get; set; }
        public DateTime? UpdateOn { get; set; }
        public Guid? UpdateById { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsActive {  get; set; } = true;
    }
}
