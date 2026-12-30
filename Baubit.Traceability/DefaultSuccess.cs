using Baubit.Traceability.Successes;

namespace Baubit.Traceability
{
    /// <summary>A general-purpose success reason carrying a message.</summary>
    public class DefaultSuccess : Success
    {
        public DefaultSuccess(string message) : base(message, new System.Collections.Generic.Dictionary<string, object>())
        {
        }
    }
}
