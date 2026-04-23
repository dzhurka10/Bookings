using Booking.Application.Features.Properties.Persistence;
using MediatR;

namespace Booking.Application.Features.Properties.Filter;

public class FilterPropertiesQueryHandler
    : IRequestHandler<FilterPropertiesQuery, IReadOnlyList<PropertyFilterResultDto>>
{
    private readonly IPropertyRepository _propertyRepository;

    public FilterPropertiesQueryHandler(IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }

    public Task<IReadOnlyList<PropertyFilterResultDto>> Handle(
        FilterPropertiesQuery request,
        CancellationToken cancellationToken)
    {
        var criteria = new PropertyFilterCriteria
        {
            IsActive = request.IsActive,
            IsApproved = request.IsApproved,
            MinAvgRating = request.MinAvgRating,
            MinReviewCount = request.MinReviewCount,
            MinBookingCount = request.MinBookingCount,
            MaxBookingCount = request.MaxBookingCount,
            Sort = request.Sort,
            Take = request.Take
        };

        return _propertyRepository.FilterAsync(criteria, cancellationToken);
    }
}
