namespace DataEntryDesk;

/// <summary>
/// Application-wide settings loaded from appsettings.json.
/// </summary>
public class AppSettings
{
    private static AppSettings? _instance;

    public static AppSettings Instance => _instance
        ?? throw new InvalidOperationException("AppSettings not initialized. Call Load() first.");

    // ─── Database ─────────────────────────────────────────────────────────────
    public string DatabasePath { get; set; } = @"Database\DataEntryDesk.accdb";

    // ─── Company ──────────────────────────────────────────────────────────────
    public string CompanyName    { get; set; } = "Your Company Name";
    public string CompanyAddress { get; set; } = "Your Company Address";
    public string CompanyPhone   { get; set; } = "+91 00000 00000";
    public string CompanyEmail   { get; set; } = "info@yourcompany.com";

    // ─── Logging ──────────────────────────────────────────────────────────────
    public string LogPath         { get; set; } = @"Logs\app.log";
    public int    LogRetainedDays { get; set; } = 30;

    // ─── Load from configuration ───────────────────────────────────────────────
    public static void Load(Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        _instance = new AppSettings
        {
            DatabasePath     = configuration["Database:Path"]      ?? @"Database\DataEntryDesk.accdb",
            CompanyName      = configuration["Company:Name"]       ?? "Your Company Name",
            CompanyAddress   = configuration["Company:Address"]    ?? "Your Company Address",
            CompanyPhone     = configuration["Company:Phone"]      ?? "",
            CompanyEmail     = configuration["Company:Email"]      ?? "",
            LogPath          = configuration["Logging:Path"]       ?? @"Logs\app.log",
            LogRetainedDays  = int.TryParse(configuration["Logging:RetainedDays"], out int d) ? d : 30
        };

        // Make database path absolute relative to the executable directory
        if (!Path.IsPathRooted(_instance.DatabasePath))
        {
            string baseDir = AppContext.BaseDirectory;
            _instance.DatabasePath = Path.Combine(baseDir, _instance.DatabasePath);
        }

        // Make log path absolute
        if (!Path.IsPathRooted(_instance.LogPath))
        {
            string baseDir = AppContext.BaseDirectory;
            _instance.LogPath = Path.Combine(baseDir, _instance.LogPath);
        }
    }

    /// <summary>
    /// Returns the full OLEDB connection string.
    /// </summary>
    public string GetConnectionString()
    {
        return $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={DatabasePath};Persist Security Info=False;";
    }
}
