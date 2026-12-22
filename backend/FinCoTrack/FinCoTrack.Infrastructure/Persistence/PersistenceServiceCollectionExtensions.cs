using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinCoTrack.Infrastructure.Persistence;

public static class PersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddFinCoTrackPersistence(
        this IServiceCollection services,
        IConfiguration configuration,
        string connectionStringName)
    {
        var connectionString = configuration.GetConnectionString(connectionStringName)
            ?? throw new InvalidOperationException(
                $"Falta la cadena de conexión '{connectionStringName}'.");

        var providerName = configuration["Database:Provider"]?.Trim();
        IDatabaseProvider databaseProvider = providerName?.ToUpperInvariant() switch
        {
            "POSTGRESQL" => new PostgreSqlDatabaseProvider(),
            null or "" => throw new InvalidOperationException(
                "Falta la configuración 'Database:Provider'."),
            _ => throw new InvalidOperationException(
                $"El proveedor de base de datos '{providerName}' no está soportado.")
        };

        services.AddSingleton<IDatabaseProvider>(databaseProvider);
        services.AddDbContext<FinCoTrackDbContext>((serviceProvider, options) =>
        {
            serviceProvider.GetRequiredService<IDatabaseProvider>()
                .Configure(options, connectionString);
        });

        return services;
    }
}
