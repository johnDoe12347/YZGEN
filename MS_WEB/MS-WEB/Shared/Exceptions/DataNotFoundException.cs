namespace MS_WEB.Shared.Exceptions
{
    public class DataNotFoundException : Exception
    {
        public DataNotFoundException() : base()
        {
        }

        public DataNotFoundException(string? message)
            : base(message)
        {
        }
    }
}
