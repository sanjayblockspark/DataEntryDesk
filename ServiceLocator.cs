using DataEntryDesk.Data;
using DataEntryDesk.Services;

namespace DataEntryDesk;

/// <summary>
/// Simple service locator / DI container for the WinForms application.
/// Wires all repositories and services at startup and exposes them via static properties.
/// </summary>
public static class ServiceLocator
{
    // ─── Repositories ─────────────────────────────────────────────────────────
    public static PartyRepository   PartyRepo   { get; private set; } = null!;
    public static BillRepository    BillRepo    { get; private set; } = null!;
    public static PaymentRepository PaymentRepo { get; private set; } = null!;
    public static ReportRepository  ReportRepo  { get; private set; } = null!;

    // ─── Services ─────────────────────────────────────────────────────────────
    public static NumberGeneratorService NumberGenerator { get; private set; } = null!;
    public static PartyService   Party   { get; private set; } = null!;
    public static BillService    Bill    { get; private set; } = null!;
    public static PaymentService Payment { get; private set; } = null!;
    public static PrintService   Print   { get; private set; } = null!;
    public static BackupService  Backup  { get; private set; } = null!;

    // ─── Initialize ───────────────────────────────────────────────────────────

    public static void Initialize()
    {
        // Repositories
        PartyRepo   = new PartyRepository();
        BillRepo    = new BillRepository();
        PaymentRepo = new PaymentRepository();
        ReportRepo  = new ReportRepository();

        // Core services
        NumberGenerator = new NumberGeneratorService();

        // Business services
        Party   = new PartyService(PartyRepo);
        Bill    = new BillService(BillRepo, NumberGenerator);
        Payment = new PaymentService(PaymentRepo, NumberGenerator);

        // Presentation services
        Print  = new PrintService();
        Backup = new BackupService();
    }
}
