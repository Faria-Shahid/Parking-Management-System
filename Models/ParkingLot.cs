public class ParkingLot
{
    public int Id {get;set;}
    public required string Name {get;set;}
    public List<Floor> Floors {get;set;} =  new();
}