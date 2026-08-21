using System.Data.OleDb;
using DataEntryDesk.Models;

namespace DataEntryDesk.Data;

/// <summary>
/// Handles all reporting queries — Outstanding report and Dashboard summary.
/// </summary>
public class ReportRepository
{
    // ─── Outstanding Report ───────────────────────────────────────────────────

    /// <summary>
    /// Returns all Bill and Payment transactions for a party (or all parties) within a date range.
    /// </summary>
    public List<OutstandingTransaction> GetOutstandingTransactions(
        int? partyId, DateTime? fromDate, DateTime? toDate)
    {
        var results = new List<OutstandingTransaction>();

        // Bills
        string billSql = @"
            SELECT b.BillID, b.BillNo, b.BillDate, b.TotalAmount
            FROM BillMaster b
            WHERE 1=1";
        var billParams = new List<(string, object)>();
        if (partyId.HasValue)
        {
            billSql += " AND b.PartyID = @pid";
            billParams.Add(("@pid", partyId.Value));
        }
        if (fromDate.HasValue)
        {
            billSql += " AND b.BillDate >= @from";
            billParams.Add(("@from", fromDate.Value.Date));
        }
        if (toDate.HasValue)
        {
            billSql += " AND b.BillDate <= @to";
            billParams.Add(("@to", toDate.Value.Date.AddDays(1).AddSeconds(-1)));
        }
        billSql += " ORDER BY b.BillDate, b.BillID";

        using var conn = DatabaseConnection.GetOpenConnection();
        using (var cmd = new OleDbCommand(billSql, conn))
        {
            foreach (var (n, v) in billParams)
                cmd.Parameters.AddWithValue(n, v);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                results.Add(new OutstandingTransaction
                {
                    TransactionDate = rdr["BillDate"] is DBNull ? DateTime.Today : Convert.ToDateTime(rdr["BillDate"]),
                    TransactionType = "BILL",
                    ReferenceNo     = rdr["BillNo"]?.ToString() ?? "",
                    Amount          = rdr["TotalAmount"] is DBNull ? 0m : Convert.ToDecimal(rdr["TotalAmount"]),
                    ReferenceID     = Convert.ToInt32(rdr["BillID"])
                });
            }
        }

        // Payments
        string paySql = @"
            SELECT pm.PaymentID, pm.PaymentNo, pm.PaymentDate, pm.Amount
            FROM PaymentMaster pm
            WHERE 1=1";
        var payParams = new List<(string, object)>();
        if (partyId.HasValue)
        {
            paySql += " AND pm.PartyID = @pid2";
            payParams.Add(("@pid2", partyId.Value));
        }
        if (fromDate.HasValue)
        {
            paySql += " AND pm.PaymentDate >= @from2";
            payParams.Add(("@from2", fromDate.Value.Date));
        }
        if (toDate.HasValue)
        {
            paySql += " AND pm.PaymentDate <= @to2";
            payParams.Add(("@to2", toDate.Value.Date.AddDays(1).AddSeconds(-1)));
        }
        paySql += " ORDER BY pm.PaymentDate, pm.PaymentID";

