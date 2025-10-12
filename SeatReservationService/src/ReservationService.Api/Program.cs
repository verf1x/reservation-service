using ReservationService.Application;
using ReservationService.Application.Database;
using ReservationService.Infrastructure.Postgres;
using ReservationService.Infrastructure.Postgres.Database;
using ReservationService.Infrastructure.Postgres.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddScoped(_ =>
    new ReservationServiceDbContext(builder.Configuration.GetConnectionString("ReservationServiceDb")!));

builder.Services.AddSingleton<IDbConnectionFactory, NpgSqlConnectionFactory>();

builder.Services.AddScoped<IVenuesRepository, NpgSqlVenuesRepository>();
// builder.Services.AddScoped<IVenuesRepository, EfCoreVenuesRepository>();

builder.Services.AddScoped<CreateVenueHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Reservation Service API"));
}

app.MapControllers();

app.Run();