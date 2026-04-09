using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.BL.Exceptions
{
    public class NotFoundException<T>:Exception
    {
        public NotFoundException()
            : base("Axtarılan melumat tapılmadı.") { }

        public NotFoundException(string message)
            : base(message) { }

        public NotFoundException(Guid id)
            : base($"ID-si {id} olan melumat bazada mövcud deyil.") { }
    }
}
