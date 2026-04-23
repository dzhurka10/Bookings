using Booking.Domain.Estates;

namespace Booking.Application.Features.Properties.Persistence;

public interface IPropertyRepository
{
    Task AddAsync(PropertyEntity property, CancellationToken cancellationToken);

    Task<IReadOnlyList<PropertySearchResultDto>> SearchAsync(
        PropertySearchCriteria criteria,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<PropertyFilterResultDto>> FilterAsync(
        PropertyFilterCriteria criteria,
        CancellationToken cancellationToken);
}
