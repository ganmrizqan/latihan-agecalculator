using System;
using SimpleAgeCalculator.UI;
using SimpleAgeCalculator.Services;

namespace SimpleAgeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            bool repeat = true;
            
            while (repeat)
            {
                Console.Clear();
                Console.WriteLine("=== KALKULATOR UMUR & ZODIAC ===\n");

                var birthDate = ConsoleUI.AskBirthDate();
                if(!birthDate.HasValue)
                {
                    Console.WriteLine("\nPush ENTER to try again...");
                    Console.ReadLine();
                    continue;
                }

                var age = AgeCalculator.CalculateAge(birthDate.Value, DateTime.Today);
                var zodiac = ZodiacCalculator.GetZodiac(birthDate.Value);

                ConsoleUI.ShowResult(birthDate.Value, age, zodiac);
                
                repeat = ConsoleUI.AskRepeat();
            }

            Console.WriteLine("\nThank you for using the Age & Zodiac Calculator. Goodbye!");
            Console.ReadLine();
        }
    }
}