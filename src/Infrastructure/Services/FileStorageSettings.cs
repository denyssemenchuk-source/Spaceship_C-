namespace Infrastructure.Services;

public class FileStorageSettings
{
    public const string SectionName = "FileStorage";

    /// <summary>Root directory where uploaded files are stored.</summary>
    public string RootPath { get; set; } = "uploads";
}
