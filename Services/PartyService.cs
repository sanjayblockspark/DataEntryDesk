using DataEntryDesk.Data;
using DataEntryDesk.Models;

namespace DataEntryDesk.Services;

/// <summary>
/// Business logic layer for Party operations.
/// </summary>
public class PartyService
{
    private readonly PartyRepository _repo;

    public PartyService(PartyRepository repo) => _repo = repo;

    public List<Party> GetAll()    => _repo.GetAll();
    public List<Party> GetActive() => _repo.GetActive();
    public Party?      GetById(int id) => _repo.GetById(id);

    public List<Party> Search(string? name, string? mobile) =>
        _repo.Search(name, mobile);

    public List<Party> GetForAutoComplete(string prefix) =>
        string.IsNullOrWhiteSpace(prefix) ? new() : _repo.GetForAutoComplete(prefix);

    /// <summary>
    /// Validates and inserts a new party. Returns the new PartyID.
    /// </summary>
    public (bool Success, string Error, int NewId) Save(Party party)
    {
        var (ok, err) = Validate(party);
        if (!ok) return (false, err, 0);

        if (_repo.PartyNameExists(party.PartyName))
            return (false, $"Party name '{party.PartyName}' already exists.", 0);

        int newId = _repo.Insert(party);
        return (true, "", newId);
    }

    /// <summary>
    /// Validates and updates an existing party.
    /// </summary>
    public (bool Success, string Error) Update(Party party)
    {
        if (party.PartyID <= 0)
            return (false, "Invalid party selected.");

        var (ok, err) = Validate(party);
        if (!ok) return (false, err);

        if (_repo.PartyNameExists(party.PartyName, party.PartyID))
            return (false, $"Party name '{party.PartyName}' already exists.");

        _repo.Update(party);
        return (true, "");
    }

    /// <summary>
    /// Deactivates a party. Physical delete is only allowed when no transactions exist.
    /// </summary>
    public (bool Success, string Error) Deactivate(int partyId)
    {
        _repo.Deactivate(partyId);
        return (true, "");
    }

    public bool HasTransactions(int partyId) => _repo.HasTransactions(partyId);

    // ─── Validation ────────────────────────────────────────────────────────────

    private static (bool, string) Validate(Party party)
    {
        if (string.IsNullOrWhiteSpace(party.PartyName))
            return (false, "Party name is required.");
        if (party.PartyName.Trim().Length > 255)
            return (false, "Party name cannot exceed 255 characters.");
        if (!string.IsNullOrWhiteSpace(party.Mobile) && party.Mobile.Trim().Length > 20)
            return (false, "Mobile number cannot exceed 20 characters.");
        if (party.OpeningBalance < 0)
            return (false, "Opening balance cannot be negative.");
        return (true, "");
    }
}
