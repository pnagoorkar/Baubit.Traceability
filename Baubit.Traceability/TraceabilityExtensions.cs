using Baubit.Traceability.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Baubit.Traceability
{
    public static class TraceabilityExtensions
    {
        /// <summary>Disposes every item. Each thrown exception becomes an error of the returned result.</summary>
        public static Result Dispose<TDisposable>(this IList<TDisposable> disposables) where TDisposable : IDisposable
        {
            return Result.Try(() =>
            {
                var errors = new List<IError>();
                for (int i = 0; i < disposables.Count; i++)
                {
                    errors.AddRange(Result.Try(() => disposables[i].Dispose()).Errors);
                }
                return errors.Count == 0 ? Result.Ok() : Result.Fail(errors);
            });
        }

        public static TResult ThrowIfFailed<TResult>(this TResult result) where TResult : IResultBase
        {
            if (result.IsFailed) throw new FailedOperationException(result);
            return result;
        }

        public static async Task<TResult> ThrowIfFailed<TResult>(this Task<TResult> result) where TResult : IResultBase
        {
            return (await result.ConfigureAwait(false)).ThrowIfFailed();
        }

        public static Result AddSuccessIfPassed(this Result result, params ISuccess[] successes)
        {
            return result.AddSuccessIfPassed((r, s) => r.WithSuccesses(s), successes);
        }

        public static Result<T> AddSuccessIfPassed<T>(this Result<T> result, params ISuccess[] successes)
        {
            return result.AddSuccessIfPassed((r, s) => r.WithSuccesses(s), successes);
        }

        public static TResult AddSuccessIfPassed<TResult>(this TResult result,
                                                          Action<TResult, IEnumerable<ISuccess>> additionHandler,
                                                          params ISuccess[] successes) where TResult : IResultBase
        {
            if (result.IsSuccess) additionHandler(result, successes);
            return result;
        }

        public static Result AddReasonIfFailed(this Result result, params IReason[] reasons)
        {
            return result.AddReasonIfFailed((res, reas) => res.WithReasons(reas), reasons);
        }

        public static Result<T> AddReasonIfFailed<T>(this Result<T> result, params IReason[] reasons)
        {
            return result.AddReasonIfFailed((res, reas) => res.WithReasons(reas), reasons);
        }

        public static TResult AddReasonIfFailed<TResult>(this TResult result,
                                                          Action<TResult, IEnumerable<IReason>> additionHandler,
                                                          params IReason[] reasons) where TResult : IResultBase
        {
            if (result.IsFailed) additionHandler(result, reasons);
            return result;
        }

        public static TResult AddErrorIfFailed<TResult, TError>(this TResult result, params TError[] errors) where TResult : IResultBase where TError : IError
        {
            if (result.IsFailed) result.Reasons.AddRange(errors.Cast<IReason>());
            return result;
        }

        public static Result<List<IReason>> GetNonErrors<TResult>(this TResult result) where TResult : IResultBase
        {
            var reasons = new List<IReason>();
            result.GetNonErrors(reasons);
            return Result.Ok(reasons);
        }
        public static TResult GetNonErrors<TResult>(this TResult result, List<IReason> reasons) where TResult : IResultBase
        {
            var unwrapped = new List<IReason>();
            result.UnwrapReasons(unwrapped);
            reasons.AddRange(unwrapped.Where(reas => !(reas is IError)));
            return result;
        }

        public static Result<List<IReason>> UnwrapReasons<TResult>(this TResult result) where TResult : IResultBase
        {
            var reasons = new List<IReason>();
            result.UnwrapReasons(reasons);
            return Result.Ok(reasons);
        }
        public static TResult UnwrapReasons<TResult>(this TResult result, List<IReason> reasons) where TResult : IResultBase
        {
            if (reasons == null) reasons = new List<IReason>();

            foreach (var reason in result.Reasons)
            {
                if (reason is ExceptionalError expErr && expErr.Exception is FailedOperationException failedOpExp)
                {
                    failedOpExp.Result.UnwrapReasons(reasons);
                }
                else
                {
                    reasons.Add(reason);
                }
            }

            return result;
        }
    }
}
