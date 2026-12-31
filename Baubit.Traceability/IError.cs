using System.Collections.Generic;

namespace Baubit.Traceability
{
    /// <summary>A reason that marks a result as failed.</summary>
    public interface IError : IReason
    {
        /// <summary>Underlying errors that caused this error.</summary>
        List<IError> Reasons { get; }
    }
}
