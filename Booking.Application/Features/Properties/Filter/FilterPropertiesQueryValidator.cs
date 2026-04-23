using FluentValidation;

namespace Booking.Application.Features.Properties.Filter;

public class FilterPropertiesQueryValidator : AbstractValidator<FilterPropertiesQuery>
{
    public FilterPropertiesQueryValidator()
    {
        RuleFor(x => x.Take)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.MinAvgRating)
            .InclusiveBetween(0, 5)
            .When(x => x.MinAvgRating.HasValue);

        RuleFor(x => x.MinReviewCount)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinReviewCount.HasValue);

        RuleFor(x => x.MinBookingCount)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinBookingCount.HasValue);

        RuleFor(x => x.MaxBookingCount)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxBookingCount.HasValue);

        RuleFor(x => x)
            .Must(x => !x.MinBookingCount.HasValue || !x.MaxBookingCount.HasValue ||
                       x.MaxBookingCount >= x.MinBookingCount)
            .WithMessage("MaxBookingCount must be greater than or equal to MinBookingCount.");
    }
}