        using (var cmd = new OleDbCommand(paySql, conn))
        {
            foreach (var (n, v) in payParams)
                cmd.Parameters.AddWithValue(n, v);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                results.Add(new OutstandingTransaction
                {
                    TransactionDate = rdr["PaymentDate"] is DBNull ? DateTime.Today : Convert.ToDateTime(rdr["PaymentDate"]),
                    TransactionType = "PAYMENT",
                    ReferenceNo     = rdr["PaymentNo"]?.ToString() ?? "",
                    Amount          = rdr["Amount"] is DBNull ? 0m : Convert.ToDecimal(rdr["Amount"]),
                    ReferenceID     = Convert.ToInt32(rdr["PaymentID"])
                });
            }
        }

        // Sort combined list by date then type
        results.Sort((a, b) =>
        {
            int cmp = a.TransactionDate.CompareTo(b.TransactionDate);
            return cmp != 0 ? cmp : string.Compare(a.TransactionType, b.TransactionType, StringComparison.Ordinal);
        });

        return results;
    }

    /// <summary>
    /// Returns Effective Opening Balance for a party (or all active parties) up to fromDate.
    /// Formula: Party Base Opening Balance + (Prior Bills Total before fromDate) - (Prior Payments Total before fromDate).
    /// </summary>
    public decimal GetEffectiveOpeningBalance(int? partyId, DateTime? fromDate)
    {
        using var conn = DatabaseConnection.GetOpenConnection();

        // 1. Base opening balance from PartyMaster
        string baseSql = partyId.HasValue
            ? "SELECT SUM(OpeningBalance) FROM PartyMaster WHERE PartyID = @id"
            : "SELECT SUM(OpeningBalance) FROM PartyMaster WHERE IsActive = TRUE";

        decimal baseOpening = 0m;
        using (var cmd = new OleDbCommand(baseSql, conn))
        {
            if (partyId.HasValue)
                cmd.Parameters.Add("@id", OleDbType.Integer).Value = partyId.Value;
            var res = cmd.ExecuteScalar();
            if (res != null && res != DBNull.Value)
                baseOpening = Convert.ToDecimal(res);
        }

        if (!fromDate.HasValue)
            return baseOpening;

        // 2. Bills prior to fromDate
        string priorBillsSql = "SELECT SUM(TotalAmount) FROM BillMaster WHERE BillDate < @from";
        if (partyId.HasValue) priorBillsSql += " AND PartyID = @pid";

        decimal priorBills = 0m;
        using (var cmd = new OleDbCommand(priorBillsSql, conn))
        {
            cmd.Parameters.Add("@from", OleDbType.Date).Value = fromDate.Value.Date;
            if (partyId.HasValue)
                cmd.Parameters.Add("@pid", OleDbType.Integer).Value = partyId.Value;
            var res = cmd.ExecuteScalar();
            if (res != null && res != DBNull.Value)
                priorBills = Convert.ToDecimal(res);
        }

        // 3. Payments prior to fromDate
        string priorPaymentsSql = "SELECT SUM(Amount) FROM PaymentMaster WHERE PaymentDate < @from";
        if (partyId.HasValue) priorPaymentsSql += " AND PartyID = @pid";

        decimal priorPayments = 0m;
        using (var cmd = new OleDbCommand(priorPaymentsSql, conn))
        {
            cmd.Parameters.Add("@from", OleDbType.Date).Value = fromDate.Value.Date;
            if (partyId.HasValue)
                cmd.Parameters.Add("@pid", OleDbType.Integer).Value = partyId.Value;
            var res = cmd.ExecuteScalar();
            if (res != null && res != DBNull.Value)
                priorPayments = Convert.ToDecimal(res);
        }

        return baseOpening + priorBills - priorPayments;
    }

    /// <summary>
    /// Returns Opening Balance for a party (or sum for all active parties).
    /// </summary>
    public decimal GetOpeningBalance(int? partyId)
    {
        string sql = partyId.HasValue
            ? "SELECT OpeningBalance FROM PartyMaster WHERE PartyID = @id"
            : "SELECT SUM(OpeningBalance) FROM PartyMaster WHERE IsActive = TRUE";

        using var conn = DatabaseConnection.GetOpenConnection();
        using var cmd  = new OleDbCommand(sql, conn);
        if (partyId.HasValue)
            cmd.Parameters.AddWithValue("@id", partyId.Value);

        var result = cmd.ExecuteScalar();
        return result is DBNull || result == null ? 0m : Convert.ToDecimal(result);
    }

    // ─── Dashboard Summary ────────────────────────────────────────────────────

    public DashboardSummary GetDashboardSummary()
    {
        using var conn = DatabaseConnection.GetOpenConnection();
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1).AddSeconds(-1);

        decimal todayBills = GetScalar(conn,
            "SELECT SUM(TotalAmount) FROM BillMaster WHERE BillDate >= @from AND BillDate <= @to",
            ("@from", today), ("@to", tomorrow));

        decimal todayPayments = GetScalar(conn,
            "SELECT SUM(Amount) FROM PaymentMaster WHERE PaymentDate >= @from AND PaymentDate <= @to",
            ("@from", today), ("@to", tomorrow));

        decimal totalBills = GetScalar(conn, "SELECT SUM(TotalAmount) FROM BillMaster");
        decimal totalPayments = GetScalar(conn, "SELECT SUM(Amount) FROM PaymentMaster");
        decimal totalOpening = GetScalar(conn, "SELECT SUM(OpeningBalance) FROM PartyMaster WHERE IsActive = TRUE");

        return new DashboardSummary
        {
            TodayBillsTotal    = todayBills,
            TodayPaymentsTotal = todayPayments,
            TotalOutstanding   = totalOpening + totalBills - totalPayments
        };
    }

    private static decimal GetScalar(OleDbConnection conn, string sql, params (string, object)[] parameters)
    {
        using var cmd = new OleDbCommand(sql, conn);
        foreach (var (n, v) in parameters)
            cmd.Parameters.AddWithValue(n, v);
        var result = cmd.ExecuteScalar();
        return result is DBNull || result == null ? 0m : Convert.ToDecimal(result);
    }
}
