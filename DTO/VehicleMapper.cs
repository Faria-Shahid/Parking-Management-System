public static class VehicleMapper
{
    public static Vehicle ToEntity(VehicleCheckInDto dto)
    {
        if (dto.VehicleType == VehicleType.Car)
            return new Car { PlateNumber = dto.PlateNumber, OwnerName = dto.OwnerName };
        else if (dto.VehicleType == VehicleType.Motorcycle)
            return new Motorcycle { PlateNumber = dto.PlateNumber, OwnerName = dto.OwnerName };
        else if (dto.VehicleType == VehicleType.Truck)
            return new Truck { PlateNumber = dto.PlateNumber, OwnerName = dto.OwnerName };
        else
            throw new ArgumentException("Invalid vehicle type");
    }
}
