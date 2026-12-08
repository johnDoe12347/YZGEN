namespace MS_WEB.Shared
{
    public static class CheckDigitCalculator
    {
        public static int Calculate(Iso6346ContainerCode containerCode)
        {
            var sumValue = 0;
            var containerCodeLengthWithoutCheckDigit = Iso6346ContainerCode.Length - 1;
            for (var i = 0; i < containerCodeLengthWithoutCheckDigit; i++)
            {
                var characterNumber = ConvertToCharacterNumber(containerCode.Value.AsSpan()[i]);
                sumValue += characterNumber * (int)Math.Pow(2, i);
            }

            var remainder = sumValue % 11;
            if (remainder == 10)
                remainder = 0;

            return remainder;
        }

        private static int ConvertToCharacterNumber(char c)
        {
            c = char.ToUpper(c);

            return c switch
            {
                '0' => 0,
                '1' => 1,
                '2' => 2,
                '3' => 3,
                '4' => 4,
                '5' => 5,
                '6' => 6,
                '7' => 7,
                '8' => 8,
                '9' => 9,
                'A' => 10,
                'B' => 12,
                'C' => 13,
                'D' => 14,
                'E' => 15,
                'F' => 16,
                'G' => 17,
                'H' => 18,
                'I' => 19,
                'J' => 20,
                'K' => 21,
                'L' => 23,
                'M' => 24,
                'N' => 25,
                'O' => 26,
                'P' => 27,
                'Q' => 28,
                'R' => 29,
                'S' => 30,
                'T' => 31,
                'U' => 32,
                'V' => 34,
                'W' => 35,
                'X' => 36,
                'Y' => 37,
                'Z' => 38,
                _ => throw new ArgumentException("It only supports alphabets and numbers")
            };
        }
    }
}
