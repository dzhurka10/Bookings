using Booking.Domain.Estates;

namespace Booking.Application.Features.Properties.Create;

public class CreatePropertyDto
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string PropertyType { get; set; } = null!;

    public Guid OwnerId { get; set; }

    public int MaxGuests { get; set; }

    public string CheckInTime { get; set; } = null!;
    public string CheckOutTime { get; set; } = null!;

    public List<Amenity> Amenities { get; set; } = new();
}