using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using TournamentService.Application.Services;
using TournamentService.Application.Services.Abstractions;
using TournamentService.Application.Services.Mapping;
using TournamentService.Domain.Repositories.Abstractions.Repositories;
using TournamentService.Infrastructure.EntityFramework;
using TournamentService.Infrastructure.EntityFramework.RepositoriesEF;
using TournamentService.WebHost.Helpers;

var builder = WebApplication.CreateBuilder(args);
var databaseProvider = builder.Configuration["Database:Provider"] ?? "PostgreSQL";
var usesSqlite = string.Equals(databaseProvider, "SQLite", StringComparison.OrdinalIgnoreCase);
var usesPostgreSql = string.Equals(databaseProvider, "PostgreSQL", StringComparison.OrdinalIgnoreCase);
var connectionString = builder.Configuration.GetConnectionString(nameof(ApplicationDbContext));

if (!usesSqlite && !usesPostgreSql)
{
    throw new InvalidOperationException(
        $"Database provider '{databaseProvider}' is not supported. Use SQLite or PostgreSQL.");
}

if (usesPostgreSql && string.IsNullOrWhiteSpace(connectionString))
{
    builder.Configuration.AddJsonFile(
        Path.Combine("..", "NotificationService.WebHost", "appsettings.json"),
        optional: true,
        reloadOnChange: true);
    connectionString = builder.Configuration.GetConnectionString(nameof(ApplicationDbContext));
}

if (usesSqlite && string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = "Data Source=tournamentservice-dev.db";
}

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        $"Connection string '{nameof(ApplicationDbContext)}' is not configured.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (usesSqlite)
    {
        options.UseSqlite(connectionString);
        return;
    }

    options.UseNpgsql(
        connectionString,
        npgsql => npgsql.MigrationsAssembly("TournamentService.Infrastructure.EntityFramework"));
});

builder.Services.AddAutoMapper(configuration =>
    configuration.AddProfile<ApplicationProfile>());

builder.Services.AddScoped<IOrganizerRepository, OrganizerRepository>();
builder.Services.AddScoped<IOrganizerApplicationService, OrganizerApplicationService>();
builder.Services.AddScoped<ITournamentRepository, TournamentRepository>();
builder.Services.AddScoped<ITournamentApplicationService, TournamentApplicationService>();
builder.Services.AddScoped<IBracketRepository, BracketRepository>();
builder.Services.AddScoped<IBracketApplicationService, BracketApplicationService>();

builder.Services.AddControllers();
builder.Services.AddAuthorization();
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:5173"];
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "TournamentService API",
        Description = "API for managing tournament organizers, tournaments, and brackets."
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger"));
}

app.UseCors("Frontend");
app.UseAuthorization();
app.MapControllers();
app.MigrateDatabase<ApplicationDbContext>();

app.Run();
