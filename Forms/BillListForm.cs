using DataEntryDesk.Helpers;
using DataEntryDesk.Models;

namespace DataEntryDesk.Forms;

public partial class BillListForm : Form
{
    public BillListForm()
    {
        InitializeComponent();
        ApplyStyling();
        LoadBills();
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
        UiHelper.StyleGrid(dgvBills);

        dgvBills.Columns.Clear();
        dgvBills.Columns.Add(new DataGridViewTextBoxColumn { Name="BillID",     HeaderText="ID",          Width=40,  Visible=false });
        dgvBills.Columns.Add(new DataGridViewTextBoxColumn { Name="BillNo",     HeaderText="Bill No",     Width=160 });
        dgvBills.Columns.Add(new DataGridViewTextBoxColumn { Name="BillDate",   HeaderText="Date",        Width=100 });
        dgvBills.Columns.Add(new DataGridViewTextBoxColumn { Name="PartyName",  HeaderText="Party Name",  Width=220, AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill });
        dgvBills.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name="TotalAmount", HeaderText="Total Amount", Width=120,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
    }

    private void LoadBills(string? partyName = null, string? billNo = null, DateTime? from = null, DateTime? to = null)
    {
        try
        {
            var bills = ServiceLocator.Bill.Search(partyName, billNo, from, to);
            dgvBills.Rows.Clear();
            foreach (var b in bills)
                dgvBills.Rows.Add(b.BillID, b.BillNo, b.BillDate.ToString("dd/MM/yyyy"),
                    b.PartyName, CurrencyHelper.FormatRupees(b.TotalAmount));
            lblCount.Text = $"{bills.Count} record(s)";
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "Load bills failed");
            UiHelper.ShowError("Failed to load bills.");
        }
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        DateTime? from = chkFrom.Checked ? (DateTime?)dtpFrom.Value.Date : null;
        DateTime? to   = chkTo.Checked   ? (DateTime?)dtpTo.Value.Date   : null;
        LoadBills(txtPartySearch.Text, txtBillNo.Text, from, to);
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        txtPartySearch.Clear(); txtBillNo.Clear();
        chkFrom.Checked = false; chkTo.Checked = false;
        LoadBills();
    }

    private void dgvBills_DoubleClick(object sender, EventArgs e) => OpenSelectedBill();

    private void OpenSelectedBill()
    {
        if (dgvBills.CurrentRow == null) return;
        int id = Convert.ToInt32(dgvBills.CurrentRow.Cells["BillID"].Value);
        if (id <= 0) return;
        try
        {
            var bill = ServiceLocator.Bill.GetById(id);
            if (bill == null) { UiHelper.ShowError("Bill not found."); return; }
            using var form = new BillPrintForm(bill);
            form.ShowDialog();
        }
        catch (Exception ex) { Serilog.Log.Error(ex, "Open bill failed"); UiHelper.ShowError("Failed to open bill."); }
    }

    private void btnPrint_Click(object sender, EventArgs e) => PrintAll();

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (dgvBills.CurrentRow == null) { UiHelper.ShowWarning("Please select a bill to edit."); return; }
        int id = Convert.ToInt32(dgvBills.CurrentRow.Cells["BillID"].Value);
        if (id <= 0) return;

        using var form = new PartyBillEntryForm();
        form.LoadBillForEdit(id);
        form.ShowDialog();
        LoadBills();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (dgvBills.CurrentRow == null) { UiHelper.ShowWarning("Please select a bill to delete."); return; }
        int id = Convert.ToInt32(dgvBills.CurrentRow.Cells["BillID"].Value);
        string billNo = dgvBills.CurrentRow.Cells["BillNo"].Value?.ToString() ?? "";
        if (id <= 0) return;

        if (UiHelper.Confirm($"Are you sure you want to delete Bill '{billNo}'?", "Delete Bill"))
        {
            var (ok, err) = ServiceLocator.Bill.DeleteBill(id);
            if (!ok) { UiHelper.ShowError(err); return; }
            UiHelper.ShowSuccess("Bill deleted successfully.");
            LoadBills();
        }
    }

    private void PrintAll()
    {
        if (dgvBills.CurrentRow == null) { UiHelper.ShowWarning("Select a bill first."); return; }
        OpenSelectedBill();  // Opens print form
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Escape:           Close(); return true;
            case Keys.F5:               btnSearch_Click(this, EventArgs.Empty); return true;
            case Keys.Control | Keys.F: txtPartySearch.Focus(); return true;
            case Keys.Control | Keys.P: btnPrint_Click(this, EventArgs.Empty); return true;
            case Keys.Return:           OpenSelectedBill(); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
