using DataEntryDesk.Helpers;
using DataEntryDesk.Models;

namespace DataEntryDesk.Forms;

/// <summary>
/// Outstanding Report — shows bills + payments for a party in a date range.
/// Clicking a bill/payment reference opens the full details.
/// Summary shows: Opening Balance + Bills - Payments = Outstanding.
/// </summary>
public partial class OutstandingReportForm : Form
{
    private int? _selectedPartyId = null;
    private List<OutstandingTransaction> _currentTransactions = new();

    public OutstandingReportForm()
    {
        InitializeComponent();
        ApplyStyling();
        LoadPartyList();
    }

    private void ApplyStyling()
    {
        BackColor = UiHelper.Background;
        panelHeader.BackColor   = UiHelper.Primary;
        lblTitle.Font           = new Font("Segoe UI", 14, FontStyle.Bold);
        lblTitle.ForeColor      = Color.White;
        panelFilters.BackColor  = UiHelper.CardBackground;
        panelContent.BackColor  = UiHelper.CardBackground;
        panelSummary.BackColor  = Color.FromArgb(227, 242, 253);

        UiHelper.StylePrimary(btnSearch);
        UiHelper.StyleSecondary(btnClear);
        UiHelper.StylePrimary(btnPrint);
        UiHelper.StyleSecondary(btnClose);
        UiHelper.StyleGrid(dgvTransactions);

        // Grid columns
        dgvTransactions.Columns.Clear();
        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn { Name="RefID",   HeaderText="ID",           Width=40,  Visible=false });
        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn { Name="RefType", HeaderText="Type",         Width=40,  Visible=false });
        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn { Name="Date",    HeaderText="Date",         Width=100 });
        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name="Type", HeaderText="Type", Width=80,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9, FontStyle.Bold) }
        });

        // Clickable Reference No column
        var colRef = new DataGridViewLinkColumn
        {
            Name           = "ReferenceNo",
            HeaderText     = "Reference No",
            Width          = 160,
            LinkColor      = UiHelper.Primary,
            ActiveLinkColor = UiHelper.PrimaryDark,
            VisitedLinkColor = UiHelper.Primary
        };
        dgvTransactions.Columns.Add(colRef);

        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name="Amount", HeaderText="Amount", Width=120,
            DefaultCellStyle = { Alignment=DataGridViewContentAlignment.MiddleRight }
        });

        dgvTransactions.CellContentClick += dgvTransactions_CellContentClick;
        dgvTransactions.CellFormatting   += dgvTransactions_CellFormatting;
    }

    private void LoadPartyList()
    {
        try
        {
            cboParty.Items.Clear();
            cboParty.Items.Add(new PartyItem(0, "— All Parties —"));
            var parties = ServiceLocator.Party.GetActive();
            foreach (var p in parties)
                cboParty.Items.Add(new PartyItem(p.PartyID, p.PartyName));
            cboParty.SelectedIndex = 0;
        }
        catch (Exception ex) { Serilog.Log.Error(ex, "Load party list failed"); }
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            _selectedPartyId = (cboParty.SelectedItem is PartyItem pi && pi.PartyId > 0)
                ? (int?)pi.PartyId : null;

            DateTime? from = chkFrom.Checked ? (DateTime?)dtpFrom.Value.Date : null;
            DateTime? to   = chkTo.Checked   ? (DateTime?)dtpTo.Value.Date   : null;

            _currentTransactions = ServiceLocator.ReportRepo
                .GetOutstandingTransactions(_selectedPartyId, from, to);

            decimal effectiveOpening = ServiceLocator.ReportRepo.GetEffectiveOpeningBalance(_selectedPartyId, from);
            decimal totalBills       = _currentTransactions.Where(t => t.TransactionType == "BILL").Sum(t => t.Amount);
            decimal totalPayments    = _currentTransactions.Where(t => t.TransactionType == "PAYMENT").Sum(t => t.Amount);
            decimal outstanding      = effectiveOpening + totalBills - totalPayments;

            // Fill grid
            dgvTransactions.Rows.Clear();

            // First Row: Opening Balance of Party (Prv Bills - Pre Payments + Opening)
            dgvTransactions.Rows.Add(
                0, "OPENING",
                from.HasValue ? from.Value.ToString("dd/MM/yyyy") : "-",
                "OPENING",
                "Opening Balance",
                CurrencyHelper.FormatRupees(effectiveOpening));

            foreach (var tx in _currentTransactions)
                dgvTransactions.Rows.Add(tx.ReferenceID, tx.TransactionType,
                    tx.TransactionDate.ToString("dd/MM/yyyy"),
                    tx.TransactionType,
                    tx.ReferenceNo,
                    CurrencyHelper.FormatRupees(tx.Amount));

            // Summary
            lblOpening.Text     = $"Opening Balance  :  {CurrencyHelper.FormatRupees(effectiveOpening)}";
            lblTotalBills.Text  = $"Total Bill Amount   :  {CurrencyHelper.FormatRupees(totalBills)}";
            lblTotalPay.Text    = $"Total Payment Amount:  {CurrencyHelper.FormatRupees(totalPayments)}";
            lblOutstanding.Text = $"Outstanding Amount  :  {CurrencyHelper.FormatRupees(outstanding)}";
            lblOutstanding.ForeColor = outstanding > 0 ? UiHelper.Danger : UiHelper.Success;

            lblCount.Text = $"{dgvTransactions.Rows.Count} row(s)";
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "Outstanding report search failed");
            UiHelper.ShowError("Failed to load outstanding report.");
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        cboParty.SelectedIndex = 0;
        chkFrom.Checked = false; chkTo.Checked = false;
        dgvTransactions.Rows.Clear();
        _currentTransactions.Clear();
        lblOpening.Text = lblTotalBills.Text = lblTotalPay.Text = lblOutstanding.Text = "";
    }

    // ─── Drill-Down ───────────────────────────────────────────────────────────

    private void dgvTransactions_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvTransactions.Columns[e.ColumnIndex].Name != "ReferenceNo") return;

        var row     = dgvTransactions.Rows[e.RowIndex];
        int refId   = Convert.ToInt32(row.Cells["RefID"].Value);
        string type = row.Cells["RefType"].Value?.ToString() ?? "";

        try
        {
            if (type == "BILL" && refId > 0)
            {
                var bill = ServiceLocator.Bill.GetById(refId);
                if (bill == null) { UiHelper.ShowError("Bill not found."); return; }
                using var form = new BillPrintForm(bill);
                form.ShowDialog();
            }
            else if (type == "PAYMENT" && refId > 0)
            {
                var pay = ServiceLocator.Payment.GetById(refId);
                if (pay == null) { UiHelper.ShowError("Payment not found."); return; }
                using var form = new PaymentPrintForm(pay);
                form.ShowDialog();
            }
        }
        catch (Exception ex) { Serilog.Log.Error(ex, "Drill-down failed"); UiHelper.ShowError("Failed to open details."); }
    }

    private void dgvTransactions_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvTransactions.Columns[e.ColumnIndex].Name != "Type") return;
        string? type = dgvTransactions.Rows[e.RowIndex].Cells["Type"].Value?.ToString();
        if (e.CellStyle != null)
        {
            if (type == "BILL")
                e.CellStyle.ForeColor = UiHelper.Danger;
            else if (type == "PAYMENT")
                e.CellStyle.ForeColor = UiHelper.Success;
            else if (type == "OPENING")
                e.CellStyle.ForeColor = UiHelper.Primary;
        }
        e.FormattingApplied   = true;
    }

    // ─── Print / PDF ──────────────────────────────────────────────────────────

    private void btnPrint_Click(object sender, EventArgs e)
    {
        if (!_currentTransactions.Any()) { UiHelper.ShowWarning("Run a search first."); return; }
        try
        {
            var pi = cboParty.SelectedItem as PartyItem;
            string partyLabel = (pi?.PartyId > 0) ? pi.Name : "All Parties";
            DateTime? from = chkFrom.Checked ? (DateTime?)dtpFrom.Value.Date : null;
            DateTime? to   = chkTo.Checked   ? (DateTime?)dtpTo.Value.Date   : null;

            decimal opening  = ServiceLocator.ReportRepo.GetOpeningBalance(_selectedPartyId);
            decimal bills    = _currentTransactions.Where(t=>t.TransactionType=="BILL").Sum(t=>t.Amount);
            decimal payments = _currentTransactions.Where(t=>t.TransactionType=="PAYMENT").Sum(t=>t.Amount);

            ServiceLocator.Print.PrintOutstanding(partyLabel, from, to, opening, bills, payments, _currentTransactions, showPreview: false);
        }
        catch (Exception ex) { Serilog.Log.Error(ex, "Print outstanding failed"); UiHelper.ShowError("Print failed."); }
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Escape:           Close(); return true;
            case Keys.F5:               btnSearch_Click(this, EventArgs.Empty); return true;
            case Keys.Control | Keys.P: btnPrint_Click(this, EventArgs.Empty); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    // ─── Helper type ──────────────────────────────────────────────────────────
    private class PartyItem
    {
        public int    PartyId { get; }
        public string Name    { get; }
        public PartyItem(int id, string name) { PartyId = id; Name = name; }
        public override string ToString() => Name;
    }
}
