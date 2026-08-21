namespace DataEntryDesk.Models;

/// <summary>
/// Represents a row in the DocumentSequence table used to generate unique document numbers.
/// </summary>
public class DocumentSequence
{
    public int    SequenceID    { get; set; }
    public string DocumentType { get; set; } = string.Empty;  // "BILL" or "PAYMENT"
    public int    Year         { get; set; }
    public int    LastNumber   { get; set; }
}
