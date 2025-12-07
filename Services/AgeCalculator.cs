using System;
using SimpleAgeCalculator.Models;

namespace SimpleAgeCalculator.Services
{
    public static class AgeCalculator
    {
        public static AgeResult CalculateAge(DateTime birthDate, DateTime today)
        {
            if (birthDate > today)
                throw new ArgumentException("Birth date cannot be in the future.");

            int years = today.Year - birthDate.Year;
            int months = today.Month - birthDate.Month;
            int days = today.Day - birthDate.Day;

            if (days < 0)
            {
                months--;
                var prev = today.AddMonths(-1);
                days += DateTime.DaysInMonth(prev.Year, (prev.Month == 1) ? 12 : prev.Month - 1);
            }

            if (months < 0)
            {
                years--;
                months += 12;
            }

            return new AgeResult
            {
                Years = years,
                Months = months,
                Days = days
            };
        }
    }
}