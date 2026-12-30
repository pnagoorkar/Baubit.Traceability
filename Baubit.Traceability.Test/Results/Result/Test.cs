using Baubit.Traceability.Reasons;

namespace Baubit.Traceability.Test.Results.Result
{
    public class Test
    {
        private class Note : Reason
        {
            public Note(string message) : base(message, new Dictionary<string, object>()) { }
        }

        private static IEnumerable<string> Messages(IResultBase result) => result.Reasons.Select(r => r.Message);

        private static Traceability.Result Success() => Traceability.Result.Ok().WithReason(new Note("first"));

        [Fact]
        public void Ok_IsSuccessWithValue()
        {
            var result = Traceability.Result.Ok(5);

            Assert.True(result.IsSuccess);
            Assert.Equal(5, result.Unwrap());
        }

        [Fact]
        public void Fail_IsFailedAndUnwrapThrows()
        {
            var result = Traceability.Result.Fail<int>("boom");

            Assert.True(result.IsFailed);
            Assert.Equal("boom", Assert.Single(result.Errors).Message);
            Assert.Throws<InvalidOperationException>(() => result.Unwrap());
        }

        [Fact]
        public void Try_CapturesException()
        {
            var result = Traceability.Result.Try(() => throw new InvalidOperationException("x"));

            Assert.True(result.IsFailed);
            Assert.IsType<ExceptionalError>(Assert.Single(result.Errors));
        }

        [Fact]
        public void Bind_ShortCircuitsOnFailureAndMergesReasons()
        {
            var failed = Traceability.Result.Fail<int>("first").Bind(v => Traceability.Result.Ok(v + 1));
            var ok = Traceability.Result.Ok(1).WithSuccess(new DefaultSuccess("a")).Bind(v => Traceability.Result.Ok(v + 1));

            Assert.True(failed.IsFailed);
            Assert.Equal(2, ok.Unwrap());
            Assert.Single(ok.Successes);
        }

        [Fact]
        public void DefaultResult_IsFailed()
        {
            Assert.True(default(Traceability.Result).IsFailed);
            Assert.Empty(default(Traceability.Result).Reasons);
        }

        [Fact]
        public void PatternMatching_SelectsTheCase()
        {
            static string Describe(Traceability.Result result) => result switch
            {
                Succeeded => "ok",
                Failed => "failed",
            };

            Assert.Equal("ok", Describe(Traceability.Result.Ok()));
            Assert.Equal("failed", Describe(Traceability.Result.Fail("boom")));
        }

        [Fact]
        public void Fail_AcceptsMessageErrorOrErrors()
        {
            var error = new DefaultError("one");
            var errors = new[] { error, new DefaultError("two") };

            Assert.Equal("text", Assert.Single(Traceability.Result.Fail("text").Errors).Message);
            Assert.Same(error, Assert.Single(Traceability.Result.Fail(error).Errors));
            Assert.Equal(errors, Traceability.Result.Fail(errors).Errors);
            Assert.Same(error, Assert.Single(Traceability.Result.Fail<int>(error).Errors));
            Assert.Equal(errors, Traceability.Result.Fail<int>(errors).Errors);
        }

        [Fact]
        public void Fail_NullErrors_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => Traceability.Result.Fail((IEnumerable<IError>)null!));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void OkIfAndFailIf_FollowTheCondition(bool condition)
        {
            var error = new DefaultError("error");

            Assert.Equal(condition, Traceability.Result.OkIf(condition, "message").IsSuccess);
            Assert.Equal(condition, Traceability.Result.OkIf(condition, error).IsSuccess);
            Assert.Equal(condition, Traceability.Result.FailIf(condition, "message").IsFailed);
            Assert.Equal(condition, Traceability.Result.FailIf(condition, error).IsFailed);
        }

        [Fact]
        public void Try_Action()
        {
            var ran = false;
            var exception = new InvalidOperationException("x");
            var handled = new DefaultError("handled");
            Action throws = () => throw exception;

            Assert.True(Traceability.Result.Try((Action)(() => ran = true)).IsSuccess);
            Assert.True(ran);
            Assert.Same(exception, Assert.IsType<ExceptionalError>(Assert.Single(Traceability.Result.Try(throws).Errors)).Exception);
            Assert.Same(handled, Assert.Single(Traceability.Result.Try(throws, _ => handled).Errors));
        }

        [Fact]
        public void Try_Value()
        {
            var handled = new DefaultError("handled");
            Func<int> throws = () => throw new InvalidOperationException("x");

            Assert.Equal(3, Traceability.Result.Try(() => 3).Unwrap());
            Assert.IsType<ExceptionalError>(Assert.Single(Traceability.Result.Try(throws).Errors));
            Assert.Same(handled, Assert.Single(Traceability.Result.Try(throws, _ => handled).Errors));
        }

        [Fact]
        public void Try_Result_DoesNotNest()
        {
            var handled = new DefaultError("handled");
            Func<Traceability.Result> throws = () => throw new InvalidOperationException("x");

            Assert.Equal("inner", Assert.Single(Traceability.Result.Try(() => Traceability.Result.Fail("inner")).Errors).Message);
            Assert.IsType<ExceptionalError>(Assert.Single(Traceability.Result.Try(throws).Errors));
            Assert.Same(handled, Assert.Single(Traceability.Result.Try(throws, _ => handled).Errors));
        }

