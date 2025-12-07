namespace SimpleAgeCalculator.Models
{
    public class AgeResult
    {
        public int Years { get; set; }
        public int Months { get; set; }
        public int Days { get; set; }

        public int TotalMonths => Years * 12 + Months;

        public override string ToString()
        {
            return $"{Years} Years, {Months} Months, {Days} Days";
        }
    }
}