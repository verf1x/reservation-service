using ReservationService.Domain;
using ReservationService.Domain.Events;
using ReservationService.Domain.Venues;
using ReservationService.Infrastructure.Postgres;
using EventId = ReservationService.Domain.Events.EventId;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddScoped(_ =>
    new ReservationServiceDbContext(builder.Configuration.GetConnectionString("ReservationServiceDb")!));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Reservation Service API"));
}

app.MapPost("/users", (ReservationServiceDbContext dbContext) =>
{
    var social = new SocialNetwork
    {
        Name = "GitHub",
        Url = "https://github.com"
    };
});

app.MapPost("/event", (ReservationServiceDbContext dbContext) =>
{
    dbContext.Add(
        new Event(
            new EventId(Guid.NewGuid()),
            new VenueId(Guid.Parse("8bb07e4a-0e98-4040-bc69-f70e7f03171d")),
            new EventDetails(10, "test"),
            "test",
            DateTime.UtcNow,
            new ConferenceInfo("Kirill", "EffCore")));

    dbContext.Add(
        new Event(
            new EventId(Guid.NewGuid()),
            new VenueId(Guid.Parse("8bb07e4a-0e98-4040-bc69-f70e7f03171d")),
            new EventDetails(10, "test"),
            "test",
            DateTime.UtcNow,
            new OnlineInfo("url")));

    dbContext.Add(
        new Event(
            new EventId(Guid.NewGuid()),
            new VenueId(Guid.Parse("8bb07e4a-0e98-4040-bc69-f70e7f03171d")),
            new EventDetails(10, "test"),
            "test",
            DateTime.UtcNow,
            new ConcertInfo("Test")));

    dbContext.SaveChanges();
});

app.MapControllers();

app.Run();