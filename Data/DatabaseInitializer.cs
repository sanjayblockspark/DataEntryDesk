using System.Data;
using System.Data.OleDb;
using System.Runtime.InteropServices;
using Serilog;

namespace DataEntryDesk.Data;

/// <summary>
/// Creates the MS Access database file and all tables/indexes on first run.
/// Safe to call on every startup — it skips objects that already exist.
/// </summary>
public static class DatabaseInitializer
{
    // ─── Public Entry Point ────────────────────────────────────────────────────

    public static void Initialize()
    {
        string dbPath = AppSettings.Instance.DatabasePath;
        string? dir   = Path.GetDirectoryName(dbPath);

        // Ensure containing directory exists
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        // Create the .accdb file if it doesn't exist
        if (!File.Exists(dbPath))
        {
            Log.Information("Database not found. Creating new database at {Path}", dbPath);
            
            // 1. Try copying from a template in the base folder if available
            string baseTemplate = Path.Combine(AppContext.BaseDirectory, "Database", "DataEntryDesk.accdb");
            if (File.Exists(baseTemplate) && !string.Equals(Path.GetFullPath(baseTemplate), Path.GetFullPath(dbPath), StringComparison.OrdinalIgnoreCase))
            {
                Log.Information("Copying database template from {TemplatePath}", baseTemplate);
                File.Copy(baseTemplate, dbPath, overwrite: true);
            }
            else
            {
                CreateAccessDatabase(dbPath);
            }
        }

        // Create / verify schema
        using var conn = DatabaseConnection.GetOpenConnection();
        CreateTablesIfNotExist(conn);
        CreateIndexesIfNotExist(conn);
        SeedDocumentSequences(conn);

        Log.Information("Database initialization complete.");
    }

    // ─── Database File Creation (DAO or ADOX COM Interop) ─────────────────────

