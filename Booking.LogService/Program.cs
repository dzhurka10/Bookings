using Booking.LogService.Kafka;
using Booking.LogService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<KafkaLogOptions>(builder.Configuration.GetSection("Kafka"));
builder.Services.AddSingleton<ILogStore, InMemoryLogStore>();
builder.Services.AddHostedService<KafkaLogConsumerService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/logs/errors", (ILogStore store, int take = 100) =>
{
    var safeTake = Math.Clamp(take, 1, 500);
    return Results.Ok(store.GetErrors(safeTake));
});

app.MapGet("/logs/database", (ILogStore store, int take = 100) =>
{
    var safeTake = Math.Clamp(take, 1, 500);
    return Results.Ok(store.GetDatabaseLogs(safeTake));
});

app.MapGet("/logs/all", (ILogStore store, int take = 100) =>
{
    var safeTake = Math.Clamp(take, 1, 500);
    return Results.Ok(new
    {
        Errors = store.GetErrors(safeTake),
        Database = store.GetDatabaseLogs(safeTake)
    });
});

app.Run();
