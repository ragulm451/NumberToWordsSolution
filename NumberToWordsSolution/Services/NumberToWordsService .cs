using System;

namespace NumberToWordsSolution.Services
{
    public class NumberToWordsService : INumberToWordsService
    {
        private static readonly string[] Units =
        {
            "", "One", "Two", "Three", "Four", "Five",
            "Six", "Seven", "Eight", "Nine"
        };

        private static readonly string[] Teens =
        {
            "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen",
            "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen"
        };

        private static readonly string[] Tens =
        {
            "", "", "Twenty", "Thirty", "Forty",
            "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"
        };

        public string Convert(decimal amount)
        {
            int dollars = (int)Math.Floor(amount);

            int cents = (int)Math.Round((amount - dollars) * 100);

            string dollarWords = ConvertWholeNumber(dollars);

            string result = dollars == 1
                ? dollarWords.ToUpper() + " DOLLAR"
                : dollarWords.ToUpper() + " DOLLARS";

            if (cents > 0)
            {
                string centWords = ConvertWholeNumber(cents);

                result += cents == 1
                    ? " AND " + centWords.ToUpper() + " CENT"
                    : " AND " + centWords.ToUpper() + " CENTS";
            }

            return result;
        }

        private string ConvertWholeNumber(int number)
        {
            if (number == 0)
                return "Zero";

            if (number < 10)
                return Units[number];

            if (number < 20)
                return Teens[number - 10];

            if (number < 100)
            {
                return Tens[number / 10] +
                       ((number % 10 > 0)
                           ? "-" + Units[number % 10]
                           : "");
            }

            if (number < 1000)
            {
                return Units[number / 100] + " Hundred" +
                       ((number % 100 > 0)
                           ? " And " + ConvertWholeNumber(number % 100)
                           : "");
            }

            if (number < 1000000)
            {
                return ConvertWholeNumber(number / 1000) + " Thousand" +
                       ((number % 1000 > 0)
                           ? " " + ConvertWholeNumber(number % 1000)
                           : "");
            }

            if (number < 1000000000)
            {
                return ConvertWholeNumber(number / 1000000) + " Million" +
                       ((number % 1000000 > 0)
                           ? " " + ConvertWholeNumber(number % 1000000)
                           : "");
            }

            return "Number too large";
        }
    }
}