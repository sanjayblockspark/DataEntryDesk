namespace DataEntryDesk.Models;

/// <summary>
/// Represents the header record of a Bill in BillMaster table.
/// </summary>
public class Bill
{
    public int      BillID      { get; set; }
    public string   BillNo      { get; set; } = string.Empty;
    public int      PartyID     { get; set; }
    public string   PartyName   { get; set; } = string.Empty;   // For display (joined)
    public DateTime BillDate    { get; set; } = DateTime.Today;
    public decimal  TotalAmount { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Navigation property – populated when full bill is loaded.
    /// </summary>
    public List<BillDetail> Details { get; set; } = new();
}
