public class ParkingLot
{
    public int Id {get;set;}
    public required string Name {get;set;}
    public ICollection<Floor> Floors {get;set;} = new List<Floor>();
}