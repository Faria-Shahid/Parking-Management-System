public static class FeeCalculatorFactory
{
    public static IFeeCalculation GetCalculator(FeeType feeType)
    {
        return feeType switch
        {
            FeeType.Hourly => new HourlyFeeCalculator(),
            FeeType.Daily => new DailyFeeCalculator(),
            FeeType.Flat => new FlatFeeCalculator(),
            _ => throw new ArgumentException("Invalid fee type")
        };
    }
}
