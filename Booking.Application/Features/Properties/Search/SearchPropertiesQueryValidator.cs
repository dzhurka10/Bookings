using FluentValidation;

namespace Booking.Application.Features.Properties.Search;

public class SearchPropertiesQueryValidator : AbstractValidator<SearchPropertiesQuery>
{
    public SearchPropertiesQueryValidator()
    {
        RuleFor(x => x.Take)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.MinPricePerNight)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinPricePerNight.HasValue);

        RuleFor(x => x.MaxPricePerNight)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxPricePerNight.HasValue);

        RuleFor(x => x)
            .Must(x => !x.MinPricePerNight.HasValue || !x.MaxPricePerNight.HasValue ||
                       x.MaxPricePerNight >= x.MinPricePerNight)
            .WithMessage("MaxPricePerNight must be greater than or equal to MinPricePerNight.");

        RuleFor(x => x.MinMaxGuests)
            .GreaterThan(0)
            .When(x => x.MinMaxGuests.HasValue);
    }
}
