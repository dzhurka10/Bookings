using Booking.Application.Features.Properties.Persistence;
using MediatR;

namespace Booking.Application.Features.Properties.Filter;

public record FilterPropertiesQuery(
    bool? IsActive = null,
    bool? IsApproved = null,
    decimal? MinAvgRating = null,
    int? MinReviewCount = null,
    int? MinBookingCount = null,
    int? MaxBookingCount = null,
    PropertyFilterSort Sort = PropertyFilterSort.Default,
    int Take = 50
) : IRequest<IReadOnlyList<PropertyFilterResultDto>>;
