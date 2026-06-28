public class ParkingTicket(int parkingSpotId, int vehicleId, DateTime entryTime, FeeType feeType)
{
    public int Id {get;set;}
    public int ParkingSpotId {get;set;} = parkingSpotId;
    public ParkingSpot? ParkingSpot {get;set;}
    public int VehicleId {get;set;} = vehicleId;
    public Vehicle? Vehicle {get;set;}
    public DateTime EntryTime {get;set;} = entryTime;
    // Nullable because exit time would be null at the time of object creation
    public DateTime? ExitTime {get;set;}
    public FeeType FeeType {get;set;} = feeType;
    // Decimal is same as double but has floating point precision
    public decimal? Fee{get;set;}

    
    
}