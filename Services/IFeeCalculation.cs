public interface IFeeCalculation
{
    decimal CalculateFee(DateTime entryTime, DateTime exitTime);
}
