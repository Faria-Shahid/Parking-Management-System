public interface IParkingService
{
    public Task<ParkResponseDto> ParkVehicleAsync(VehicleCheckInDto dto);
    public Task<ExitResponseDto> ExitVehicleAsync(int ticketId);
    public Task<IEnumerable<ActiveVehicleDto>> GetActiveVehiclesAsync();
    public Task<ParkingTicketResponseDto> GetTicketByIdAsync(int ticketId);
}
