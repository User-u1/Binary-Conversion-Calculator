using System;

namespace PracticalWork2.Operations
{
    public static class Converter
    {
        public static string BinaryToDecimal(string input)
        {
            if (!IsBinary(input))
                throw new FormatException("Input is not valid binary.");
            return Convert.ToInt32(input, 2).ToString();
        }

        public static string DecimalToBinary(string input)
        {
            if (!int.TryParse(input, out int number))
                throw new FormatException("Input is not a valid decimal number.");
            return Convert.ToString(number, 2);
        }

        public static string DecimalToTwoComplement(string input)
        {
            if (!int.TryParse(input, out int number))
                throw new FormatException("Input is not a valid decimal number.");

            // Let's assume 8-bit two's complement for simplicity
            const int bitSize = 8;
            int max = (1 << (bitSize - 1)) - 1;
            int min = -(1 << (bitSize - 1));

            if (number > max || number < min)
                throw new ArgumentOutOfRangeException($"Number must be between {min} and {max} for {bitSize}-bit two's complement.");

            if (number >= 0)
                return Convert.ToString(number, 2).PadLeft(bitSize, '0');
            else
                return Convert.ToString((1 << bitSize) + number, 2);
        }

        public static string DecimalToOctal(string input)
        {
            if (!int.TryParse(input, out int number))
                throw new FormatException("Input is not a valid decimal number.");
            return Convert.ToString(number, 8);
        }

        public static string DecimalToHexadecimal(string input)
        {
            if (!int.TryParse(input, out int number))
                throw new FormatException("Input is not a valid decimal number.");
            return number.ToString("X");
        }

        public static string TwoComplementToDecimal(string input)
        {
            if (!IsBinary(input))
                throw new FormatException("Input is not valid binary.");

            int bitSize = input.Length;

            // Parse as unsigned
            int value = Convert.ToInt32(input, 2);

            // If MSB is 1, it's negative
            if (input[0] == '1')
            {
                int signedValue = value - (1 << bitSize);
                return signedValue.ToString();
            }

            return value.ToString();
        }

        public static string OctalToDecimal(string input)
        {
            try
            {
                return Convert.ToInt32(input, 8).ToString();
            }
            catch
            {
                throw new FormatException("Input is not a valid octal number.");
            }
        }

        public static string HexadecimalToDecimal(string input)
        {
            try
            {
                return Convert.ToInt32(input, 16).ToString();
            }
            catch
            {
                throw new FormatException("Input is not a valid hexadecimal number.");
            }
        }

        // Helpers
        private static bool IsBinary(string input)
        {
            return input.All(c => c == '0' || c == '1');
        }
    }
}
