using Baubit.Traceability.Reasons;
using System.Collections.Generic;

namespace Baubit.Traceability.Successes
{
    public abstract class Success : Reason, ISuccess
    {
        protected Success(string message, Dictionary<string, object> metadata) : base(message, metadata)
        {
        }
        protected Success() : this(string.Empty, new Dictionary<string, object>())
        {
            
        }
    }
}
