using System;

namespace PracticalWork2.Operations
{
    public class DecimalToHexadecimal : Conversion
    {
        public DecimalToHexadecimal(string name, string definition) : base(name, definition, new BinaryInputValidator())
        {
        }

        public override string Change(string input)
        {
            int number = Int32.Parse(input);

            char[] hexChars = "0123456789ABCDEF".ToCharArray();

            if (number == 0) return "0";

            string hexString = "";

            while (number > 0)
            {
                int remainder = number % 16;
                hexString = remainder + hexString;
                number /= 16;
            }

            return hexString;
        }
    }
}