public class HandicappedParkingSpot : ParkingSpot
{
    public override bool CanFit(Vehicle vehicle) => vehicle.Size != VehicleSize.Large;
}
