public class ParkingTicketResponseDto
{
    public int Id { get; set; }
    public string PlateNumber { get; set; }
    public string OwnerName { get; set; }
    public int SpotId { get; set; }
    public string SpotType { get; set; }
    public int FloorId { get; set; }
    public DateTime EntryTime { get; set; }
    public DateTime? ExitTime { get; set; }
    public string FeeType { get; set; }
    public decimal? Fee { get; set; }
}
