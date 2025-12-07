using System;
using System.Globalization;
using SimpleAgeCalculator.Services;
using SimpleAgeCalculator.Models;

namespace SimpleAgeCalculator.UI
{
    public static class ConsoleUI
    {
        public static DateTime? AskBirthDate()
        {
            Console.Write("Enter your birth date (DD-MM-YYYY): ");
            string input = Console.ReadLine() ?? "";

            if (DateTime.TryParseExact(input, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthDate))
            {
                return birthDate;
            }
            else
            {
                Console.WriteLine("Invalid date format. Please try again.");
                return null;
            }
        }

        public static void ShowResult(DateTime birthDate, AgeResult age, string zodiac)
        {
            Console.WriteLine("===== RESULT =====");
            Console.WriteLine($"Birth Date        : {birthDate:dd-MM-yyyy}");
            Console.WriteLine($"Age               : {age}");
            Console.WriteLine($"Total Months Lived: {age.TotalMonths} months");
            Console.WriteLine($"Zodiac            : {zodiac}");
        }

        public static bool AskRepeat()
        {
            Console.Write("Do you want to calculate again? (y/n): ");
            string input = Console.ReadLine() ?? "";
            
            return input.Equals("y", StringComparison.OrdinalIgnoreCase) || 
                   input.Equals("yes", StringComparison.OrdinalIgnoreCase);
        }
    }
}