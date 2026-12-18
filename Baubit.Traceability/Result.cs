using System;
using System.Collections.Generic;

namespace Baubit.Traceability
{
    /// <summary>
    /// Outcome of an operation that returns no value: either <see cref="Succeeded"/> or <see cref="Failed"/>.
    /// Reasons are held by the case instance, so copies of a result share the same reasons.
    /// </summary>
    public union Result(Succeeded, Failed) : IResultBase
    {
        public bool IsSuccess => Value is Succeeded;
        public bool IsFailed => !IsSuccess;

        public List<IReason> Reasons
        {
            get
            {
                switch (Value)
                {
                    case Succeeded s: return s.Reasons;
                    case Failed f: return f.Reasons;
                    default: return new List<IReason>();
                }
            }
        }

        public IReadOnlyList<IError> Errors => ResultFormatter.ErrorsOf(Reasons);
        public IReadOnlyList<ISuccess> Successes => ResultFormatter.SuccessesOf(Reasons);

        public static Result Ok() => new Succeeded();

        public static Result<T> Ok<T>(T value) => new Succeeded<T>(value);

        public static Result Fail(string message) => Fail(new DefaultError(message));

        public static Result Fail(IError error) => new Failed().With(new IReason[] { error });

        public static Result Fail(IEnumerable<IError> errors) => new Failed().With(errors);

        public static Result<T> Fail<T>(string message) => Fail<T>(new DefaultError(message));

        public static Result<T> Fail<T>(IError error) => new Failed().With(new IReason[] { error });

        public static Result<T> Fail<T>(IEnumerable<IError> errors) => new Failed().With(errors);

        /// <summary>Runs <paramref name="action"/>, converting any thrown exception into an <see cref="ExceptionalError"/>.</summary>
        public static Result Try(Action action, Func<Exception, IError> catchHandler = null)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            try
            {
                action();
                return Ok();
            }
            catch (Exception exception)
            {
                return Fail(catchHandler == null ? new ExceptionalError(exception) : catchHandler(exception));
            }
        }

        /// <summary>Runs <paramref name="func"/>, converting any thrown exception into an <see cref="ExceptionalError"/>.</summary>
        public static Result<T> Try<T>(Func<T> func, Func<Exception, IError> catchHandler = null)
        {
            if (func == null) throw new ArgumentNullException(nameof(func));
            try
            {
                return Ok(func());
            }
            catch (Exception exception)
            {
                return Fail<T>(catchHandler == null ? new ExceptionalError(exception) : catchHandler(exception));
            }
        }

        public Result WithReason(IReason reason) => WithReasons(new[] { reason });

        public Result WithReasons(IEnumerable<IReason> reasons)
        {
            if (reasons == null) throw new ArgumentNullException(nameof(reasons));
            Reasons.AddRange(reasons);
            return this;
        }

        public Result WithError(IError error) => WithReason(error);

        public Result WithErrors(IEnumerable<IError> errors) => WithReasons(errors);

        public Result WithSuccess(ISuccess success) => WithReason(success);

        public Result WithSuccesses(IEnumerable<ISuccess> successes) => WithReasons(successes);

        /// <summary>Runs <paramref name="next"/> if this result succeeded; otherwise returns this result. Reasons of both are merged.</summary>
        public Result Bind(Func<Result> next)
        {
            if (next == null) throw new ArgumentNullException(nameof(next));
            if (IsFailed) return this;
            var nextResult = next();
            nextResult.Reasons.InsertRange(0, Reasons);
            return nextResult;
        }

        public Result<T> Bind<T>(Func<Result<T>> next)
        {
            if (next == null) throw new ArgumentNullException(nameof(next));
            if (IsFailed) return new Failed().With(Reasons);
            var nextResult = next();
            nextResult.Reasons.InsertRange(0, Reasons);
            return nextResult;
        }

        public override string ToString() => ResultFormatter.Format(nameof(Result), IsSuccess, Reasons);
    }
}
