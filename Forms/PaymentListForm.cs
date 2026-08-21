using DataEntryDesk.Helpers;
using DataEntryDesk.Models;

namespace DataEntryDesk.Forms;

public partial class PaymentListForm : Form
{
    public PaymentListForm()
    {
        InitializeComponent();
        ApplyStyling();
        LoadPayments();
    }

    private void ApplyStyling()
    {
        BackColor = UiHelper.Background;
        panelHeader.BackColor  = UiHelper.Primary;
        lblTitle.Font          = new Font("Segoe UI", 14, FontStyle.Bold);
        lblTitle.ForeColor     = Color.White;
        panelFilters.BackColor = UiHelper.CardBackground;
        panelContent.BackColor = UiHelper.CardBackground;

        UiHelper.StylePrimary(btnSearch);
        UiHelper.StyleSecondary(btnClear);
        UiHelper.StylePrimary(btnPrint);
        UiHelper.StyleSecondary(btnEdit);
        UiHelper.StyleSecondary(btnClose);
        UiHelper.StyleGrid(dgvPayments);

        dgvPayments.Columns.Clear();
        dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { Name="PaymentID",  HeaderText="ID",          Width=40,  Visible=false });
        dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { Name="PaymentNo",  HeaderText="Payment No",  Width=160 });
        dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { Name="PaymentDate",HeaderText="Date",        Width=100 });
        dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { Name="PartyName",  HeaderText="Party Name",  Width=200, AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill });
        dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { Name="PaymentMode",HeaderText="Mode",        Width=70  });
        dgvPayments.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name="Amount", HeaderText="Amount", Width=110,
            DefaultCellStyle = { Alignment=DataGridViewContentAlignment.MiddleRight }
        });
        dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { Name="Note", HeaderText="Note", Width=160 });
    }

    private void LoadPayments(string? party=null, string? payNo=null, DateTime? from=null, DateTime? to=null)
    {
        try
        {
            var payments = ServiceLocator.Payment.Search(party, payNo, from, to);
            dgvPayments.Rows.Clear();
            foreach (var p in payments)
                dgvPayments.Rows.Add(p.PaymentID, p.PaymentNo, p.PaymentDate.ToString("dd/MM/yyyy"),
                    p.PartyName, p.PaymentMode, CurrencyHelper.FormatRupees(p.Amount), p.Note);
            lblCount.Text = $"{payments.Count} record(s)";
        }
        catch (Exception ex) { Serilog.Log.Error(ex, "Load payments failed"); UiHelper.ShowError("Failed to load payments."); }
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        DateTime? from = chkFrom.Checked ? (DateTime?)dtpFrom.Value.Date : null;
        DateTime? to   = chkTo.Checked   ? (DateTime?)dtpTo.Value.Date   : null;
        LoadPayments(txtPartySearch.Text, txtPaymentNo.Text, from, to);
    }
    private void btnClear_Click(object sender, EventArgs e)
    {
        txtPartySearch.Clear(); txtPaymentNo.Clear();
        chkFrom.Checked = false; chkTo.Checked = false;
        LoadPayments();
    }
    private void dgvPayments_DoubleClick(object sender, EventArgs e) => OpenSelected();
    private void btnClose_Click(object sender, EventArgs e)        => Close();

    private void OpenSelected()
    {
        if (dgvPayments.CurrentRow == null) return;
        int id = Convert.ToInt32(dgvPayments.CurrentRow.Cells["PaymentID"].Value);
        if (id <= 0) return;
        try
        {
            var pay = ServiceLocator.Payment.GetById(id);
            if (pay == null) { UiHelper.ShowError("Payment not found."); return; }
            using var form = new PaymentPrintForm(pay);
            form.ShowDialog();
        }
        catch (Exception ex) { Serilog.Log.Error(ex, "Open payment failed"); UiHelper.ShowError("Failed to open payment."); }
    }

    private void btnPrint_Click(object sender, EventArgs e) => OpenSelected();

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (dgvPayments.CurrentRow == null) { UiHelper.ShowWarning("Please select a payment to edit."); return; }
        int id = Convert.ToInt32(dgvPayments.CurrentRow.Cells["PaymentID"].Value);
        if (id <= 0) return;

        using var form = new PaymentEntryForm();
        form.LoadPaymentForEdit(id);
        form.ShowDialog();
        LoadPayments();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (dgvPayments.CurrentRow == null) { UiHelper.ShowWarning("Please select a payment to delete."); return; }
        int id = Convert.ToInt32(dgvPayments.CurrentRow.Cells["PaymentID"].Value);
        string payNo = dgvPayments.CurrentRow.Cells["PaymentNo"].Value?.ToString() ?? "";
        if (id <= 0) return;

        if (UiHelper.Confirm($"Are you sure you want to delete Payment '{payNo}'?", "Delete Payment"))
        {
            var (ok, err) = ServiceLocator.Payment.DeletePayment(id);
            if (!ok) { UiHelper.ShowError(err); return; }
            UiHelper.ShowSuccess("Payment deleted successfully.");
            LoadPayments();
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Escape:           Close(); return true;
            case Keys.F5:               btnSearch_Click(this, EventArgs.Empty); return true;
            case Keys.Return:           OpenSelected(); return true;
            case Keys.Control | Keys.P: btnPrint_Click(this, EventArgs.Empty); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
