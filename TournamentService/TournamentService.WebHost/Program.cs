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
var connectionString = builder.Configuration.GetConnectionString(nameof(ApplicationDbContext));

if (string.IsNullOrWhiteSpace(connectionString))
{
    builder.Configuration.AddJsonFile(
        Path.Combine("..", "NotificationService.WebHost", "appsettings.json"),
        optional: true,
        reloadOnChange: true);
    connectionString = builder.Configuration.GetConnectionString(nameof(ApplicationDbContext));
}

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        $"Connection string '{nameof(ApplicationDbContext)}' is not configured.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        connectionString,
        npgsql => npgsql.MigrationsAssembly("TournamentService.Infrastructure.EntityFramework")));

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

app.UseAuthorization();
app.MapControllers();
app.MigrateDatabase<ApplicationDbContext>();

app.Run();
