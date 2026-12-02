using Microsoft.EntityFrameworkCore;

namespace TournamentService.WebHost.Helpers;

public static class MigrationManager
{
    public static IHost MigrateDatabase<TContext>(this IHost host)
        where TContext : DbContext
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TContext>();
        if (context.Database.ProviderName == "Microsoft.EntityFrameworkCore.Sqlite")
            context.Database.EnsureCreated();
        else
            context.Database.Migrate();
        return host;
    }
}
