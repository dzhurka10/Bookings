using Booking.Domain.Estates;

namespace Booking.Domain.PropertyImages;

public class PropertyImage
{
    public Guid Id { get; set; }

    public Guid PropertyId { get; set; }
    public PropertyEntity Property { get; set; } = null!;

    public string ImageUrl { get; set; } = null!;
}