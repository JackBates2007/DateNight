namespace DateNight.Models;

public class DateCalculator
{
    public string CoffeeCount { get; set; }
    public string DinnerCount { get; set; }
    public string MovieCount { get; set; }

    public string GetTotalCost()
    {
        
        decimal decCoffee, decDinner,  decMovie;

        if (!Decimal.TryParse(CoffeeCount, out decCoffee))
        {
            if (!string.IsNullOrEmpty(CoffeeCount))
            {
                throw new Exception("Invalid coffee cost");
            }
        }
        
        if (!Decimal.TryParse(DinnerCount, out decDinner))
        {
            if (!string.IsNullOrEmpty(DinnerCount))
            {
                throw new Exception("Invalid dinner cost");
            }
        }
        
        if (!Decimal.TryParse(MovieCount, out decMovie))
        {
            if (!string.IsNullOrEmpty(MovieCount))
            {
                throw new Exception("Invalid movie cost");
            }
        }
        return (decCoffee+decDinner+decMovie).ToString("c");
    }
}