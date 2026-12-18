using System.Collections.Generic;

namespace Baubit.Traceability
{
    /// <summary>Success case of <see cref="Result"/>.</summary>
    public sealed class Succeeded
    {
        public List<IReason> Reasons { get; } = new List<IReason>();
    }

    /// <summary>Success case of <see cref="Result{T}"/>.</summary>
    public sealed class Succeeded<T>
    {
        public Succeeded(T value)
        {
            Value = value;
        }

        public T Value { get; }
        public List<IReason> Reasons { get; } = new List<IReason>();
    }
}
