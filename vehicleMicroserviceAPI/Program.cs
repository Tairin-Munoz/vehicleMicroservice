using Dapper;
using vehicleMicroservice.Application.Services;
using vehicleMicroservice.Domain.Entities;
using vehicleMicroservice.Domain.Ports;
using vehicleMicroservice.Domain.Services;
using vehicleMicroservice.Infrastructure.Connection;
using vehicleMicroservice.Infrastructure.Persistance;

var builder = WebApplication.CreateBuilder(args);

// Dapper snake_case -> PascalCase
DefaultTypeMap.MatchNamesWithUnderscores = true;

// DB
var connectionString = builder.Configuration.GetConnectionString("PostgreSql");
var connectionManager = DatabaseConnectionManager.GetInstance(connectionString!);
builder.Services.AddSingleton(connectionManager);

// DI
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<IDbConnectionFactory, PostgreSqlConnection>();

// Validator
builder.Services.AddScoped<IValidator<Vehicle>, VehicleValidator>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
