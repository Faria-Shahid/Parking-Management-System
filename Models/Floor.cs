public class Floor
{
    public int Id { get; set; }
    public int ParkingLotId { get; set; }
    public ParkingLot? ParkingLot { get; set; }
    public List<ParkingSpot> ParkingSpots { get; set; } = new();
}
