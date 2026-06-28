public abstract class ParkingSpot
{
    public int Id {get;set;}
    public int FloorId {get;set;}
    public Floor? Floor {get;set;}
    public Boolean IsOccupied {get;private set;}

    public void Occupy()
    {
        if (IsOccupied)
            throw new ParkingSpaceException("Spot is already occupied.");

        IsOccupied = true;
    }

    public void Free()
    {
        if (!IsOccupied)
            throw new ParkingSpaceException("Spot is already free.");

        IsOccupied = false;
    }

    public abstract Boolean CanFit(Vehicle vehicle);
}