    private static void CreateAccessDatabase(string dbPath)
    {
        // Try DAO first, as Microsoft Access Database Engine installs DAO but often omits ADOX COM registration
        Type? daoType = Type.GetTypeFromProgID("DAO.DBEngine.120");
        if (daoType != null)
        {
            Log.Information("Creating database via DAO.DBEngine.120...");
            dynamic dbe = Activator.CreateInstance(daoType)!;
            try
            {
                dynamic db = dbe.CreateDatabase(dbPath, ";langid=0x0409");
                db.Close();
                Log.Information("Access database created successfully via DAO.");
                return;
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Failed to create database via DAO. Trying ADOX fallback...");
            }
            finally
            {
                Marshal.ReleaseComObject(dbe);
            }
        }

        // Fallback to ADOX
        Type? catalogType = Type.GetTypeFromProgID("ADOX.Catalog");
        if (catalogType == null)
        {
            throw new InvalidOperationException(
                "Microsoft Access Database Engine (ACE OLEDB) is not installed on this machine.\n\n" +
                "Please download and install:\n" +
                "Microsoft Access Database Engine 2016 Redistributable\n" +
                "https://www.microsoft.com/en-us/download/details.aspx?id=54920\n\n" +
                "Make sure to install the x86 (32-bit) version to match this application.");
        }

        dynamic catalog = Activator.CreateInstance(catalogType)!;
        try
        {
            string connStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};";
            catalog.Create(connStr);
            Log.Information("Empty Access database created at {Path} via ADOX.", dbPath);
        }
        finally
        {
            Marshal.ReleaseComObject(catalog);
        }
    }

    // ─── Table Creation ───────────────────────────────────────────────────────

    private static void CreateTablesIfNotExist(OleDbConnection conn)
    {
        var existingTables = GetExistingTableNames(conn);

        if (!existingTables.Contains("PartyMaster"))
        {
            ExecuteDDL(conn, @"
                CREATE TABLE PartyMaster (
                    [PartyID]        AUTOINCREMENT PRIMARY KEY,
                    [PartyName]      VARCHAR(255)  NOT NULL,
                    [Mobile]         VARCHAR(20),
                    [Address]        LONGCHAR,
                    [OpeningBalance] CURRENCY      DEFAULT 0,
                    [IsActive]       YESNO         DEFAULT TRUE,
                    [CreatedDate]    DATETIME,
                    [UpdatedDate]    DATETIME
                )");
            Log.Information("Table PartyMaster created.");
        }

        if (!existingTables.Contains("BillMaster"))
        {
            ExecuteDDL(conn, @"
                CREATE TABLE BillMaster (
                    [BillID]      AUTOINCREMENT PRIMARY KEY,
                    [BillNo]      VARCHAR(30)   NOT NULL,
                    [PartyID]     INTEGER       NOT NULL,
                    [BillDate]    DATETIME,
                    [TotalAmount] CURRENCY      DEFAULT 0,
                    [CreatedDate] DATETIME
                )");
            Log.Information("Table BillMaster created.");
        }

        if (!existingTables.Contains("BillDetails"))
        {
            ExecuteDDL(conn, @"
                CREATE TABLE BillDetails (
                    [BillDetailID] AUTOINCREMENT PRIMARY KEY,
                    [BillID]       INTEGER      NOT NULL,
                    [SrNo]         INTEGER      NOT NULL,
                    [ItemName]     VARCHAR(255) NOT NULL,
                    [Note]         LONGCHAR,
                    [Qty]          CURRENCY     DEFAULT 1,
                    [Price]        CURRENCY     DEFAULT 0,
                    [Total]        CURRENCY     DEFAULT 0
                )");
            Log.Information("Table BillDetails created.");
        }
        else
        {
            // Ensure Qty and Total columns exist for existing database files
            TryExecuteDDL(conn, "ALTER TABLE BillDetails ADD COLUMN [Qty] CURRENCY DEFAULT 1");
            TryExecuteDDL(conn, "ALTER TABLE BillDetails ADD COLUMN [Total] CURRENCY DEFAULT 0");
        }

        if (!existingTables.Contains("PaymentMaster"))
        {
            ExecuteDDL(conn, @"
                CREATE TABLE PaymentMaster (
                    [PaymentID]   AUTOINCREMENT PRIMARY KEY,
                    [PaymentNo]   VARCHAR(30)  NOT NULL,
                    [PartyID]     INTEGER      NOT NULL,
                    [PaymentDate] DATETIME,
                    [Amount]      CURRENCY     DEFAULT 0,
                    [Note]        LONGCHAR,
                    [PaymentMode] VARCHAR(20)  DEFAULT 'CASH',
                    [CreatedDate] DATETIME
                )");
            Log.Information("Table PaymentMaster created.");
        }

        if (!existingTables.Contains("DocumentSequence"))
        {
            ExecuteDDL(conn, @"
                CREATE TABLE DocumentSequence (
                    [SequenceID]   AUTOINCREMENT PRIMARY KEY,
                    [DocumentType] VARCHAR(20)  NOT NULL,
                    [Year]         INTEGER      NOT NULL,
                    [LastNumber]   INTEGER      DEFAULT 0
                )");
            Log.Information("Table DocumentSequence created.");
        }
    }

    // ─── Index Creation ───────────────────────────────────────────────────────

    private static void CreateIndexesIfNotExist(OleDbConnection conn)
    {
        // We use a try-catch per index because Access returns an error if the index already exists
        TryExecuteDDL(conn, "CREATE INDEX idx_PartyName ON PartyMaster ([PartyName])");
        TryExecuteDDL(conn, "CREATE UNIQUE INDEX idx_BillNo ON BillMaster ([BillNo])");
        TryExecuteDDL(conn, "CREATE INDEX idx_BillPartyID ON BillMaster ([PartyID])");
        TryExecuteDDL(conn, "CREATE INDEX idx_BillDate ON BillMaster ([BillDate])");
        TryExecuteDDL(conn, "CREATE INDEX idx_BillDetailsID ON BillDetails ([BillID])");
        TryExecuteDDL(conn, "CREATE UNIQUE INDEX idx_PaymentNo ON PaymentMaster ([PaymentNo])");
        TryExecuteDDL(conn, "CREATE INDEX idx_PaymentPartyID ON PaymentMaster ([PartyID])");
        TryExecuteDDL(conn, "CREATE INDEX idx_PaymentDate ON PaymentMaster ([PaymentDate])");
        TryExecuteDDL(conn, "CREATE INDEX idx_DocSeqType ON DocumentSequence ([DocumentType], [Year])");
    }

    // ─── Sequence Seeding ─────────────────────────────────────────────────────

    private static void SeedDocumentSequences(OleDbConnection conn)
    {
        int currentYear = DateTime.Today.Year;
        EnsureSequenceExists(conn, "BILL",    currentYear);
        EnsureSequenceExists(conn, "PAYMENT", currentYear);
    }

    private static void EnsureSequenceExists(OleDbConnection conn, string docType, int year)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM DocumentSequence WHERE [DocumentType] = @t AND [Year] = @y";
        cmd.Parameters.AddWithValue("@t", docType);
        cmd.Parameters.AddWithValue("@y", year);
        int count = (int)cmd.ExecuteScalar()!;

        if (count == 0)
        {
            using var ins = conn.CreateCommand();
            ins.CommandText = "INSERT INTO DocumentSequence ([DocumentType], [Year], [LastNumber]) VALUES (@t, @y, 0)";
            ins.Parameters.AddWithValue("@t", docType);
            ins.Parameters.AddWithValue("@y", year);
            ins.ExecuteNonQuery();
            Log.Information("Seeded DocumentSequence for {Type}/{Year}", docType, year);
        }
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private static HashSet<string> GetExistingTableNames(OleDbConnection conn)
    {
        var tables = conn.GetSchema("Tables");
        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow row in tables.Rows)
        {
            string tableType = row["TABLE_TYPE"]?.ToString() ?? "";
            if (tableType == "TABLE")
                result.Add(row["TABLE_NAME"]?.ToString() ?? "");
        }
        return result;
    }

    private static void ExecuteDDL(OleDbConnection conn, string sql)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql.Trim();
        cmd.ExecuteNonQuery();
    }

    private static void TryExecuteDDL(OleDbConnection conn, string sql)
    {
        try
        {
            ExecuteDDL(conn, sql);
        }
        catch (OleDbException)
        {
            // Index likely already exists — safe to ignore
        }
    }
}
