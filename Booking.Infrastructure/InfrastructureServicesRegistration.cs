using Booking.Application.Abstractions;
using Booking.Application.Contracts;
using Booking.Application.Features.Bookings.Persistence;
using Booking.Application.Features.Properties.Persistence;
using Booking.Application.Features.Reviews.Persistence;
using Booking.Application.Features.Roles.Persistence;
using Booking.Application.Features.Users.Persistence;
using Booking.Infrastructure.Contracts;
using Booking.Infrastructure.Contracts.AuthService;
using Booking.Infrastructure.Data;
using Booking.Infrastructure.Estates;
using Booking.Infrastructure.Hubs;
using Booking.Infrastructure.Persistence.Repositories;
using Booking.Infrastructure.Repositories;
using Booking.Infrastructure.Services;
using Booking.Infrastructure.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;


namespace Booking.Infrastructure;

public static class InfrastructureServicesRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<BookingDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                x => x.MigrationsAssembly("Booking.Infrastructure")
            )
        );

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAuthManager, AuthManager>();
        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddSingleton<IUserIdProvider, SignalRUserIdProvider>();

        return services;
    }

    public static IServiceCollection ConfigureJWT(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("JwtConfig");
        var secretKey = jwtSettings["SecretKey"];

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey =
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!)),
                ClockSkew = TimeSpan.Zero
            };

            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;

                    if (!string.IsNullOrWhiteSpace(accessToken) &&
                        path.StartsWithSegments("/notifications"))
                    {
                        context.Token = accessToken;
                    }

                    return Task.CompletedTask;
                }
            };
        });

        services.AddAuthorization();

        return services;
    }
}