        [Fact]
        public void Try_ResultOfT_DoesNotNest()
        {
            var handled = new DefaultError("handled");
            Func<Result<int>> throws = () => throw new InvalidOperationException("x");

            Assert.Equal(4, Traceability.Result.Try(() => Traceability.Result.Ok(4)).Unwrap());
            Assert.IsType<ExceptionalError>(Assert.Single(Traceability.Result.Try(throws).Errors));
            Assert.Same(handled, Assert.Single(Traceability.Result.Try(throws, _ => handled).Errors));
        }

        [Fact]
        public void Try_NullDelegate_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => Traceability.Result.Try((Action)null!));
            Assert.Throws<ArgumentNullException>(() => Traceability.Result.Try((Func<int>)null!));
            Assert.Throws<ArgumentNullException>(() => Traceability.Result.Try((Func<Traceability.Result>)null!));
            Assert.Throws<ArgumentNullException>(() => Traceability.Result.Try((Func<Result<int>>)null!));
        }

        [Fact]
        public void ToResultOfT_KeepsOutcomeAndReasons()
        {
            var success = Success().ToResult<int>();
            var failure = Traceability.Result.Fail("boom").ToResult<int>();

            Assert.Equal(0, success.Unwrap());
            Assert.Equal(new[] { "first" }, Messages(success));
            Assert.True(failure.IsFailed);
            Assert.Equal(new[] { "boom" }, Messages(failure));
        }

        [Fact]
        public void WithMethods_AddReasonsWithoutChangingTheOutcome()
        {
            var result = Traceability.Result.Ok()
                .WithReason(new Note("a"))
                .WithReasons(new[] { new Note("b") })
                .WithError(new DefaultError("c"))
                .WithErrors(new[] { new DefaultError("d") })
                .WithSuccess(new DefaultSuccess("e"))
                .WithSuccesses(new[] { new DefaultSuccess("f") });

            Assert.True(result.IsSuccess);
            Assert.Equal(new[] { "a", "b", "c", "d", "e", "f" }, Messages(result));
        }

        [Fact]
        public void WithReasons_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => Traceability.Result.Ok().WithReasons(null!));
        }

        [Fact]
        public void ToString_ListsOutcomeAndReasons()
        {
            Assert.Equal("Result { IsSuccess = True, Reasons = [first] }", Success().ToString());
        }

        [Fact]
        public void Bind_ToUnit_OnSuccess_MergesReasons()
        {
            var result = Success().Bind(() => Traceability.Result.Fail("second"));

            Assert.True(result.IsFailed);
            Assert.Equal(new[] { "first", "second" }, Messages(result));
        }

        [Fact]
        public void Bind_ToValue_OnSuccess_MergesReasons()
        {
            var result = Success().Bind(() => Traceability.Result.Ok(2).WithReason(new Note("second")));

            Assert.Equal(2, result.Unwrap());
            Assert.Equal(new[] { "first", "second" }, Messages(result));
        }

        [Fact]
        public async Task Bind_ToUnitAsync_OnSuccess_MergesReasons()
        {
            var result = await Success().Bind(async () =>
            {
                await Task.Yield();
                return Traceability.Result.Ok().WithReason(new Note("second"));
            });

            Assert.True(result.IsSuccess);
            Assert.Equal(new[] { "first", "second" }, Messages(result));
        }

        [Fact]
        public async Task Bind_ToValueAsync_OnSuccess_MergesReasons()
        {
            var result = await Success().Bind(async () =>
            {
                await Task.Yield();
                return Traceability.Result.Ok(2).WithReason(new Note("second"));
            });

            Assert.Equal(2, result.Unwrap());
            Assert.Equal(new[] { "first", "second" }, Messages(result));
        }

        [Fact]
        public async Task Bind_OnFailure_SkipsNextAndKeepsReasons()
        {
            var failed = Traceability.Result.Fail("boom");
            var error = new InvalidOperationException("must not run");

            var unit = failed.Bind((Func<Traceability.Result>)(() => throw error));
            var value = failed.Bind((Func<Result<int>>)(() => throw error));
            var unitAsync = await failed.Bind((Func<Task<Traceability.Result>>)(() => throw error));
            var valueAsync = await failed.Bind((Func<Task<Result<int>>>)(() => throw error));

            Assert.All(new IResultBase[] { unit, value, unitAsync, valueAsync }, result =>
            {
                Assert.True(result.IsFailed);
                Assert.Equal(new[] { "boom" }, Messages(result));
            });
        }

        [Fact]
        public async Task Bind_NullNext_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => Success().Bind((Func<Traceability.Result>)null!));
            Assert.Throws<ArgumentNullException>(() => Success().Bind((Func<Result<int>>)null!));
            await Assert.ThrowsAsync<ArgumentNullException>(() => Success().Bind((Func<Task<Traceability.Result>>)null!));
            await Assert.ThrowsAsync<ArgumentNullException>(() => Success().Bind((Func<Task<Result<int>>>)null!));
        }
    }
}
