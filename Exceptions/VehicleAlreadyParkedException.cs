public class VehicleAlreadyParkedException : Exception
{
    public VehicleAlreadyParkedException(string plateNumber)
        : base($"Vehicle with plate {plateNumber} is already parked.") { }
}
