using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Validators
{
    internal class NationalCodeValidator
    {
        public static bool IsValid(string nationalCode)
        {
            if (string.IsNullOrWhiteSpace(nationalCode))
                return false;

            if (nationalCode.Length != 10)
                return false;

            if (!nationalCode.All(char.IsDigit))
                return false;

            // Reject repeated digits
            if (nationalCode.Distinct().Count() == 1)
                return false;

            int sum = 0;

            for (int i = 0; i < 9; i++)
            {
                int digit = nationalCode[i] - '0';
                sum += digit * (10 - i);
            }

            int remainder = sum % 11;

            int controlDigit = nationalCode[9] - '0';

            int expectedDigit = remainder < 2
                ? remainder
                : 11 - remainder;

            return controlDigit == expectedDigit;
        }
    }
}
