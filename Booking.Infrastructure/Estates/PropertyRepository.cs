using Booking.Application.Features.Properties.Persistence;
using Booking.Domain.Estates;
using Booking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Estates;

public class PropertyRepository : IPropertyRepository
{
    private readonly BookingDbContext _context;

    public PropertyRepository(BookingDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        PropertyEntity property,
        CancellationToken cancellationToken)
    {
        await _context.Properties.AddAsync(property, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PropertySearchResultDto>> SearchAsync(
        PropertySearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        var query = _context.Properties.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(criteria.SearchTerm))
        {
            var term = criteria.SearchTerm.Trim();
            query = query.Where(p =>
                p.Name.Contains(term) ||
                p.Description.Contains(term) ||
                p.PropertyType.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(criteria.City))
        {
            var city = criteria.City.Trim();
            query = query.Where(p => p.Address != null && p.Address.City.Contains(city));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Country))
        {
            var country = criteria.Country.Trim();
            query = query.Where(p => p.Address != null && p.Address.Country.Contains(country));
        }

        if (criteria.MinPricePerNight.HasValue)
            query = query.Where(p => p.PricePerNight >= criteria.MinPricePerNight.Value);

        if (criteria.MaxPricePerNight.HasValue)
            query = query.Where(p => p.PricePerNight <= criteria.MaxPricePerNight.Value);

        if (criteria.MinMaxGuests.HasValue)
            query = query.Where(p => p.MaxGuests >= criteria.MinMaxGuests.Value);

        var take = Math.Clamp(criteria.Take, 1, 100);

        return await query
            .OrderByDescending(p => p.IsApproved)
            .ThenBy(p => p.Name)
            .Take(take)
            .Select(p => new PropertySearchResultDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                PropertyType = p.PropertyType,
                PricePerNight = p.PricePerNight,
                MaxGuests = p.MaxGuests,
                IsActive = p.IsActive,
                IsApproved = p.IsApproved,
                City = p.Address != null ? p.Address.City : null,
                Country = p.Address != null ? p.Address.Country : null
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PropertyFilterResultDto>> FilterAsync(
        PropertyFilterCriteria criteria,
        CancellationToken cancellationToken)
    {
        var query = _context.Properties.AsNoTracking();

        if (criteria.IsActive.HasValue)
            query = query.Where(p => p.IsActive == criteria.IsActive.Value);

        if (criteria.IsApproved.HasValue)
            query = query.Where(p => p.IsApproved == criteria.IsApproved.Value);

        var projected = query.Select(p => new PropertyFilterResultDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            PropertyType = p.PropertyType,
            PricePerNight = p.PricePerNight,
            MaxGuests = p.MaxGuests,
            IsActive = p.IsActive,
            IsApproved = p.IsApproved,
            City = p.Address != null ? p.Address.City : null,
            Country = p.Address != null ? p.Address.Country : null,
            BookingCount = p.Bookings.Count,
            ReviewCount = p.Bookings.Count(b => b.Review != null),
            AverageRating = p.Bookings.Where(b => b.Review != null)
                .Average(b => (double?)b.Review!.Rating) ?? 0.0
        });

        if (criteria.MinAvgRating.HasValue)
        {
            var min = (double)criteria.MinAvgRating.Value;
            projected = projected.Where(x => x.AverageRating >= min);
        }

        if (criteria.MinReviewCount.HasValue)
            projected = projected.Where(x => x.ReviewCount >= criteria.MinReviewCount.Value);

        if (criteria.MinBookingCount.HasValue)
            projected = projected.Where(x => x.BookingCount >= criteria.MinBookingCount.Value);

        if (criteria.MaxBookingCount.HasValue)
            projected = projected.Where(x => x.BookingCount <= criteria.MaxBookingCount.Value);

        projected = criteria.Sort switch
        {
            PropertyFilterSort.BookingsMost => projected.OrderByDescending(x => x.BookingCount)
                .ThenBy(x => x.Name),
            PropertyFilterSort.BookingsLeast => projected.OrderBy(x => x.BookingCount)
                .ThenBy(x => x.Name),
            PropertyFilterSort.RatingHighest => projected.OrderByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.ReviewCount)
                .ThenBy(x => x.Name),
            PropertyFilterSort.RatingLowest => projected.OrderBy(x => x.AverageRating)
                .ThenBy(x => x.Name),
            _ => projected.OrderByDescending(x => x.IsApproved).ThenBy(x => x.Name)
        };

        var take = Math.Clamp(criteria.Take, 1, 100);

        return await projected.Take(take).ToListAsync(cancellationToken);
    }
}