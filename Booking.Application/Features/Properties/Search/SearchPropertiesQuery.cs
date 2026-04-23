using Booking.Application.Features.Properties.Persistence;
using MediatR;

namespace Booking.Application.Features.Properties.Search;

public record SearchPropertiesQuery(
    string? SearchTerm = null,
    string? City = null,
    string? Country = null,
    decimal? MinPricePerNight = null,
    decimal? MaxPricePerNight = null,
    int? MinMaxGuests = null,
    int Take = 50
) : IRequest<IReadOnlyList<PropertySearchResultDto>>;
