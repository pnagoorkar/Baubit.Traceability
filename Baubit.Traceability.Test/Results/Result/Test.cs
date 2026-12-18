namespace Baubit.Traceability.Test.Results.Result
{
    public class Test
    {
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
        }
    }
}
