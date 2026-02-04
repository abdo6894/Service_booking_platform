using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Exceptions
{
    public class DataAccessException : Exception
    {
        public DataAccessException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public DataAccessException(int entityId, string entityType)
            : base($"{entityType} with ID {entityId} was not found.")
        {
        }

        public DataAccessException(string propertyName, object propertyValue, string entityType)
            : base($"{entityType} with {propertyName} '{propertyValue}' already exists.")
        {
        }

        public DataAccessException(string message)
            : base(message)
        {
        }
    }
}