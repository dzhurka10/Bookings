using Booking.Application.Features.Properties.Persistence;
using MediatR;

namespace Booking.Application.Features.Properties.Search;

public class SearchPropertiesQueryHandler
    : IRequestHandler<SearchPropertiesQuery, IReadOnlyList<PropertySearchResultDto>>
{
    private readonly IPropertyRepository _propertyRepository;

    public SearchPropertiesQueryHandler(IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }

    public Task<IReadOnlyList<PropertySearchResultDto>> Handle(
        SearchPropertiesQuery request,
        CancellationToken cancellationToken)
    {
        var criteria = new PropertySearchCriteria
        {
            SearchTerm = request.SearchTerm,
            City = request.City,
            Country = request.Country,
            MinPricePerNight = request.MinPricePerNight,
            MaxPricePerNight = request.MaxPricePerNight,
            MinMaxGuests = request.MinMaxGuests,
            Take = request.Take
        };

        return _propertyRepository.SearchAsync(criteria, cancellationToken);
    }
}
