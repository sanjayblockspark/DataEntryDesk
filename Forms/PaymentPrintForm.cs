using DataEntryDesk.Helpers;
using DataEntryDesk.Models;

namespace DataEntryDesk.Forms;

public partial class PaymentPrintForm : Form
{
    private readonly Payment _payment;

    public PaymentPrintForm(Payment payment)
    {
        _payment = payment;
        InitializeComponent();
        ApplyStyling();
        LoadPayment();
    }

    private void ApplyStyling()
    {
        BackColor = UiHelper.Background;
        panelHeader.BackColor  = UiHelper.Primary;
        lblTitle.Font          = new Font("Segoe UI", 14, FontStyle.Bold);
        lblTitle.ForeColor     = Color.White;
        panelContent.BackColor = UiHelper.CardBackground;

        UiHelper.StylePrimary(btnPrint);
        UiHelper.StyleSecondary(btnClose);
    }

    private void LoadPayment()
    {
        Text               = $"Payment — {_payment.PaymentNo}";
        lblCompany.Text    = AppSettings.Instance.CompanyName;
        lblCompanyAddr.Text = AppSettings.Instance.CompanyAddress;
        lblPaymentNo.Text  = $"Payment No: {_payment.PaymentNo}";
        lblDate.Text       = $"Date:       {_payment.PaymentDate:dd/MM/yyyy}";
        lblParty.Text      = $"Party:      {_payment.PartyName}";
        lblMode.Text       = $"Mode:       CASH";
        lblAmount.Text     = $"Amount:     {CurrencyHelper.FormatRupees(_payment.Amount)}";
        lblNote.Text       = string.IsNullOrWhiteSpace(_payment.Note) ? "" : $"Note:       {_payment.Note}";
    }

    private void btnPrint_Click(object sender, EventArgs e)
    {
        try { ServiceLocator.Print.PrintPayment(_payment, showPreview: false); }
        catch (Exception ex) { Serilog.Log.Error(ex, "Print failed"); UiHelper.ShowError("Print failed."); }
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)           { Close(); return true; }
        if (keyData == (Keys.Control|Keys.P)) { btnPrint_Click(this, EventArgs.Empty); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
