namespace MS_WEB.Shared.Exceptions
{
    public class OutOfBitRangeException : Exception
    {
        private static readonly string _message = "有効なビット範囲を超えます。";
        public OutOfBitRangeException() : base(_message) { }
    }
}
