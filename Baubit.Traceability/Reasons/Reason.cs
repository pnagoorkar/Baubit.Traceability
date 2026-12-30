using System;
using System.Collections.Generic;

namespace Baubit.Traceability.Reasons
{
    public abstract class Reason : IReason
    {
        public virtual string Message { get; private set; }
        public DateTime CreationTime { get; private set; } = DateTime.Now;

        public Dictionary<string, object> Metadata { get; private set; }
        protected Reason(string message, Dictionary<string, object> metadata)
        {
            Message = message;
            Metadata = metadata;
        }

        protected Reason() : this(string.Empty, new Dictionary<string, object>())
        {

        }

        public override string ToString()
        {
            return Message;
        }
    }
}
