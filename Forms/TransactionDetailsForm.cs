using DataEntryDesk.Helpers;

namespace DataEntryDesk.Forms;

/// <summary>
/// TransactionDetailsForm — a generic viewer for Bill or Payment details.
/// Opened from the Outstanding Report when clicking a reference number.
/// (Delegated to BillPrintForm / PaymentPrintForm in the current design;
///  this form is kept as a lightweight redirect/wrapper for future extensibility.)
/// </summary>
public partial class TransactionDetailsForm : Form
{
    public enum TransactionType { Bill, Payment }

    public TransactionDetailsForm(TransactionType type, int referenceId)
    {
        InitializeComponent();
        ApplyStyling();
        Load += (_, _) => LoadDetails(type, referenceId);
    }

    private void ApplyStyling()
    {
        BackColor = UiHelper.Background;
        panelHeader.BackColor = UiHelper.Primary;
        lblTitle.Font      = new Font("Segoe UI", 13, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        panelContent.BackColor = UiHelper.CardBackground;
        UiHelper.StyleSecondary(btnClose);
    }

    private void LoadDetails(TransactionType type, int id)
    {
        try
        {
            if (type == TransactionType.Bill)
            {
                var bill = ServiceLocator.Bill.GetById(id);
                if (bill == null) { UiHelper.ShowError("Bill not found."); Close(); return; }
                // Embed BillPrintForm content inline
                Hide();
                using var form = new BillPrintForm(bill);
                form.ShowDialog();
                Close();
            }
            else
            {
                var pay = ServiceLocator.Payment.GetById(id);
                if (pay == null) { UiHelper.ShowError("Payment not found."); Close(); return; }
                Hide();
                using var form = new PaymentPrintForm(pay);
                form.ShowDialog();
                Close();
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "TransactionDetailsForm load failed");
            UiHelper.ShowError("Failed to load transaction details.");
            Close();
        }
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape) { Close(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
