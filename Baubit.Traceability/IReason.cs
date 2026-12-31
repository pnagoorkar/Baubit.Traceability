using System;
using System.Collections.Generic;

namespace Baubit.Traceability
{
    /// <summary>A message describing why a result is in its current state.</summary>
    public interface IReason
    {
        string Message { get; }
        DateTime CreationTime { get; }
        Dictionary<string, object> Metadata { get; }
    }
}
