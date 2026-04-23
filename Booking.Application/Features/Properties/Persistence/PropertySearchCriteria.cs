namespace Booking.Application.Features.Properties.Persistence;

public sealed class PropertySearchCriteria
{
    public string? SearchTerm { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public decimal? MinPricePerNight { get; init; }
    public decimal? MaxPricePerNight { get; init; }
    public int? MinMaxGuests { get; init; }
    public int Take { get; init; } = 50;
}
