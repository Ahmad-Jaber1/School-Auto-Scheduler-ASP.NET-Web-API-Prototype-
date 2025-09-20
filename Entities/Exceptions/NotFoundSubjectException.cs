using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Exceptions
{
    public class NotFoundSubjectException : Exception , INotFoundException
    {
        public NotFoundSubjectException(string message):base(message) { }
    }
}
