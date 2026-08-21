namespace DataEntryDesk.Models;

/// <summary>
/// Represents a single row in the Outstanding Report — either a Bill or a Payment.
/// </summary>
public class OutstandingTransaction
{
    public DateTime   TransactionDate { get; set; }
    public string     TransactionType { get; set; } = string.Empty;  // "BILL" or "PAYMENT"
    public string     ReferenceNo     { get; set; } = string.Empty;  // BillNo or PaymentNo
    public decimal    Amount          { get; set; }
    public int        ReferenceID     { get; set; }  // BillID or PaymentID for drill-down
}
