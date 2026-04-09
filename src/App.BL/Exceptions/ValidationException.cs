using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.BL.Exceptions
{
    public class ValidationException<T>:BaseException
    {
        public IDictionary<string, string[]> Errors { get; }

        public ValidationException(IDictionary<string, string[]> errors)
            : base("Bir və ya bir neçə validasiya xətası baş verdi.", 422)
        {
            Errors = errors;
        }

        // Sadə tək mesajlı validasiya xətası üçün
        public ValidationException(string message)
            : base(message, 422) { }
    }
}

