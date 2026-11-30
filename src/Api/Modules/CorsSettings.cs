namespace Api.Modules;

public class CorsSettings
{
    public const string SectionName = "Cors";

    /// <summary>Allowed origins. When empty, any origin is allowed (local development).</summary>
    public string[] AllowedOrigins { get; set; } = [];
}
