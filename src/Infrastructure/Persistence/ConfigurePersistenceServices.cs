using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence;

public static class ConfigurePersistenceServices
{
    public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(
                connectionString,
                builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention());

        services.AddScoped<ApplicationDbContextInitialiser>();
        services.AddScoped<ITransactionManager, TransactionManager>();
        services.AddRepositories();
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<SpaceshipRepository>();
        services.AddScoped<ISpaceshipRepository>(provider => provider.GetRequiredService<SpaceshipRepository>());
        services.AddScoped<ISpaceshipQueries>(provider => provider.GetRequiredService<SpaceshipRepository>());

        services.AddScoped<FleetRepository>();
        services.AddScoped<IFleetRepository>(provider => provider.GetRequiredService<FleetRepository>());
        services.AddScoped<IFleetQueries>(provider => provider.GetRequiredService<FleetRepository>());
    }
}