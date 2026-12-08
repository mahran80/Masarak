namespace Masarak.Application.Exceptions
{
    /// <summary>
    /// Represents a transient, retryable assessment lock-acquisition failure
    /// that can be safely surfaced to callers as a temporary service-unavailable condition.
    /// </summary>
    public sealed class RetryableAssessmentException : Exception
    {
        public int RetryAfterSeconds { get; }

        public RetryableAssessmentException(
            string message = "The assessment is temporarily busy. Please try again shortly.",
            int retryAfterSeconds = 2,
            Exception? innerException = null)
            : base(message, innerException)
        {
            RetryAfterSeconds = retryAfterSeconds > 0 ? retryAfterSeconds : 1;
        }
    }
}
