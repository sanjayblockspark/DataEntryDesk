using System.Data.OleDb;
using Serilog;

namespace DataEntryDesk.Services;

/// <summary>
/// Thread-safe, transaction-safe document number generator.
/// Uses the DocumentSequence table to produce unique sequential numbers.
/// Format: BILL-2026-000001 | PAY-2026-000001
/// </summary>
public class NumberGeneratorService
{
    private static readonly object _lock = new();

    // ─── Public API ──────────────────────────────────────────────────────────

    /// <summary>
    /// Generates and persists the next number for the given document type.
    /// This is the real, consuming call — use before inserting the record.
    /// </summary>
    public string GenerateNext(string documentType)
    {
        lock (_lock)
        {
            int year       = DateTime.Today.Year;
            int nextNumber = IncrementSequence(documentType, year);
            return Format(documentType, year, nextNumber);
        }
    }

    /// <summary>
    /// Returns what the next number would be without consuming it.
    /// Safe to call for UI display before the user commits the record.
    /// </summary>
    public string Peek(string documentType)
    {
        lock (_lock)
        {
            int year       = DateTime.Today.Year;
            int lastNumber = GetLastNumber(documentType, year);
            return Format(documentType, year, lastNumber + 1);
        }
    }

    // ─── Private Helpers ─────────────────────────────────────────────────────

    /// <summary>
    /// Increments the LastNumber in DocumentSequence inside a transaction and returns the new value.
    /// </summary>
    private static int IncrementSequence(string documentType, int year)
    {
        string connStr = AppSettings.Instance.GetConnectionString();
        using var conn  = new OleDbConnection(connStr);
        conn.Open();

        using var trans = conn.BeginTransaction();
        try
        {
            // Ensure the row exists for this year
            EnsureSequenceRow(conn, trans, documentType, year);

            // Read current LastNumber
            int currentLast;
            using (var readCmd = new OleDbCommand(
                "SELECT LastNumber FROM DocumentSequence WHERE DocumentType = @t AND [Year] = @y",
                conn, trans))
            {
                readCmd.Parameters.AddWithValue("@t", documentType);
                readCmd.Parameters.AddWithValue("@y", year);
                currentLast = Convert.ToInt32(readCmd.ExecuteScalar()!);
            }

            int nextNumber = currentLast + 1;

            // Update
            using (var updCmd = new OleDbCommand(
                "UPDATE DocumentSequence SET LastNumber = @n WHERE DocumentType = @t AND [Year] = @y",
                conn, trans))
            {
                updCmd.Parameters.AddWithValue("@n", nextNumber);
                updCmd.Parameters.AddWithValue("@t", documentType);
                updCmd.Parameters.AddWithValue("@y", year);
                updCmd.ExecuteNonQuery();
            }

            trans.Commit();
            Log.Debug("NumberGenerator: {Type}-{Year} → {Next}", documentType, year, nextNumber);
            return nextNumber;
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    private static int GetLastNumber(string documentType, int year)
    {
        string connStr = AppSettings.Instance.GetConnectionString();
        using var conn = new OleDbConnection(connStr);
        conn.Open();

        EnsureSequenceRow(conn, null, documentType, year);

        using var cmd = new OleDbCommand(
            "SELECT LastNumber FROM DocumentSequence WHERE DocumentType = @t AND [Year] = @y",
            conn);
        cmd.Parameters.AddWithValue("@t", documentType);
        cmd.Parameters.AddWithValue("@y", year);
        var result = cmd.ExecuteScalar();
        return result == null || result is DBNull ? 0 : Convert.ToInt32(result);
    }

    private static void EnsureSequenceRow(OleDbConnection conn, OleDbTransaction? trans, string docType, int year)
    {
        using var checkCmd = new OleDbCommand(
            "SELECT COUNT(*) FROM DocumentSequence WHERE DocumentType = @t AND [Year] = @y",
            conn, trans!);
        checkCmd.Parameters.AddWithValue("@t", docType);
        checkCmd.Parameters.AddWithValue("@y", year);
        int count = Convert.ToInt32(checkCmd.ExecuteScalar()!);

        if (count == 0)
        {
            using var insCmd = new OleDbCommand(
                "INSERT INTO DocumentSequence (DocumentType, [Year], LastNumber) VALUES (@t, @y, 0)",
                conn, trans!);
            insCmd.Parameters.AddWithValue("@t", docType);
            insCmd.Parameters.AddWithValue("@y", year);
            insCmd.ExecuteNonQuery();
        }
    }

    private static string Format(string documentType, int year, int number)
    {
        string prefix = documentType switch
        {
            "BILL"    => "BILL",
            "PAYMENT" => "PAY",
            _         => documentType
        };
        return $"{prefix}-{year}-{number:D6}";
    }
}
