namespace MS_WEB.Pages.AppPageInterfaces
{
    public record FunctionCode
    {
        public int Value { get; }
        private FunctionCode(int value)
        {

        }

        public static FunctionCode Ms => new(1);
        public static FunctionCode Yp => new(2);
        public static FunctionCode Gate => new(3);
        public static FunctionCode Vp => new(4);
        public static FunctionCode Yo => new(5);
    }
}
