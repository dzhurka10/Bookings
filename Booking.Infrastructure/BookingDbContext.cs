using Booking.Domain.Addresses;
using Booking.Domain.Bookings;
using Booking.Domain.Estates;
using Booking.Domain.OwnerProfiles;
using Booking.Domain.Reviews;
using Booking.Domain.Roles;
using Booking.Domain.UserRoles;
using Booking.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Data;

public class BookingDbContext : DbContext
{
    public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<OwnerProfile> OwnerProfiles { get; set; }
    public DbSet<PropertyEntity> Properties { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<BookingEntity> Bookings { get; set; }
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>()
        .HasOne(u => u.OwnerProfile)
        .WithOne(op => op.User)
        .HasForeignKey<OwnerProfile>(op => op.UserId);

        builder.Entity<User>()
        .HasIndex(u => u.Email)
        .IsUnique();

        builder.Entity<UserRole>()
        .HasKey(ur => new { ur.UserId, ur.RoleId });

        builder.Entity<UserRole>()
        .HasOne(ur => ur.User)
        .WithMany(u => u.UserRoles)
        .HasForeignKey(ur => ur.UserId);

        builder.Entity<UserRole>()
        .HasOne(ur => ur.Role)
        .WithMany(r => r.UserRoles)
        .HasForeignKey(ur => ur.RoleId);

        builder.Entity<PropertyEntity>()
        .HasOne(p => p.Owner)
        .WithMany(u => u.OwnedProperties)
        .HasForeignKey(p => p.OwnerId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<PropertyEntity>()
        .HasOne(p => p.Address)
        .WithMany(a => a.Properties)
        .HasForeignKey(p => p.AddressId);

        builder.Entity<BookingEntity>()
        .HasOne(b => b.Guest)
        .WithMany(u => u.GuestBookings)
        .HasForeignKey(b => b.GuestId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<BookingEntity>()
        .HasOne(b => b.Property)
        .WithMany(p => p.Bookings)
        .HasForeignKey(b => b.PropertyId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<BookingEntity>()
        .HasOne(b => b.Review)
        .WithOne(r => r.Booking)
        .HasForeignKey<Review>(r => r.BookingId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Review>()
        .HasOne(r => r.Guest)
        .WithMany(u => u.Reviews)
        .HasForeignKey(r => r.GuestId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Review>()
        .HasIndex(r => r.BookingId)
        .IsUnique();

    }

}