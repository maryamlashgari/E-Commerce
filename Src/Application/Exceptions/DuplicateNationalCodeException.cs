using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    public class DuplicateNationalCodeException:Exception
    {
        public DuplicateNationalCodeException()
        {
        }
        public DuplicateNationalCodeException(string? message):base(message) 
        {
        }
    }
}
