using System.Data.OleDb;
using DataEntryDesk.Models;

namespace DataEntryDesk.Data;

/// <summary>
/// Handles all database operations for BillMaster and BillDetails.
/// </summary>
public class BillRepository
{
    // ─── Read ──────────────────────────────────────────────────────────────────

    public List<Bill> GetAll()
    {
        const string sql = @"
            SELECT b.BillID, b.BillNo, b.PartyID, p.PartyName, b.BillDate, b.TotalAmount, b.CreatedDate
            FROM BillMaster b
            INNER JOIN PartyMaster p ON b.PartyID = p.PartyID
            ORDER BY b.BillDate DESC, b.BillID DESC";

        using var conn = DatabaseConnection.GetOpenConnection();
        return QueryBills(conn, sql);
    }

    public Bill? GetById(int billId)
    {
        const string sql = @"
            SELECT b.BillID, b.BillNo, b.PartyID, p.PartyName, b.BillDate, b.TotalAmount, b.CreatedDate
            FROM BillMaster b
            INNER JOIN PartyMaster p ON b.PartyID = p.PartyID
            WHERE b.BillID = @id";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", billId);
        using var rdr = cmd.ExecuteReader();
        var bills = ReadBills(rdr);
        if (!bills.Any()) return null;

        var bill = bills.First();
        bill.Details = GetDetails(conn, billId);
        return bill;
    }

    public List<Bill> Search(string? partyName, string? billNo, DateTime? fromDate, DateTime? toDate)
    {
        string sql = @"
            SELECT b.BillID, b.BillNo, b.PartyID, p.PartyName, b.BillDate, b.TotalAmount, b.CreatedDate
            FROM BillMaster b
            INNER JOIN PartyMaster p ON b.PartyID = p.PartyID
            WHERE 1=1";

        var parameters = new List<(string, object)>();

        if (!string.IsNullOrWhiteSpace(partyName))
        {
            sql += " AND p.PartyName LIKE @pname";
            parameters.Add(("@pname", "%" + partyName.Trim() + "%"));
        }
        if (!string.IsNullOrWhiteSpace(billNo))
        {
            sql += " AND b.BillNo LIKE @bno";
            parameters.Add(("@bno", "%" + billNo.Trim() + "%"));
        }
        if (fromDate.HasValue)
        {
            sql += " AND b.BillDate >= @from";
            parameters.Add(("@from", fromDate.Value.Date));
        }
        if (toDate.HasValue)
        {
            sql += " AND b.BillDate <= @to";
            parameters.Add(("@to", toDate.Value.Date.AddDays(1).AddSeconds(-1)));
        }

        sql += " ORDER BY b.BillDate DESC, b.BillID DESC";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        foreach (var (n, v) in parameters)
            cmd.Parameters.AddWithValue(n, v);
        using var rdr = cmd.ExecuteReader();
        return ReadBills(rdr);
    }

    public decimal GetTodayTotal()
    {
        const string sql = "SELECT SUM(TotalAmount) FROM BillMaster WHERE BillDate >= @from AND BillDate <= @to";
        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@from", DateTime.Today);
        cmd.Parameters.AddWithValue("@to",   DateTime.Today.AddDays(1).AddSeconds(-1));
        var result = cmd.ExecuteScalar();
        return result is DBNull || result == null ? 0m : Convert.ToDecimal(result);
    }

    // ─── Write ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Inserts BillMaster + all BillDetails in a single database transaction.
    /// Returns the new BillID.
    /// </summary>
    public int InsertWithTransaction(Bill bill)
    {
        using var conn = DatabaseConnection.GetOpenConnection();
        using var trans = conn.BeginTransaction();
        try
        {
            // 1. Insert BillMaster
            const string masterSql = @"
                INSERT INTO BillMaster ([BillNo], [PartyID], [BillDate], [TotalAmount], [CreatedDate])
                VALUES (@billno, @partyid, @date, @total, @created)";

            using (var masterCmd = new OleDbCommand(masterSql, conn, trans))
            {
                masterCmd.Parameters.Add("@billno",  OleDbType.VarWChar, 30).Value = bill.BillNo;
                masterCmd.Parameters.Add("@partyid", OleDbType.Integer).Value          = bill.PartyID;
                masterCmd.Parameters.Add("@date",    OleDbType.Date).Value             = bill.BillDate;
                masterCmd.Parameters.Add("@total",   OleDbType.Currency).Value         = bill.TotalAmount;
                masterCmd.Parameters.Add("@created", OleDbType.Date).Value             = DateTime.Now;
                masterCmd.ExecuteNonQuery();
            }

            // 2. Get new BillID
            int newBillId;
            using (var idCmd = new OleDbCommand("SELECT @@IDENTITY", conn, trans))
                newBillId = Convert.ToInt32(idCmd.ExecuteScalar()!);

            // 3. Insert each BillDetail
            const string detailSql = @"
                INSERT INTO BillDetails ([BillID], [SrNo], [ItemName], [Note], [Qty], [Price], [Total])
                VALUES (@billid, @srno, @name, @note, @qty, @price, @total)";

            foreach (var detail in bill.Details)
            {
                using var detailCmd = new OleDbCommand(detailSql, conn, trans);
                detailCmd.Parameters.Add("@billid", OleDbType.Integer).Value        = newBillId;
                detailCmd.Parameters.Add("@srno",   OleDbType.Integer).Value        = detail.SrNo;
                detailCmd.Parameters.Add("@name",   OleDbType.VarWChar, 255).Value = detail.ItemName;
                detailCmd.Parameters.Add("@note",   OleDbType.LongVarWChar).Value  = (object?)detail.Note ?? DBNull.Value;
                detailCmd.Parameters.Add("@qty",    OleDbType.Currency).Value       = detail.Qty <= 0 ? 1m : detail.Qty;
                detailCmd.Parameters.Add("@price",  OleDbType.Currency).Value       = detail.Price;
                detailCmd.Parameters.Add("@total",  OleDbType.Currency).Value       = detail.Total;
                detailCmd.ExecuteNonQuery();
            }

            trans.Commit();
            return newBillId;
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public void UpdateWithTransaction(Bill bill)
    {
        using var conn = DatabaseConnection.GetOpenConnection();
        using var trans = conn.BeginTransaction();
        try
        {
            // 1. Update BillMaster
            const string masterSql = @"
                UPDATE BillMaster
                SET [PartyID]     = @partyid,
                    [BillDate]    = @date,
                    [TotalAmount] = @total
                WHERE [BillID]    = @billid";

            using (var masterCmd = new OleDbCommand(masterSql, conn, trans))
            {
                masterCmd.Parameters.Add("@partyid", OleDbType.Integer).Value  = bill.PartyID;
                masterCmd.Parameters.Add("@date",    OleDbType.Date).Value     = bill.BillDate;
                masterCmd.Parameters.Add("@total",   OleDbType.Currency).Value = bill.TotalAmount;
                masterCmd.Parameters.Add("@billid",  OleDbType.Integer).Value  = bill.BillID;
                masterCmd.ExecuteNonQuery();
            }

            // 2. Delete existing details
            using (var delCmd = new OleDbCommand("DELETE FROM BillDetails WHERE [BillID] = @billid", conn, trans))
            {
                delCmd.Parameters.Add("@billid", OleDbType.Integer).Value = bill.BillID;
                delCmd.ExecuteNonQuery();
            }

            // 3. Re-insert details
            const string detailSql = @"
                INSERT INTO BillDetails ([BillID], [SrNo], [ItemName], [Note], [Qty], [Price], [Total])
                VALUES (@billid, @srno, @name, @note, @qty, @price, @total)";

            foreach (var detail in bill.Details)
            {
                using var detailCmd = new OleDbCommand(detailSql, conn, trans);
                detailCmd.Parameters.Add("@billid", OleDbType.Integer).Value        = bill.BillID;
                detailCmd.Parameters.Add("@srno",   OleDbType.Integer).Value        = detail.SrNo;
                detailCmd.Parameters.Add("@name",   OleDbType.VarWChar, 255).Value = detail.ItemName;
                detailCmd.Parameters.Add("@note",   OleDbType.LongVarWChar).Value  = (object?)detail.Note ?? DBNull.Value;
                detailCmd.Parameters.Add("@qty",    OleDbType.Currency).Value       = detail.Qty <= 0 ? 1m : detail.Qty;
                detailCmd.Parameters.Add("@price",  OleDbType.Currency).Value       = detail.Price;
                detailCmd.Parameters.Add("@total",  OleDbType.Currency).Value       = detail.Total;
                detailCmd.ExecuteNonQuery();
            }

            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public void Delete(int billId)
    {
        using var conn = DatabaseConnection.GetOpenConnection();
        using var trans = conn.BeginTransaction();
        try
        {
            using (var delDet = new OleDbCommand("DELETE FROM BillDetails WHERE [BillID] = @id", conn, trans))
            {
                delDet.Parameters.Add("@id", OleDbType.Integer).Value = billId;
                delDet.ExecuteNonQuery();
            }

            using (var delMaster = new OleDbCommand("DELETE FROM BillMaster WHERE [BillID] = @id", conn, trans))
            {
                delMaster.Parameters.Add("@id", OleDbType.Integer).Value = billId;
                delMaster.ExecuteNonQuery();
            }

            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private static List<Bill> QueryBills(OleDbConnection conn, string sql, params (string, object)[] parameters)
    {
        using var cmd = new OleDbCommand(sql, conn);
        foreach (var (n, v) in parameters)
            cmd.Parameters.AddWithValue(n, v);
        using var rdr = cmd.ExecuteReader();
        return ReadBills(rdr);
    }

    private static List<Bill> ReadBills(OleDbDataReader rdr)
    {
        var list = new List<Bill>();
        while (rdr.Read())
        {
            list.Add(new Bill
            {
                BillID      = Convert.ToInt32(rdr["BillID"]),
                BillNo      = rdr["BillNo"]?.ToString()      ?? "",
                PartyID     = Convert.ToInt32(rdr["PartyID"]),
                PartyName   = rdr["PartyName"]?.ToString()   ?? "",
                BillDate    = rdr["BillDate"] is DBNull ? DateTime.Today : Convert.ToDateTime(rdr["BillDate"]),
                TotalAmount = rdr["TotalAmount"] is DBNull ? 0m : Convert.ToDecimal(rdr["TotalAmount"]),
                CreatedDate = rdr["CreatedDate"] is DBNull ? DateTime.Now : Convert.ToDateTime(rdr["CreatedDate"])
            });
        }
        return list;
    }

    private static List<BillDetail> GetDetails(OleDbConnection conn, int billId)
    {
        const string sql = @"
            SELECT BillDetailID, BillID, SrNo, ItemName, Note, Qty, Price, Total
            FROM BillDetails
            WHERE BillID = @id
            ORDER BY SrNo";

        using var cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", billId);
        using var rdr = cmd.ExecuteReader();

        var list = new List<BillDetail>();
        while (rdr.Read())
        {
            decimal qty = 1m;
            try
            {
                if (rdr["Qty"] is not DBNull)
                    qty = Convert.ToDecimal(rdr["Qty"]);
            }
            catch { }
            if (qty <= 0) qty = 1m;

            list.Add(new BillDetail
            {
                BillDetailID = Convert.ToInt32(rdr["BillDetailID"]),
                BillID       = Convert.ToInt32(rdr["BillID"]),
                SrNo         = Convert.ToInt32(rdr["SrNo"]),
                ItemName     = rdr["ItemName"]?.ToString() ?? "",
                Note         = rdr["Note"]?.ToString()     ?? "",
                Qty          = qty,
                Price        = rdr["Price"] is DBNull ? 0m : Convert.ToDecimal(rdr["Price"])
            });
        }
        return list;
    }
}
