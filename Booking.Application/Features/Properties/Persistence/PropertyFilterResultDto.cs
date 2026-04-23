namespace Booking.Application.Features.Properties.Persistence;

public sealed class PropertyFilterResultDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string Description { get; init; } = null!;
    public string PropertyType { get; init; } = null!;
    public decimal PricePerNight { get; init; }
    public int MaxGuests { get; init; }
    public bool IsActive { get; init; }
    public bool IsApproved { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public int BookingCount { get; init; }
    public int ReviewCount { get; init; }
    public double AverageRating { get; init; }
}
