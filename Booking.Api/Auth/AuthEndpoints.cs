using Booking.Application.Features.Auth.Login;
using Booking.Application.Features.Auth.ChangePassword;
using Booking.Application.Features.Auth.RequestPasswordReset;
using Booking.Application.Features.Auth.ResetPassword;
using MediatR;

namespace Booking.Api.Auth;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/login", async (
            LoginCommand command,
            ISender sender) =>
        {
            var result = await sender.Send(command);

            return Results.Ok(result);
        });


        app.MapPost("/auth/forgot-password", async (
        RequestPasswordResetCommand command,
        IMediator mediator) =>
        {
            return Results.Ok(await mediator.Send(command));
        });

        app.MapPost("/auth/reset-password", async (
            ResetPasswordCommand command,
            IMediator mediator) =>
        {
            return Results.Ok(await mediator.Send(command));
        });

        app.MapPost("/auth/change-password", async (
            ChangePasswordCommand command,
            IMediator mediator) =>
        {
            return Results.Ok(await mediator.Send(command));
        });
    }


}