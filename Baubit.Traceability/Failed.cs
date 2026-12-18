using System.Collections.Generic;

namespace Baubit.Traceability
{
    /// <summary>Failure case of <see cref="Result"/> and <see cref="Result{T}"/>.</summary>
    public sealed class Failed
    {
        public List<IReason> Reasons { get; } = new List<IReason>();

        internal Failed With(IEnumerable<IReason> reasons)
        {
            if (reasons == null) throw new System.ArgumentNullException(nameof(reasons));
            Reasons.AddRange(reasons);
            return this;
        }
    }
}
