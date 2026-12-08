namespace MS_WEB.Shared.Exceptions
{
    public class TooManyDataException : Exception
    {
        public TooManyDataException() : base()
        {
        }

        public TooManyDataException(string? message) : base(message)
        {
        }
    }
}
