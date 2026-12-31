using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Baubit.Traceability
{
    /// <summary>
    /// Outcome of an operation that returns a value: either <see cref="Succeeded{T}"/> or <see cref="Failed"/>.
    /// Reasons are held by the case instance, so copies of a result share the same reasons.
    /// </summary>
    public union Result<T>(Succeeded<T>, Failed) : IResultBase
    {
        public bool IsSuccess => Value is Succeeded<T>;
        public bool IsFailed => !IsSuccess;

        public List<IReason> Reasons
        {
            get
            {
                switch (Value)
                {
                    case Succeeded<T> s: return s.Reasons;
                    case Failed f: return f.Reasons;
                    default: return new List<IReason>();
                }
            }
        }

        public IReadOnlyList<IError> Errors => ResultFormatter.ErrorsOf(Reasons);
        public IReadOnlyList<ISuccess> Successes => ResultFormatter.SuccessesOf(Reasons);

        public static implicit operator Result<T>(Result result) => result.ToResult<T>();

        /// <exception cref="InvalidOperationException">The result is failed.</exception>
        public T Unwrap() => ValueOrDefaultCore(true);

        public T ValueOrDefault => ValueOrDefaultCore(false);

        public Result<T> WithReason(IReason reason) => WithReasons(new[] { reason });

        public Result<T> WithReasons(IEnumerable<IReason> reasons)
        {
            if (reasons == null) throw new ArgumentNullException(nameof(reasons));
            Reasons.AddRange(reasons);
            return this;
        }

        public Result<T> WithError(IError error) => WithReason(error);

        public Result<T> WithErrors(IEnumerable<IError> errors) => WithReasons(errors);

        public Result<T> WithSuccess(ISuccess success) => WithReason(success);

        public Result<T> WithSuccesses(IEnumerable<ISuccess> successes) => WithReasons(successes);

        /// <summary>Drops the value, keeping the outcome and reasons.</summary>
        public Result ToResult()
        {
            Result result = IsSuccess ? (Result)new Succeeded() : new Failed();
            return result.WithReasons(Reasons);
        }

        /// <summary>Runs <paramref name="next"/> if this result succeeded; otherwise returns the failure. Reasons of both are merged.</summary>
        public Result<TNew> Bind<TNew>(Func<T, Result<TNew>> next)
        {
            if (next == null) throw new ArgumentNullException(nameof(next));
            if (IsFailed) return new Failed().With(Reasons);
            var nextResult = next(ValueOrDefault);
            nextResult.Reasons.InsertRange(0, Reasons);
            return nextResult;
        }

        public Result Bind(Func<T, Result> next)
        {
            if (next == null) throw new ArgumentNullException(nameof(next));
            if (IsFailed) return new Failed().With(Reasons);
            var nextResult = next(ValueOrDefault);
            nextResult.Reasons.InsertRange(0, Reasons);
            return nextResult;
        }

        public async Task<Result<TNew>> Bind<TNew>(Func<T, Task<Result<TNew>>> next)
        {
            if (next == null) throw new ArgumentNullException(nameof(next));
            if (IsFailed) return new Failed().With(Reasons);
            var reasons = Reasons;
            var nextResult = await next(ValueOrDefault).ConfigureAwait(false);
            nextResult.Reasons.InsertRange(0, reasons);
            return nextResult;
        }

        public async Task<Result> Bind(Func<T, Task<Result>> next)
        {
            if (next == null) throw new ArgumentNullException(nameof(next));
            if (IsFailed) return new Failed().With(Reasons);
            var reasons = Reasons;
            var nextResult = await next(ValueOrDefault).ConfigureAwait(false);
            nextResult.Reasons.InsertRange(0, reasons);
            return nextResult;
        }

        public override string ToString() => ResultFormatter.Format(nameof(Result), IsSuccess, Reasons);

        private T ValueOrDefaultCore(bool throwIfFailed)
        {
            if (Value is Succeeded<T> s) return s.Value;
            if (throwIfFailed) throw new InvalidOperationException("Result is failed; it has no value.");
            return default(T);
        }
    }
}
