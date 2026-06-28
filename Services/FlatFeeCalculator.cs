public class FlatFeeCalculator : IFeeCalculation
{
    public decimal CalculateFee(DateTime entryTime, DateTime exitTime) => 200;
}
