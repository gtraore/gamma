using System;
using System.Runtime.Serialization;

namespace Gamma.Data.Entities.Exceptions
{
    public class NoContextChangesException : Exception
    {
        public NoContextChangesException()
        {

        }

        public NoContextChangesException(string message) : base(message)
        {

        }

        public NoContextChangesException(string message, Exception innerException) : base(message, innerException)
        {

        }

        protected NoContextChangesException(SerializationInfo info, StreamingContext context) : base(info, context)
        {

        }
    }
}
