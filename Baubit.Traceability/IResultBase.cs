using System.Collections.Generic;

namespace Baubit.Traceability
{
    /// <summary>Members shared by all result types.</summary>
    public interface IResultBase
    {
        bool IsSuccess { get; }
        bool IsFailed { get; }
        List<IReason> Reasons { get; }
        IReadOnlyList<IError> Errors { get; }
        IReadOnlyList<ISuccess> Successes { get; }
    }
}
