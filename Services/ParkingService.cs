using Microsoft.EntityFrameworkCore;

public class ParkingService : IParkingService
{
    private readonly AppDbContext _context;

    public ParkingService(AppDbContext context)
    {
        _context = context;
    }

    private async Task<ParkingSpot> FindAvailableSpotAsync(Vehicle vehicle)
    {
        var availableSpots = await _context.ParkingSpots
                                           .Where(s => !s.IsOccupied)
                                           .ToListAsync();

        ParkingSpot? spot = availableSpots.FirstOrDefault(s => s.CanFit(vehicle));

        if (spot == null) throw new ParkingSpotNotFoundException("No available spot for this vehicle.");

        return spot;
    }

    private async Task<ParkingTicket> GetTicketWithSpotAsync(int ticketId)
    {
        ParkingTicket? ticket = await _context.ParkingTickets
            .Include(t => t.ParkingSpot)
            .Include(t => t.Vehicle)
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket == null) throw new TicketNotFoundException(ticketId);

        return ticket;
    }

    public async Task<ParkResponseDto> ParkVehicleAsync(VehicleCheckInDto dto)
    {
        bool alreadyParked = await _context.ParkingTickets
                                           .AnyAsync(t => t.Vehicle!.PlateNumber == dto.PlateNumber
                                                     && t.ExitTime == null);

        if (alreadyParked) throw new VehicleAlreadyParkedException(dto.PlateNumber);

        await using var transaction = await _context.Database.BeginTransactionAsync();

        Vehicle? vehicle = await _context.Vehicles.FirstOrDefaultAsync(v => v.PlateNumber == dto.PlateNumber);
        if (vehicle == null)
        {
            vehicle = VehicleMapper.ToEntity(dto);
            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();
        }

        ParkingSpot spot = await FindAvailableSpotAsync(vehicle);
        spot.Occupy();

        ParkingTicket ticket = new ParkingTicket(spot.Id, vehicle.Id, DateTime.UtcNow, dto.FeeType);

        _context.ParkingTickets.Add(ticket);
        _context.ParkingSpots.Update(spot);
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        ticket.Vehicle = vehicle;
        ticket.ParkingSpot = spot;

        return ParkingTicketMapper.ToParkResponse(ticket);
    }

    public async Task<ExitResponseDto> ExitVehicleAsync(int ticketId)
    {
        ParkingTicket ticket = await GetTicketWithSpotAsync(ticketId);

        if (ticket.ExitTime != null) throw new VehicleAlreadyExitedException(ticketId);

        DateTime exitTime = DateTime.UtcNow;
        ticket.ExitTime = exitTime;

        ParkingSpot spot = ticket.ParkingSpot!;
        spot.Free();

        IFeeCalculation calculator = FeeCalculatorFactory.GetCalculator(ticket.FeeType);
        ticket.Fee = calculator.CalculateFee(ticket.EntryTime, exitTime);

        _context.ParkingTickets.Update(ticket);
        _context.ParkingSpots.Update(spot);
        await _context.SaveChangesAsync();

        return ParkingTicketMapper.ToExitResponse(ticket);
    }

    public async Task<ParkingTicketResponseDto> GetTicketByIdAsync(int ticketId)
    {
        ParkingTicket ticket = await GetTicketWithSpotAsync(ticketId);
        return ParkingTicketMapper.ToTicketResponse(ticket);
    }

    public async Task<IEnumerable<ActiveVehicleDto>> GetActiveVehiclesAsync()
    {
        var tickets = await _context.ParkingTickets
            .Where(t => t.ExitTime == null)
            .Include(t => t.Vehicle)
            .Include(t => t.ParkingSpot)
            .ToListAsync();

        return tickets.Select(ParkingTicketMapper.ToActiveVehicleDto);
    }
}
