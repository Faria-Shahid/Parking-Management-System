public static class ParkingTicketMapper
{
    public static ParkResponseDto ToParkResponse(ParkingTicket ticket)
    {
        return new ParkResponseDto
        {
            Id = ticket.Id,
            PlateNumber = ticket.Vehicle!.PlateNumber,
            OwnerName = ticket.Vehicle.OwnerName,
            SpotId = ticket.ParkingSpotId,
            SpotType = ticket.ParkingSpot!.GetType().Name,
            FloorId = ticket.ParkingSpot.FloorId,
            EntryTime = ticket.EntryTime,
            FeeType = ticket.FeeType.ToString()
        };
    }

    public static ExitResponseDto ToExitResponse(ParkingTicket ticket)
    {
        return new ExitResponseDto
        {
            Id = ticket.Id,
            PlateNumber = ticket.Vehicle!.PlateNumber,
            OwnerName = ticket.Vehicle.OwnerName,
            SpotId = ticket.ParkingSpotId,
            SpotType = ticket.ParkingSpot!.GetType().Name,
            FloorId = ticket.ParkingSpot.FloorId,
            EntryTime = ticket.EntryTime,
            ExitTime = ticket.ExitTime!.Value,
            FeeType = ticket.FeeType.ToString(),
            Fee = ticket.Fee!.Value
        };
    }

    public static ParkingTicketResponseDto ToTicketResponse(ParkingTicket ticket)
    {
        return new ParkingTicketResponseDto
        {
            Id = ticket.Id,
            PlateNumber = ticket.Vehicle!.PlateNumber,
            OwnerName = ticket.Vehicle.OwnerName,
            SpotId = ticket.ParkingSpotId,
            SpotType = ticket.ParkingSpot!.GetType().Name,
            FloorId = ticket.ParkingSpot.FloorId,
            EntryTime = ticket.EntryTime,
            ExitTime = ticket.ExitTime,
            FeeType = ticket.FeeType.ToString(),
            Fee = ticket.Fee
        };
    }

    public static ActiveVehicleDto ToActiveVehicleDto(ParkingTicket ticket)
    {
        return new ActiveVehicleDto
        {
            TicketId = ticket.Id,
            PlateNumber = ticket.Vehicle!.PlateNumber,
            VehicleType = ticket.Vehicle.GetType().Name,
            EntryTime = ticket.EntryTime,
            FloorId = ticket.ParkingSpot!.FloorId
        };
    }
}
