using DataEntryDesk.Data;
using DataEntryDesk.Models;

namespace DataEntryDesk.Services;

/// <summary>
/// Business logic layer for Bill operations.
/// </summary>
public class BillService
{
    private readonly BillRepository          _repo;
    private readonly NumberGeneratorService  _numberGen;

    public BillService(BillRepository repo, NumberGeneratorService numberGen)
    {
        _repo      = repo;
        _numberGen = numberGen;
    }

    public List<Bill> GetAll() => _repo.GetAll();

    public Bill? GetById(int billId) => _repo.GetById(billId);

    public List<Bill> Search(string? partyName, string? billNo, DateTime? from, DateTime? to) =>
        _repo.Search(partyName, billNo, from, to);

    public decimal GetTodayTotal() => _repo.GetTodayTotal();

    /// <summary>
    /// Generates the next bill number without consuming it (for display before save).
    /// Use SaveBill to actually consume the number.
    /// </summary>
    public string PeekNextBillNo() => _numberGen.Peek("BILL");

    /// <summary>
    /// Validates the bill and saves it using a database transaction.
    /// Returns (success, error, savedBill).
    /// </summary>
    public (bool Success, string Error, Bill? SavedBill) SaveBill(Bill bill)
    {
        var (ok, err) = Validate(bill);
        if (!ok) return (false, err, null);

        // Generate and assign the bill number
        bill.BillNo = _numberGen.GenerateNext("BILL");

        // Calculate total
        bill.TotalAmount = bill.Details.Sum(d => d.Total);

        // Assign Sr.No
        int srNo = 1;
        foreach (var detail in bill.Details)
            detail.SrNo = srNo++;

        int billId = _repo.InsertWithTransaction(bill);
        bill.BillID = billId;

        return (true, "", bill);
    }

    public (bool Success, string Error) UpdateBill(Bill bill)
    {
        if (bill.BillID <= 0)
            return (false, "Invalid bill ID.");

        var (ok, err) = Validate(bill);
        if (!ok) return (false, err);

        bill.TotalAmount = bill.Details.Sum(d => d.Total);

        int srNo = 1;
        foreach (var detail in bill.Details)
            detail.SrNo = srNo++;

        _repo.UpdateWithTransaction(bill);
        return (true, "");
    }

    public (bool Success, string Error) DeleteBill(int billId)
    {
        if (billId <= 0) return (false, "Invalid bill ID.");
        _repo.Delete(billId);
        return (true, "");
    }

    // ─── Validation ────────────────────────────────────────────────────────────

    private static (bool, string) Validate(Bill bill)
    {
        if (bill.PartyID <= 0)
            return (false, "Please select a party.");
        if (bill.BillDate == default)
            return (false, "Please enter a valid bill date.");
        if (!bill.Details.Any())
            return (false, "Please add at least one item.");

        for (int i = 0; i < bill.Details.Count; i++)
        {
            var d = bill.Details[i];
            if (string.IsNullOrWhiteSpace(d.ItemName))
                return (false, $"Item name is required in row {i + 1}.");
            if (d.Price <= 0)
                return (false, $"Price must be greater than zero in row {i + 1}.");
        }

        return (true, "");
    }
}
