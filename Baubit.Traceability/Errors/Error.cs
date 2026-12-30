using Baubit.Traceability.Reasons;
using System.Collections.Generic;

namespace Baubit.Traceability.Errors
{
    public abstract class Error : Reason, IError
    {
        public List<IError> Reasons { get; private set; } = new List<IError>();

        protected Error(List<IError> reasons,
                         string message,
                         Dictionary<string, object> metadata) : base(message, metadata)
        {
            Reasons = reasons ?? new List<IError>();
        }
        protected Error() : this(new List<IError>(), string.Empty, new Dictionary<string, object>())
        {

        }
    }
}
