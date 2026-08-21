using System.Data.OleDb;
using DataEntryDesk.Models;

namespace DataEntryDesk.Data;

/// <summary>
/// Handles all database operations for PaymentMaster.
/// </summary>
public class PaymentRepository
{
    // ─── Read ──────────────────────────────────────────────────────────────────

    public List<Payment> GetAll()
    {
        const string sql = @"
            SELECT pm.PaymentID, pm.PaymentNo, pm.PartyID, p.PartyName,
                   pm.PaymentDate, pm.Amount, pm.Note, pm.PaymentMode, pm.CreatedDate
            FROM PaymentMaster pm
            INNER JOIN PartyMaster p ON pm.PartyID = p.PartyID
            ORDER BY pm.PaymentDate DESC, pm.PaymentID DESC";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        using var rdr  = cmd.ExecuteReader();
        return ReadPayments(rdr);
    }

    public Payment? GetById(int paymentId)
    {
        const string sql = @"
            SELECT pm.PaymentID, pm.PaymentNo, pm.PartyID, p.PartyName,
                   pm.PaymentDate, pm.Amount, pm.Note, pm.PaymentMode, pm.CreatedDate
            FROM PaymentMaster pm
            INNER JOIN PartyMaster p ON pm.PartyID = p.PartyID
            WHERE pm.PaymentID = @id";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", paymentId);
        using var rdr = cmd.ExecuteReader();
        return ReadPayments(rdr).FirstOrDefault();
    }

    public List<Payment> Search(string? partyName, string? paymentNo, DateTime? fromDate, DateTime? toDate)
    {
        string sql = @"
            SELECT pm.PaymentID, pm.PaymentNo, pm.PartyID, p.PartyName,
                   pm.PaymentDate, pm.Amount, pm.Note, pm.PaymentMode, pm.CreatedDate
            FROM PaymentMaster pm
            INNER JOIN PartyMaster p ON pm.PartyID = p.PartyID
            WHERE 1=1";

        var parameters = new List<(string, object)>();

        if (!string.IsNullOrWhiteSpace(partyName))
        {
            sql += " AND p.PartyName LIKE @pname";
            parameters.Add(("@pname", "%" + partyName.Trim() + "%"));
        }
        if (!string.IsNullOrWhiteSpace(paymentNo))
        {
            sql += " AND pm.PaymentNo LIKE @pno";
            parameters.Add(("@pno", "%" + paymentNo.Trim() + "%"));
        }
        if (fromDate.HasValue)
        {
            sql += " AND pm.PaymentDate >= @from";
            parameters.Add(("@from", fromDate.Value.Date));
        }
        if (toDate.HasValue)
        {
            sql += " AND pm.PaymentDate <= @to";
            parameters.Add(("@to", toDate.Value.Date.AddDays(1).AddSeconds(-1)));
        }

        sql += " ORDER BY pm.PaymentDate DESC, pm.PaymentID DESC";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        foreach (var (n, v) in parameters)
            cmd.Parameters.AddWithValue(n, v);
        using var rdr = cmd.ExecuteReader();
        return ReadPayments(rdr);
    }

    public decimal GetTodayTotal()
    {
        const string sql = "SELECT SUM(Amount) FROM PaymentMaster WHERE PaymentDate >= @from AND PaymentDate <= @to";
        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@from", DateTime.Today);
        cmd.Parameters.AddWithValue("@to",   DateTime.Today.AddDays(1).AddSeconds(-1));
        var result = cmd.ExecuteScalar();
        return result is DBNull || result == null ? 0m : Convert.ToDecimal(result);
    }

    // ─── Write ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Inserts a payment. Returns the new PaymentID.
    /// </summary>
    public int Insert(Payment payment)
    {
        const string sql = @"
            INSERT INTO PaymentMaster ([PaymentNo], [PartyID], [PaymentDate], [Amount], [Note], [PaymentMode], [CreatedDate])
            VALUES (@payno, @partyid, @date, @amount, @note, @mode, @created)";

        using var conn  = DatabaseConnection.GetOpenConnection();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new OleDbCommand(sql, conn, trans);
            cmd.Parameters.Add("@payno",   OleDbType.VarWChar, 30).Value  = payment.PaymentNo;
            cmd.Parameters.Add("@partyid", OleDbType.Integer).Value          = payment.PartyID;
            cmd.Parameters.Add("@date",    OleDbType.Date).Value             = payment.PaymentDate;
            cmd.Parameters.Add("@amount",  OleDbType.Currency).Value         = payment.Amount;
            cmd.Parameters.Add("@note",    OleDbType.LongVarWChar).Value   = (object?)payment.Note ?? DBNull.Value;
            cmd.Parameters.Add("@mode",    OleDbType.VarWChar, 20).Value  = "CASH";
            cmd.Parameters.Add("@created", OleDbType.Date).Value             = DateTime.Now;
            cmd.ExecuteNonQuery();

            int newId;
            using (var idCmd = new OleDbCommand("SELECT @@IDENTITY", conn, trans))
                newId = Convert.ToInt32(idCmd.ExecuteScalar()!);

            trans.Commit();
            return newId;
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public void Update(Payment payment)
    {
        const string sql = @"
            UPDATE PaymentMaster
            SET [PartyID]     = @partyid,
                [PaymentDate] = @date,
                [Amount]      = @amount,
                [Note]        = @note
            WHERE [PaymentID] = @id";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        cmd.Parameters.Add("@partyid", OleDbType.Integer).Value       = payment.PartyID;
        cmd.Parameters.Add("@date",    OleDbType.Date).Value          = payment.PaymentDate;
        cmd.Parameters.Add("@amount",  OleDbType.Currency).Value      = payment.Amount;
        cmd.Parameters.Add("@note",    OleDbType.LongVarWChar).Value = (object?)payment.Note ?? DBNull.Value;
        cmd.Parameters.Add("@id",      OleDbType.Integer).Value       = payment.PaymentID;
        cmd.ExecuteNonQuery();
    }

    public void Delete(int paymentId)
    {
        const string sql = "DELETE FROM PaymentMaster WHERE [PaymentID] = @id";
        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        cmd.Parameters.Add("@id", OleDbType.Integer).Value = paymentId;
        cmd.ExecuteNonQuery();
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private static List<Payment> ReadPayments(OleDbDataReader rdr)
    {
        var list = new List<Payment>();
        while (rdr.Read())
        {
            list.Add(new Payment
            {
                PaymentID   = Convert.ToInt32(rdr["PaymentID"]),
                PaymentNo   = rdr["PaymentNo"]?.ToString()   ?? "",
                PartyID     = Convert.ToInt32(rdr["PartyID"]),
                PartyName   = rdr["PartyName"]?.ToString()   ?? "",
                PaymentDate = rdr["PaymentDate"] is DBNull ? DateTime.Today : Convert.ToDateTime(rdr["PaymentDate"]),
                Amount      = rdr["Amount"] is DBNull ? 0m : Convert.ToDecimal(rdr["Amount"]),
                Note        = rdr["Note"]?.ToString()        ?? "",
                PaymentMode = rdr["PaymentMode"]?.ToString() ?? "CASH",
                CreatedDate = rdr["CreatedDate"] is DBNull ? DateTime.Now : Convert.ToDateTime(rdr["CreatedDate"])
            });
        }
        return list;
    }
}
