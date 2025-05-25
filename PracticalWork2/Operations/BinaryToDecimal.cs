using System;

namespace PracticalWork2.Operations
{
    public class BinaryToDecimal : Conversion
    {
        public BinaryToDecimal(string name, string definition) : base(name, definition, new BinaryInputValidator())
        {
        }

        public override string Change(string input)
        {
            int decimalNumber = Int32.Parse(input);

            if (decimalNumber == 0)
            {
                return "0";
            }

            string binaryResult = "";
            int number = Math.Abs(decimalNumber);

            while (number > 0)
            {
                int remainder = number % 2;
                binaryResult = remainder + binaryResult;
                number /= 2;
            }

            if (decimalNumber < 0)
            {
                binaryResult = "-" + binaryResult;
            }

            return binaryResult;
        }
    }
}