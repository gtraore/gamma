using System;
using System.Runtime.Serialization;

namespace Gamma.Business.Models.Exceptions
{
    public class ExistingAccountException : Exception
    {
        public ExistingAccountException()
        {
        }

        public ExistingAccountException(string message) : base(message)
        {
        }

        public ExistingAccountException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected ExistingAccountException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
