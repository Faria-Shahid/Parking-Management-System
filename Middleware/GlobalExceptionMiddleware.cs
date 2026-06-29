using Microsoft.AspNetCore.Mvc;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (UnauthorizedException ex)
        {
            await WriteProblem(context, 401, ex.Message);
        }
        catch (TicketNotFoundException ex)
        {
            await WriteProblem(context, 404, ex.Message);
        }
        catch (ParkingSpotNotFoundException ex)
        {
            await WriteProblem(context, 404, ex.Message);
        }
        catch (ParkingSpaceException ex)
        {
            await WriteProblem(context, 409, ex.Message);
        }
        catch (VehicleAlreadyParkedException ex)
        {
            await WriteProblem(context, 409, ex.Message);
        }
        catch (VehicleAlreadyExitedException ex)
        {
            await WriteProblem(context, 409, ex.Message);
        }
        catch (Exception ex)
        {
            await WriteProblem(context, 500, "An unexpected error occurred.");
        }
    }

    private static async Task WriteProblem(HttpContext context, int statusCode, string detail)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Detail = detail
        };

        await context.Response.WriteAsJsonAsync(problem);
    }
}
