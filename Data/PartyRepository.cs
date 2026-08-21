using System.Data;
using System.Data.OleDb;
using DataEntryDesk.Models;

namespace DataEntryDesk.Data;

/// <summary>
/// Handles all database operations for PartyMaster.
/// </summary>
public class PartyRepository
{
    // ─── Read ──────────────────────────────────────────────────────────────────

    public List<Party> GetAll()
    {
        const string sql = @"
            SELECT PartyID, PartyName, Mobile, Address, OpeningBalance, IsActive, CreatedDate, UpdatedDate
            FROM PartyMaster
            ORDER BY PartyName";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        using var rdr  = cmd.ExecuteReader();
        return ReadParties(rdr);
    }

    public List<Party> GetActive()
    {
        const string sql = @"
            SELECT PartyID, PartyName, Mobile, Address, OpeningBalance, IsActive, CreatedDate, UpdatedDate
            FROM PartyMaster
            WHERE IsActive = TRUE
            ORDER BY PartyName";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        using var rdr  = cmd.ExecuteReader();
        return ReadParties(rdr);
    }

    public Party? GetById(int partyId)
    {
        const string sql = @"
            SELECT PartyID, PartyName, Mobile, Address, OpeningBalance, IsActive, CreatedDate, UpdatedDate
            FROM PartyMaster
            WHERE PartyID = @id";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", partyId);
        using var rdr = cmd.ExecuteReader();
        var list = ReadParties(rdr);
        return list.FirstOrDefault();
    }

    public List<Party> Search(string? partyName, string? mobile)
    {
        string sql = @"
            SELECT PartyID, PartyName, Mobile, Address, OpeningBalance, IsActive, CreatedDate, UpdatedDate
            FROM PartyMaster
            WHERE 1=1";

        var parameters = new List<(string, object)>();

        if (!string.IsNullOrWhiteSpace(partyName))
        {
            sql += " AND PartyName LIKE @name";
            parameters.Add(("@name", "%" + partyName.Trim() + "%"));
        }
        if (!string.IsNullOrWhiteSpace(mobile))
        {
            sql += " AND Mobile LIKE @mobile";
            parameters.Add(("@mobile", "%" + mobile.Trim() + "%"));
        }
        sql += " ORDER BY PartyName";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        foreach (var (pName, pVal) in parameters)
            cmd.Parameters.AddWithValue(pName, pVal);

        using var rdr = cmd.ExecuteReader();
        return ReadParties(rdr);
    }

    /// <summary>
    /// Returns parties whose name starts with the given prefix — used for AutoComplete.
    /// </summary>
    public List<Party> GetForAutoComplete(string prefix)
    {
        const string sql = @"
            SELECT PartyID, PartyName, Mobile, Address, OpeningBalance, IsActive, CreatedDate, UpdatedDate
            FROM PartyMaster
            WHERE IsActive = TRUE AND PartyName LIKE @prefix
            ORDER BY PartyName";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@prefix", prefix.Trim() + "%");
        using var rdr = cmd.ExecuteReader();
        return ReadParties(rdr);
    }

    // ─── Write ─────────────────────────────────────────────────────────────────

    public int Insert(Party party)
    {
        const string sql = @"
            INSERT INTO PartyMaster ([PartyName], [Mobile], [Address], [OpeningBalance], [IsActive], [CreatedDate], [UpdatedDate])
            VALUES (@name, @mobile, @address, @opening, @active, @created, @updated)";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        cmd.Parameters.Add("@name",    OleDbType.VarWChar, 255).Value = party.PartyName ?? "";
        cmd.Parameters.Add("@mobile",  OleDbType.VarWChar, 20).Value  = (object?)party.Mobile ?? DBNull.Value;
        cmd.Parameters.Add("@address", OleDbType.LongVarWChar).Value  = (object?)party.Address ?? DBNull.Value;
        cmd.Parameters.Add("@opening", OleDbType.Currency).Value       = party.OpeningBalance;
        cmd.Parameters.Add("@active",  OleDbType.Boolean).Value        = party.IsActive;
        cmd.Parameters.Add("@created", OleDbType.Date).Value           = DateTime.Now;
        cmd.Parameters.Add("@updated", OleDbType.Date).Value           = DateTime.Now;
        cmd.ExecuteNonQuery();

        return GetLastInsertedId(conn);
    }

    public void Update(Party party)
    {
        const string sql = @"
            UPDATE PartyMaster
            SET [PartyName]      = @name,
                [Mobile]         = @mobile,
                [Address]        = @address,
                [OpeningBalance] = @opening,
                [IsActive]       = @active,
                [UpdatedDate]    = @updated
            WHERE [PartyID] = @id";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        cmd.Parameters.Add("@name",    OleDbType.VarWChar, 255).Value = party.PartyName ?? "";
        cmd.Parameters.Add("@mobile",  OleDbType.VarWChar, 20).Value  = (object?)party.Mobile ?? DBNull.Value;
        cmd.Parameters.Add("@address", OleDbType.LongVarWChar).Value  = (object?)party.Address ?? DBNull.Value;
        cmd.Parameters.Add("@opening", OleDbType.Currency).Value       = party.OpeningBalance;
        cmd.Parameters.Add("@active",  OleDbType.Boolean).Value        = party.IsActive;
        cmd.Parameters.Add("@updated", OleDbType.Date).Value           = DateTime.Now;
        cmd.Parameters.Add("@id",      OleDbType.Integer).Value        = party.PartyID;
        cmd.ExecuteNonQuery();
    }

    public void Deactivate(int partyId)
    {
        const string sql = "UPDATE PartyMaster SET [IsActive] = FALSE, [UpdatedDate] = @updated WHERE [PartyID] = @id";
        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        cmd.Parameters.Add("@updated", OleDbType.Date).Value    = DateTime.Now;
        cmd.Parameters.Add("@id",      OleDbType.Integer).Value = partyId;
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Returns true when the party has any bills or payments (prevents hard delete).
    /// </summary>
    public bool HasTransactions(int partyId)
    {
        using var conn = DatabaseConnection.GetOpenConnection();

        using var billCmd = new OleDbCommand(
            "SELECT COUNT(*) FROM BillMaster WHERE [PartyID] = @id", conn);
        billCmd.Parameters.Add("@id", OleDbType.Integer).Value = partyId;
        int bills = Convert.ToInt32(billCmd.ExecuteScalar()!);
        if (bills > 0) return true;

        using var payCmd = new OleDbCommand(
            "SELECT COUNT(*) FROM PaymentMaster WHERE [PartyID] = @id", conn);
        payCmd.Parameters.Add("@id", OleDbType.Integer).Value = partyId;
        int pays = Convert.ToInt32(payCmd.ExecuteScalar()!);
        return pays > 0;
    }

    public bool PartyNameExists(string partyName, int excludePartyId = 0)
    {
        const string sql = "SELECT COUNT(*) FROM PartyMaster WHERE [PartyName] = @name AND [PartyID] <> @excl";
        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        cmd.Parameters.Add("@name", OleDbType.VarWChar, 255).Value = partyName.Trim();
        cmd.Parameters.Add("@excl", OleDbType.Integer).Value       = excludePartyId;
        return Convert.ToInt32(cmd.ExecuteScalar()!) > 0;
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private static List<Party> ReadParties(OleDbDataReader rdr)
    {
        var list = new List<Party>();
        while (rdr.Read())
        {
            list.Add(new Party
            {
                PartyID        = rdr.GetInt32(rdr.GetOrdinal("PartyID")),
                PartyName      = rdr["PartyName"]?.ToString()   ?? "",
                Mobile         = rdr["Mobile"]?.ToString()       ?? "",
                Address        = rdr["Address"]?.ToString()      ?? "",
                OpeningBalance = rdr["OpeningBalance"] is DBNull ? 0m : Convert.ToDecimal(rdr["OpeningBalance"]),
                IsActive       = rdr["IsActive"] is not DBNull && Convert.ToBoolean(rdr["IsActive"]),
                CreatedDate    = rdr["CreatedDate"] is DBNull ? DateTime.MinValue : Convert.ToDateTime(rdr["CreatedDate"]),
                UpdatedDate    = rdr["UpdatedDate"] is DBNull ? DateTime.MinValue : Convert.ToDateTime(rdr["UpdatedDate"])
            });
        }
        return list;
    }

    private static int GetLastInsertedId(OleDbConnection conn)
    {
        using var cmd = new OleDbCommand("SELECT @@IDENTITY", conn);
        return Convert.ToInt32(cmd.ExecuteScalar()!);
    }
}
