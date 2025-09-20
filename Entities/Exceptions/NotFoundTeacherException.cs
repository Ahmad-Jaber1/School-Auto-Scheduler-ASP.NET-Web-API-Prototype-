using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Exceptions
{
    public class NotFoundTeacherException: Exception , INotFoundException
    {
        public NotFoundTeacherException(string message) :base(message) { }
    }
}
