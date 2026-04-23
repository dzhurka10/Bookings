using Booking.Api.Admin;
using Booking.Api.Auth;
using Booking.Api.Bookings;
using Booking.Api.Estates;
using Booking.Api.Logging;
using Booking.Api.Middleware;
using Booking.Api.Reviews;
using Booking.Api.Users;
using Booking.Application;
using Booking.Infrastructure;
using Booking.Infrastructure.Hubs;
using System.Threading;

using var singleInstanceMutex = new Mutex(
    initiallyOwned: true,
    name: "Booking.Api.SingleInstance",
    createdNew: out var isPrimaryInstance);

if (!isPrimaryInstance)
{
    Console.WriteLine("Booking.Api is already running. Stop the existing instance first.");
    return;
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.ConfigureJWT(builder.Configuration);
builder.Services.Configure<KafkaLogOptions>(builder.Configuration.GetSection("Kafka"));
builder.Services.AddSingleton<IKafkaLogPublisher, KafkaLogPublisher>();
builder.Services.AddSingleton<ILoggerProvider, KafkaDbCommandLoggerProvider>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSignalR();



builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));
});


var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapUserEndpoints();
app.MapAuthEndpoints();
app.MapPropertyEndpoints();
app.MapBookingEndpoints();
app.MapReviewEndpoints();
app.MapAdminEndpoints();
app.MapHub<NotificationHub>("/notifications");

app.Run();