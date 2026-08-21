namespace DataEntryDesk.Models;

/// <summary>
/// Represents one line item inside a Bill (BillDetails table).
/// </summary>
public class BillDetail
{
    public int     BillDetailID { get; set; }
    public int     BillID       { get; set; }
    public int     SrNo         { get; set; }
    public string  ItemName     { get; set; } = string.Empty;
    public string  Note         { get; set; } = string.Empty;
    public decimal Qty          { get; set; } = 1m;
    public decimal Price        { get; set; }
    public decimal Total        => Qty * Price;
}
