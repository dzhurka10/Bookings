using Booking.Application.Features.Reviews.Create;
using MediatR;
namespace Booking.Api.Reviews;

public static class ReviewEndpoints
{
    public static void MapReviewEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/reviews", async (
            CreateReviewCommand command,
            IMediator mediator) =>
        {
            var reviewId = await mediator.Send(command);

            return Results.Ok(reviewId);
        });
    }
}