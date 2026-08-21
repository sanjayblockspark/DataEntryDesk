namespace DataEntryDesk.Models;

/// <summary>
/// Summary data displayed on the Main Dashboard.
/// </summary>
public class DashboardSummary
{
    public decimal TodayBillsTotal    { get; set; }
    public decimal TodayPaymentsTotal { get; set; }
    public decimal TotalOutstanding   { get; set; }
}
