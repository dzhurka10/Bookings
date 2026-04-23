namespace Booking.Application.Features.Properties.Persistence;

public sealed class PropertyFilterCriteria
{
    public bool? IsActive { get; init; }
    public bool? IsApproved { get; init; }
    public decimal? MinAvgRating { get; init; }
    public int? MinReviewCount { get; init; }
    public int? MinBookingCount { get; init; }
    public int? MaxBookingCount { get; init; }
    public PropertyFilterSort Sort { get; init; } = PropertyFilterSort.Default;
    public int Take { get; init; } = 50;
}
