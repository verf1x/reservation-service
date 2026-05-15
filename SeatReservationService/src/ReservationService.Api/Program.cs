using ReservationService.Application;
using ReservationService.Application.Database;
using ReservationService.Application.Events;
using ReservationService.Application.Events.Queries;
using ReservationService.Application.Reservations;
using ReservationService.Application.Reservations.Commands;
using ReservationService.Application.Seats;
using ReservationService.Application.Venues;
using ReservationService.Infrastructure.Postgres;
using ReservationService.Infrastructure.Postgres.Database;
using ReservationService.Infrastructure.Postgres.Repositories;
using ReservationService.Infrastructure.Postgres.Seeding;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddScoped(_ =>
    new ReservationServiceDbContext(builder.Configuration.GetConnectionString("ReservationServiceDb")!));

builder.Services.AddScoped<IReadDbContext, ReservationServiceDbContext>(_ =>
    new ReservationServiceDbContext(builder.Configuration.GetConnectionString("ReservationServiceDb")!));

builder.Services.AddSingleton<IDbConnectionFactory, NpgSqlConnectionFactory>();
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

builder.Services.AddScoped<ITransactionManager, TransactionManager>();

// builder.Services.AddScoped<IVenuesRepository, NpgSqlVenuesRepository>();
builder.Services.AddScoped<IVenuesRepository, VenuesRepository>();
builder.Services.AddScoped<IEventsRepository, EventsRepository>();
builder.Services.AddScoped<IReservationsRepository, ReservationsRepository>();
builder.Services.AddScoped<ISeatsRepository, SeatsRepository>();

builder.Services.AddScoped<CreateVenueHandler>();
builder.Services.AddScoped<UpdateVenueNameHandler>();
builder.Services.AddScoped<UpdateVenueNameByPrefixHandler>();
builder.Services.AddScoped<UpdateVenueNameHandler>();
builder.Services.AddScoped<ReserveHandler>();
builder.Services.AddScoped<ReserveAdjacentSeatsHandler>();
builder.Services.AddScoped<GetEventByIdHandler>();
builder.Services.AddScoped<GetEventByIdHandlerDapper>();
builder.Services.AddScoped<GetEventsHandler>();
builder.Services.AddScoped<GetEventsHandlerDapper>();

builder.Services.AddScoped<ISeeder, ReservationSeeder>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Reservation Service API"));

    if (args.Contains("--seeding"))
    {
        await app.Services.RunSeeding();
    }
}

app.MapControllers();

app.Run();