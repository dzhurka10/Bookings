using Booking.Application.Features.Bookings.Create;
using MediatR;

namespace Booking.Api.Bookings;

public static class BookingEndpoints
{
    public static void MapBookingEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/bookings", async (
            CreateBookingCommand command,
            ISender sender) =>
        {
            var bookingId = await sender.Send(command);

            return Results.Ok(bookingId);
        });
    }
}