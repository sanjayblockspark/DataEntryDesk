namespace DataEntryDesk.Models;

/// <summary>
/// Represents a Payment record in PaymentMaster table.
/// </summary>
public class Payment
{
    public int      PaymentID   { get; set; }
    public string   PaymentNo   { get; set; } = string.Empty;
    public int      PartyID     { get; set; }
    public string   PartyName   { get; set; } = string.Empty;   // For display (joined)
    public DateTime PaymentDate { get; set; } = DateTime.Today;
    public decimal  Amount      { get; set; }
    public string   Note        { get; set; } = string.Empty;

    /// <summary>
    /// Payment mode is always CASH in this version.
    /// </summary>
    public string PaymentMode { get; set; } = "CASH";

    public DateTime CreatedDate { get; set; } = DateTime.Now;
}
