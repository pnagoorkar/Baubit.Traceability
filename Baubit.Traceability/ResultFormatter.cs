using System.Collections.Generic;
using System.Linq;

namespace Baubit.Traceability
{
    internal static class ResultFormatter
    {
        internal static string Format(string name, bool isSuccess, IEnumerable<IReason> reasons)
        {
            return $"{name} {{ IsSuccess = {isSuccess}, Reasons = [{string.Join(", ", reasons.Select(r => r.Message))}] }}";
        }

        internal static IReadOnlyList<IError> ErrorsOf(List<IReason> reasons) => reasons.OfType<IError>().ToList();

        internal static IReadOnlyList<ISuccess> SuccessesOf(List<IReason> reasons) => reasons.OfType<ISuccess>().ToList();
    }
}
