namespace Masarak.Application.Exceptions
{
    /// <summary>
    /// Represents an optimistic-concurrency revision conflict when saving an exam answer.
    /// </summary>
    public sealed class AnswerRevisionConflictException : Exception
    {
        public AnswerRevisionConflictException(
            string message = "Answer revision conflict. Please refresh and try again.",
            Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }
}
