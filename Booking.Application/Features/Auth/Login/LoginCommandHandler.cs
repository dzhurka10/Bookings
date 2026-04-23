using Booking.Application.Abstractions;
using Booking.Application.Features.Users.Persistence;
using Booking.Domain.UserRoles;
using Booking.Domain.Users;
using MediatR;

namespace Booking.Application.Features.Auth.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IAuthManager _authManager;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IAuthManager authManager)
    {
        _userRepository = userRepository;
        _authManager = authManager;
    }

    public async Task<LoginResponseDto> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(
     request.Email,
     cancellationToken);

        if (user is null)
            throw new UnauthorizedAccessException("Invalid credentials");

        var isValidPassword = BCrypt.Net.BCrypt.Verify(
            request.Password,
            user.PasswordHash);

        if (!isValidPassword)
            throw new UnauthorizedAccessException("Invalid credentials");

        var token = _authManager.GenerateToken(user);

        return new LoginResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            Token = token,
            UserRoles = user.UserRoles
        .Select(ur => ur.Role.Name)
        .ToList()
        };
    }
}