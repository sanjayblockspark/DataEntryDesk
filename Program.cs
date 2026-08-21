using Microsoft.Extensions.Configuration;
using Serilog;
using DataEntryDesk.Data;
using DataEntryDesk.Forms;

namespace DataEntryDesk;

static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // 1. Setup WinForms baseline settings
        ApplicationConfiguration.Initialize();

        // 2. Load settings from appsettings.json
        string baseDir = AppContext.BaseDirectory;
        var builder = new ConfigurationBuilder()
            .SetBasePath(baseDir)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        var configuration = builder.Build();

        AppSettings.Load(configuration);

        // 3. Setup Logger
        Log.Logger = new LoggerConfiguration()
            .WriteTo.File(
                path: AppSettings.Instance.LogPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: AppSettings.Instance.LogRetainedDays)
            .CreateLogger();

        Log.Information("DataEntryDesk starting up...");

        try
        {
            // 4. Initialize Database (create file, tables, indexes, sequences)
            DatabaseInitializer.Initialize();

            // 5. Initialize Service Locator (repositories, services)
            ServiceLocator.Initialize();

            // 6. Start UI Loop
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly");
            MessageBox.Show(
                "Something went wrong while starting the application.\n\nPlease check Logs/app.log for details.",
                "Startup Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
