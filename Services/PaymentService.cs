using DataEntryDesk.Data;
using DataEntryDesk.Models;

namespace DataEntryDesk.Services;

/// <summary>
/// Business logic layer for Payment operations.
/// </summary>
public class PaymentService
{
    private readonly PaymentRepository       _repo;
    private readonly NumberGeneratorService  _numberGen;

    public PaymentService(PaymentRepository repo, NumberGeneratorService numberGen)
    {
        _repo      = repo;
        _numberGen = numberGen;
    }

    public List<Payment> GetAll() => _repo.GetAll();

    public Payment? GetById(int paymentId) => _repo.GetById(paymentId);

    public List<Payment> Search(string? partyName, string? paymentNo, DateTime? from, DateTime? to) =>
        _repo.Search(partyName, paymentNo, from, to);

    public decimal GetTodayTotal() => _repo.GetTodayTotal();

    /// <summary>
    /// Peeks at the next payment number (for display).
    /// </summary>
    public string PeekNextPaymentNo() => _numberGen.Peek("PAYMENT");

    /// <summary>
    /// Validates and saves a payment. Returns (success, error, savedPayment).
    /// </summary>
    public (bool Success, string Error, Payment? SavedPayment) SavePayment(Payment payment)
    {
        // Always enforce CASH
        payment.PaymentMode = "CASH";

        var (ok, err) = Validate(payment);
        if (!ok) return (false, err, null);

        payment.PaymentNo = _numberGen.GenerateNext("PAYMENT");
        int paymentId     = _repo.Insert(payment);
        payment.PaymentID = paymentId;

        return (true, "", payment);
    }

    public (bool Success, string Error) UpdatePayment(Payment payment)
    {
        if (payment.PaymentID <= 0)
            return (false, "Invalid payment ID.");

        payment.PaymentMode = "CASH";
        var (ok, err) = Validate(payment);
        if (!ok) return (false, err);

        _repo.Update(payment);
        return (true, "");
    }

    public (bool Success, string Error) DeletePayment(int paymentId)
    {
        if (paymentId <= 0) return (false, "Invalid payment ID.");
        _repo.Delete(paymentId);
        return (true, "");
    }

    // ─── Validation ────────────────────────────────────────────────────────────

    private static (bool, string) Validate(Payment payment)
    {
        if (payment.PartyID <= 0)
            return (false, "Please select a party.");
        if (payment.PaymentDate == default)
            return (false, "Please enter a valid payment date.");
        if (payment.Amount <= 0)
            return (false, "Amount must be greater than zero.");
        if (payment.PaymentMode != "CASH")
            return (false, "Payment mode must be CASH.");
        return (true, "");
    }
}
