namespace Baubit.Traceability.Test.Errors.BuiltIn
{
    public class Test
    {
        [Fact]
        public void DefaultError_SetsMessageWithoutCauses()
        {
            var error = new DefaultError("message");

            Assert.Equal("message", error.Message);
            Assert.Empty(error.Reasons);
        }

        [Fact]
        public void DefaultError_RecordsTheCause()
        {
            var cause = new DefaultError("cause");

            var error = new DefaultError("message", cause);

            Assert.Same(cause, Assert.Single(error.Reasons));
        }

        [Fact]
        public void DefaultError_IgnoresNullCause()
        {
            var error = new DefaultError("message", null!);

            Assert.Empty(error.Reasons);
        }

        [Fact]
        public void ExceptionalError_TakesMessageFromException()
        {
            var exception = new InvalidOperationException("boom");

            var error = new ExceptionalError(exception);

            Assert.Equal("boom", error.Message);
            Assert.Same(exception, error.Exception);
        }

        [Fact]
        public void ExceptionalError_AcceptsCustomMessage()
        {
            var error = new ExceptionalError("custom", new InvalidOperationException("boom"));

            Assert.Equal("custom", error.Message);
        }

        [Fact]
        public void ExceptionalError_NullException_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new ExceptionalError((Exception)null!));
            Assert.Throws<ArgumentNullException>(() => new ExceptionalError("custom", null!));
        }
    }
}
