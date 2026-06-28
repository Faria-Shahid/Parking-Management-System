public class DailyFeeCalculator : IFeeCalculation
{
    public decimal CalculateFee(DateTime entryTime, DateTime exitTime)
    {
        decimal days = (decimal)Math.Ceiling((exitTime - entryTime).TotalDays);
        return days * 500;
    }
}
