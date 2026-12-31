using System;
using System.Runtime.Serialization;

namespace Gamma.Data.Entities.Exceptions
{

    public class EntityCreationException : Exception
    {
        public EntityCreationException()
        {
        }

        public EntityCreationException(string message) : base(message)
        {
        }

        public EntityCreationException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected EntityCreationException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
