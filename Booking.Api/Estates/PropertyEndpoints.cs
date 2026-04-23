using Booking.Application.Features.Properties.Create;
using Booking.Application.Features.Properties.Filter;
using Booking.Application.Features.Properties.Search;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Booking.Api.Estates;

public static class PropertyEndpoints
{
    public static void MapPropertyEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/properties", async (
            CreatePropertyCommand command,
            ISender sender) =>
        {
            var propertyId = await sender.Send(command);

            return Results.Ok(propertyId);
        });

        app.MapGet("/properties/search", async (
            [AsParameters] SearchPropertiesQuery query,
            ISender sender) =>
        {
            var result = await sender.Send(query);
            return Results.Ok(result);
        });

        app.MapGet("/properties/filter", async (
            [AsParameters] FilterPropertiesQuery query,
            ISender sender) =>
        {
            var result = await sender.Send(query);
            return Results.Ok(result);
        });
    }
}