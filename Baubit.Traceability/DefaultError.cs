using Baubit.Traceability.Errors;
using System.Collections.Generic;

namespace Baubit.Traceability
{
    /// <summary>A general-purpose error carrying a message.</summary>
    public class DefaultError : Error
    {
        public DefaultError(string message) : base(new List<IError>(), message, new Dictionary<string, object>())
        {
        }

        public DefaultError(string message, IError causedBy) : this(message)
        {
            if (causedBy != null) Reasons.Add(causedBy);
        }
    }
}
