public class VehicleAlreadyExitedException : Exception
{
    public VehicleAlreadyExitedException(int ticketId)
        : base($"Ticket {ticketId} has already been closed.") { }
}
