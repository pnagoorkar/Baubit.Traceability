using Baubit.Traceability.Errors;
using System;
using System.Collections.Generic;

namespace Baubit.Traceability
{
    /// <summary>An error produced from a caught exception.</summary>
    public class ExceptionalError : Error
    {
        public Exception Exception { get; }

        public ExceptionalError(Exception exception) : this(exception?.Message, exception)
        {
        }

        public ExceptionalError(string message, Exception exception) : base(new List<IError>(), message, new Dictionary<string, object>())
        {
            Exception = exception ?? throw new ArgumentNullException(nameof(exception));
        }
    }
}
