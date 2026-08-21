using System.Data.OleDb;

namespace DataEntryDesk.Data;

/// <summary>
/// Provides open OleDbConnection instances using settings from AppSettings.
/// Callers are responsible for disposing the connection.
/// </summary>
public static class DatabaseConnection
{
    /// <summary>
    /// Creates and opens a new OleDbConnection.
    /// </summary>
    public static OleDbConnection GetOpenConnection()
    {
        string connStr = AppSettings.Instance.GetConnectionString();
        var connection = new OleDbConnection(connStr);
        connection.Open();
        return connection;
    }

    /// <summary>
    /// Creates an OleDbConnection without opening it.
    /// </summary>
    public static OleDbConnection GetConnection()
    {
        string connStr = AppSettings.Instance.GetConnectionString();
        return new OleDbConnection(connStr);
    }
}
