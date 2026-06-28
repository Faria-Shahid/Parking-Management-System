public class CompactParkingSpot : ParkingSpot
{
    public override bool CanFit(Vehicle vehicle) => vehicle.Size == VehicleSize.Small;
}
