public class ParkingTicket(int parkingSpotId, int vehicleId, DateTime entryTime, FeeType feeType)
{
    public int Id {get;set;}
    public int ParkingSpotId {get;set;} = parkingSpotId;
    public ParkingSpot? ParkingSpot {get;set;}
    public int VehicleId {get;set;} = vehicleId;
    public Vehicle? Vehicle {get;set;}
    public DateTime EntryTime {get;set;} = entryTime;
    public DateTime? ExitTime {get;set;}
    public FeeType FeeType {get;set;} = feeType;
    public decimal? Fee{get;set;}
}