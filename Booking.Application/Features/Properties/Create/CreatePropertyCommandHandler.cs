using Booking.Application.Features.Properties.Persistence;
using Booking.Domain.Estates;
using MediatR;

namespace Booking.Application.Features.Properties.Create;

public class CreatePropertyCommandHandler
    : IRequestHandler<CreatePropertyCommand, Guid>
{
    private readonly IPropertyRepository _propertyRepository;

    public CreatePropertyCommandHandler(IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }

    public async Task<Guid> Handle(
        CreatePropertyCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Property;
        if (!TimeSpan.TryParse(dto.CheckInTime, out var checkInTime))
            throw new InvalidOperationException("CheckInTime must be a valid time (for example '14:00:00').");

        if (!TimeSpan.TryParse(dto.CheckOutTime, out var checkOutTime))
            throw new InvalidOperationException("CheckOutTime must be a valid time (for example '10:00:00').");

        var property = new PropertyEntity
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            PropertyType = dto.PropertyType,
            OwnerId = dto.OwnerId,
            MaxGuests = dto.MaxGuests,
            CheckInTime = checkInTime,
            CheckOutTime = checkOutTime,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var amenity in dto.Amenities)
        {
            property.Amenities.Add(amenity);
        }

        await _propertyRepository.AddAsync(property, cancellationToken);

        return property.Id;
    }
}