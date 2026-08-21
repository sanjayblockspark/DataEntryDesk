namespace DataEntryDesk.Models;

/// <summary>
/// Represents a Party (customer/vendor) in the PartyMaster table.
/// </summary>
public class Party
{
    public int     PartyID        { get; set; }
    public string  PartyName      { get; set; } = string.Empty;
    public string  Mobile         { get; set; } = string.Empty;
    public string  Address        { get; set; } = string.Empty;
    public decimal OpeningBalance { get; set; }
    public bool    IsActive       { get; set; } = true;
    public DateTime CreatedDate   { get; set; } = DateTime.Now;
    public DateTime UpdatedDate   { get; set; } = DateTime.Now;

    public override string ToString() => PartyName;
}
