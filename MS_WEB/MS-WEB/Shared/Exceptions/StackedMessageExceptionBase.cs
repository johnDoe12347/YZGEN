namespace MS_WEB.Shared.Exceptions
{
    public class StackedMessageExceptionBase : Exception
    {
        public IEnumerable<string> Messages { get; } = new List<string>();
        public StackedMessageExceptionBase() : base() { }
        public StackedMessageExceptionBase(string? message) : base(message)
        {
            if (message is null) return;
            Messages = new List<string>() { message };
        }

        public StackedMessageExceptionBase(IEnumerable<string> messages)
        {
            Messages = messages;
        }

        public override string Message => string.Join("\r\n", Messages);

    }
}
