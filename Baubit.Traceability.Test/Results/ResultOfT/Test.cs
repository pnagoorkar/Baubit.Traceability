using Baubit.Traceability.Reasons;

namespace Baubit.Traceability.Test.Results.ResultOfT
{
    public class Test
    {
        private class Note : Reason
        {
            public Note(string message) : base(message, new Dictionary<string, object>()) { }
        }

        private static Result<int> Success() => Traceability.Result.Ok(1).WithReason(new Note("first"));

        private static Result<int> Failure() => Traceability.Result.Fail<int>("boom");

        private static IEnumerable<string> Messages(IResultBase result) => result.Reasons.Select(r => r.Message);

        [Fact]
        public void Success_ExposesValue()
        {
            var result = Traceability.Result.Ok(5);

            Assert.False(result.IsFailed);
            Assert.Equal(5, result.Unwrap());
            Assert.Equal(5, result.ValueOrDefault);
        }

        [Fact]
        public void Failure_HasNoValue()
        {
            var result = Failure();

            Assert.False(result.IsSuccess);
            Assert.Equal(0, result.ValueOrDefault);
            Assert.Throws<InvalidOperationException>(() => result.Unwrap());
        }

        [Fact]
        public void Default_IsFailedWithoutReasons()
        {
            var result = default(Result<int>);

            Assert.True(result.IsFailed);
            Assert.Empty(result.Reasons);
        }

        [Fact]
        public void PatternMatching_SelectsTheCase()
        {
            static string Describe(Result<int> result) => result switch
            {
                Succeeded<int> s => $"ok {s.Value}",
                Failed f => $"failed {f.Reasons.Count}",
            };

            Assert.Equal("ok 1", Describe(Success()));
            Assert.Equal("failed 1", Describe(Failure()));
        }

        [Fact]
        public void ImplicitConversion_FromSuccess_HoldsDefaultValueAndKeepsReasons()
        {
            Result<string> result = Traceability.Result.Ok().WithReason(new Note("kept"));

            Assert.True(result.IsSuccess);
            Assert.Null(result.Unwrap());
            Assert.Equal(new[] { "kept" }, Messages(result));
        }

        [Fact]
        public void ImplicitConversion_FromFailure_KeepsErrors()
        {
            Result<string> result = Traceability.Result.Fail("boom");

            Assert.True(result.IsFailed);
            Assert.Equal("boom", Assert.Single(result.Errors).Message);
        }

        [Fact]
        public void WithMethods_AddReasonsWithoutChangingTheOutcome()
        {
            var result = Traceability.Result.Ok(1)
                .WithReason(new Note("a"))
                .WithReasons(new[] { new Note("b") })
                .WithError(new DefaultError("c"))
                .WithErrors(new[] { new DefaultError("d") })
                .WithSuccess(new DefaultSuccess("e"))
                .WithSuccesses(new[] { new DefaultSuccess("f") });

            Assert.True(result.IsSuccess);
            Assert.Equal(new[] { "a", "b", "c", "d", "e", "f" }, Messages(result));
            Assert.Equal(new[] { "c", "d" }, result.Errors.Select(e => e.Message));
            Assert.Equal(new[] { "e", "f" }, result.Successes.Select(s => s.Message));
        }

        [Fact]
        public void WithReasons_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => Success().WithReasons(null!));
        }

        [Fact]
        public void ToResult_KeepsOutcomeAndReasons()
        {
            var success = Success().ToResult();
            var failure = Failure().ToResult();

            Assert.True(success.IsSuccess);
            Assert.Equal(new[] { "first" }, Messages(success));
            Assert.True(failure.IsFailed);
            Assert.Equal(new[] { "boom" }, Messages(failure));
        }

        [Fact]
        public void ToString_ListsOutcomeAndReasons()
        {
            Assert.Equal("Result { IsSuccess = True, Reasons = [first] }", Success().ToString());
            Assert.Equal("Result { IsSuccess = False, Reasons = [boom] }", Failure().ToString());
        }

        [Fact]
        public void Bind_ToValue_OnSuccess_PassesValueAndMergesReasons()
        {
            var result = Success().Bind(v => Traceability.Result.Ok($"value {v}").WithReason(new Note("second")));

            Assert.Equal("value 1", result.Unwrap());
            Assert.Equal(new[] { "first", "second" }, Messages(result));
        }

        [Fact]
        public void Bind_ToValue_OnFailure_SkipsNext()
        {
            var result = Failure().Bind<string>((Func<int, Result<string>>)(_ => throw new InvalidOperationException("must not run")));

            Assert.True(result.IsFailed);
            Assert.Equal(new[] { "boom" }, Messages(result));
        }

        [Fact]
        public void Bind_ToUnit_OnSuccess_MergesReasons()
        {
            var result = Success().Bind(v => Traceability.Result.Fail($"rejected {v}"));

            Assert.True(result.IsFailed);
            Assert.Equal(new[] { "first", "rejected 1" }, Messages(result));
        }

        [Fact]
        public void Bind_ToUnit_OnFailure_SkipsNext()
        {
            var result = Failure().Bind((Func<int, Traceability.Result>)(_ => throw new InvalidOperationException("must not run")));

            Assert.True(result.IsFailed);
            Assert.Equal(new[] { "boom" }, Messages(result));
        }

        [Fact]
        public async Task Bind_ToValueAsync_OnSuccess_MergesReasons()
        {
            var result = await Success().Bind(async v =>
            {
                await Task.Yield();
                return Traceability.Result.Ok(v + 1).WithReason(new Note("second"));
            });

            Assert.Equal(2, result.Unwrap());
            Assert.Equal(new[] { "first", "second" }, Messages(result));
        }

        [Fact]
        public async Task Bind_ToValueAsync_OnFailure_SkipsNext()
        {
            var result = await Failure().Bind((Func<int, Task<Result<int>>>)(_ => throw new InvalidOperationException("must not run")));

            Assert.Equal(new[] { "boom" }, Messages(result));
        }

        [Fact]
        public async Task Bind_ToUnitAsync_OnSuccess_MergesReasons()
        {
            var result = await Success().Bind(async v =>
            {
                await Task.Yield();
                return Traceability.Result.Ok().WithReason(new Note("second"));
            });

            Assert.True(result.IsSuccess);
            Assert.Equal(new[] { "first", "second" }, Messages(result));
        }

        [Fact]
        public async Task Bind_ToUnitAsync_OnFailure_SkipsNext()
        {
            var result = await Failure().Bind((Func<int, Task<Traceability.Result>>)(_ => throw new InvalidOperationException("must not run")));

            Assert.Equal(new[] { "boom" }, Messages(result));
        }

        [Fact]
        public async Task Bind_NullNext_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => Success().Bind((Func<int, Result<int>>)null!));
            Assert.Throws<ArgumentNullException>(() => Success().Bind((Func<int, Traceability.Result>)null!));
            await Assert.ThrowsAsync<ArgumentNullException>(() => Success().Bind((Func<int, Task<Result<int>>>)null!));
            await Assert.ThrowsAsync<ArgumentNullException>(() => Success().Bind((Func<int, Task<Traceability.Result>>)null!));
        }
    }
}
