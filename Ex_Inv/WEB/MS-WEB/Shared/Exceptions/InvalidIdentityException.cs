namespace MS_WEB.Shared.Exceptions
{
    public class InvalidIdentityException : StackedMessageExceptionBase
    {
        public InvalidIdentityException(IEnumerable<string> messages) : base(messages) { }
    }
}
