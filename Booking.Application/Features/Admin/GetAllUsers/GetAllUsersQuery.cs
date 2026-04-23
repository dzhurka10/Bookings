using MediatR;

namespace Booking.Application.Features.Admin.GetAllUsers;

public record GetAllUsersQuery() : IRequest<List<UserDto>>;