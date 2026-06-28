using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/parking")]
public class ParkingController : ControllerBase
{
    private readonly IParkingService _parkingService;

    public ParkingController(IParkingService parkingService)
    {
        _parkingService = parkingService;
    }

    [Authorize]
    [HttpPost("park")]
    public async Task<ActionResult<ParkResponseDto>> Park([FromBody] VehicleCheckInDto dto)
    {
        ParkResponseDto ticket = await _parkingService.ParkVehicleAsync(dto);
        return StatusCode(201, ticket);
    }

    [Authorize]
    [HttpPut("exit/{ticketId}")]
    public async Task<ActionResult<ExitResponseDto>> Exit(int ticketId)
    {
        ExitResponseDto ticket = await _parkingService.ExitVehicleAsync(ticketId);
        return Ok(ticket);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<ActiveVehicleDto>>> GetActiveVehicles()
    {
        var vehicles = await _parkingService.GetActiveVehiclesAsync();
        return Ok(vehicles);
    }

    [HttpGet("ticket/{ticketId}")]
    public async Task<ActionResult<ParkingTicketResponseDto>> GetTicketById(int ticketId)
    {
        ParkingTicketResponseDto ticket = await _parkingService.GetTicketByIdAsync(ticketId);
        return Ok(ticket);
    }
}