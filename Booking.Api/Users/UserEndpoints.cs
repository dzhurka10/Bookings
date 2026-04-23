using Booking.Application.Features.Users.Register;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace Booking.Api.Users;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/users");

        group.MapRegisterUser();
    }

    #region REGISTER

    public static RouteHandlerBuilder MapRegisterUser(this RouteGroupBuilder group)
    {
        return group.MapPost("/register", async (
            [FromBody] RegisterUserCommand command,
            ISender sender) =>
        {
            var userId = await sender.Send(command);

            return Results.Created($"/v1/users/{userId}", userId);
        });
    }

    #endregion
}