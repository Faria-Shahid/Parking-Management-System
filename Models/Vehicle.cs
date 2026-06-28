public abstract class Vehicle{
    public int Id {get;set;}
    public required string PlateNumber {get;set;}
    public required string OwnerName {get;set;}
    public abstract VehicleSize Size {get;}
}