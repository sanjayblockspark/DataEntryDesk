using Serilog;

namespace DataEntryDesk.Services;

/// <summary>
/// Handles database backup — copies the .accdb file with a timestamped filename.
/// </summary>
public class BackupService
{
    /// <summary>
    /// Copies the database to the specified destination directory.
    /// Returns (success, message, backupFilePath).
    /// </summary>
    public (bool Success, string Message, string BackupPath) Backup(string destinationDirectory)
    {
        try
        {
            string sourcePath = AppSettings.Instance.DatabasePath;

            if (!File.Exists(sourcePath))
                return (false, "Database file not found at: " + sourcePath, "");

            if (!Directory.Exists(destinationDirectory))
                Directory.CreateDirectory(destinationDirectory);

            string timestamp  = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string backupName = $"DataEntryDesk_Backup_{timestamp}.accdb";
            string backupPath = Path.Combine(destinationDirectory, backupName);

            File.Copy(sourcePath, backupPath, overwrite: false);

            Log.Information("Database backed up to {Path}", backupPath);
            return (true, $"Backup created successfully:\n{backupPath}", backupPath);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Backup failed");
            return (false, "Backup failed: " + ex.Message, "");
        }
    }
}
