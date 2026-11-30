using Api.Modules.Errors;

namespace Api.Modules;

public static class SetupModule
{
    public static void SetupServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CorsSettings>(configuration.GetSection(CorsSettings.SectionName));
        var corsSettings = configuration.GetSection(CorsSettings.SectionName).Get<CorsSettings>() ?? new CorsSettings();

        services.AddControllers(options => options.Filters.Add<ValidationExceptionFilter>());
        services.AddCorsPolicy(corsSettings);
    }

    private static void AddCorsPolicy(this IServiceCollection services, CorsSettings settings)
    {
        services.AddCors(options =>
            options.AddDefaultPolicy(policy =>
            {
                if (settings.AllowedOrigins.Length > 0)
                {
                    policy.WithOrigins(settings.AllowedOrigins);
                }
                else
                {
                    policy.AllowAnyOrigin();
                }

                policy.AllowAnyHeader().AllowAnyMethod();
            }));
    }
}