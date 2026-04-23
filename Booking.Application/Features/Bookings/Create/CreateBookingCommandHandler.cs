using Booking.Application.Abstractions;
using Booking.Application.Features.Bookings.Persistence;
using Booking.Application.Features.Users.Persistence;
using Booking.Domain.Bookings;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Booking.Application.Features.Bookings.Create;

public class CreateBookingCommandHandler
    : IRequestHandler<CreateBookingCommand, Guid>
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IEmailService _emailService;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;
    private readonly ILogger<CreateBookingCommandHandler> _logger;

    public CreateBookingCommandHandler(
        IBookingRepository bookingRepository,
        IEmailService emailService,
        IUserRepository userRepository,
        INotificationService notificationService,
        ILogger<CreateBookingCommandHandler> logger)
    {
        _bookingRepository = bookingRepository;
        _emailService = emailService;
        _userRepository = userRepository;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<Guid> Handle(
        CreateBookingCommand request,
        CancellationToken cancellationToken)
    {

        var existsOverlap = await _bookingRepository.ExistsOverlapAsync(
            request.PropertyId,
            request.StartDate,
            request.EndDate,
            cancellationToken);

        if (existsOverlap)
            throw new InvalidOperationException("Property already booked for selected dates.");

        var property = await _bookingRepository.GetPropertyByIdAsync(
            request.PropertyId, cancellationToken);
        if (property == null)
            throw new InvalidOperationException("Property not found.");

        var user = await _userRepository.GetByIdAsync(request.GuestId, cancellationToken);
        if (user == null)
            throw new InvalidOperationException("User not found.");

        if (string.IsNullOrWhiteSpace(user.Email))
            throw new InvalidOperationException("Guest has no valid email address.");


        var booking = new BookingEntity
        {
            Id = Guid.NewGuid(),
            PropertyId = property.Id,
            Property = property,
            GuestId = user.Id,
            Guest = user,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            GuestCount = request.GuestCount,
            CleaningFee = request.CleaningFee,
            AmenitiesUpCharge = request.AmenitiesUpCharge,
            PriceForPeriod = request.PriceForPeriod,
            TotalPrice = request.TotalPrice,
            CreatedAt = DateTime.UtcNow,
            LastModifiedAt = DateTime.UtcNow,
            CreatedOnUtc = DateTime.UtcNow
        };

        booking.BookingStatuses.Add(BookingStatus.Pending);

    
        await _bookingRepository.AddAsync(booking, cancellationToken);

        try
        {
            await _emailService.SendBookingConfirmationEmail(
                user.Email,
                request.StartDate,
                request.EndDate);

            await _notificationService.SendAsync(
                user.Id.ToString(),
                "Booking Confirmed",
                $"Your booking from {request.StartDate:d} to {request.EndDate:d} is confirmed.");
        }
        catch (Exception ex)
        {
          
            _logger.LogError(ex, "Failed to send confirmation email to {Email}", user.Email);
        }

        return booking.Id;
    }
}