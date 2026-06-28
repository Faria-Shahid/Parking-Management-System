public class HourlyFeeCalculator : IFeeCalculation
{
    public decimal CalculateFee(DateTime entryTime, DateTime exitTime)
    {
        decimal hours = (decimal)Math.Ceiling((exitTime - entryTime).TotalHours);
        return hours * 50;
    }
}
