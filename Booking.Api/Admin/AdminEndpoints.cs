using Booking.Application.Features.Admin.AssignRole;
using Booking.Application.Features.Admin.SuspendUser;
using Booking.Application.Features.Admin.DeleteUser;
using Booking.Application.Features.Admin.GetAllUsers;
using MediatR;

namespace Booking.Api.Admin;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this IEndpointRouteBuilder app)
    {

        app.MapGet("/admin/users", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new GetAllUsersQuery());
            return Results.Ok(result);
        })
        .RequireAuthorization("AdminOnly");



        app.MapPost("/admin/assign-role", async (
            AssignRoleCommand command,
            IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return Results.Ok(result);
        })
        .RequireAuthorization("AdminOnly");


        app.MapPost("/admin/suspend-user", async (
            SuspendUserCommand command,
            IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return Results.Ok(result);
        })
        .RequireAuthorization("AdminOnly");



        app.MapDelete("/admin/{userId}", async (
            Guid userId,
            IMediator mediator) =>
        {
            var result = await mediator.Send(
                new DeleteUserCommand(userId));

            return Results.Ok(result);
        })
        .RequireAuthorization("AdminOnly");
    }
}