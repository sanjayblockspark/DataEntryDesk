using DataEntryDesk.Helpers;
using DataEntryDesk.Forms;

namespace DataEntryDesk.Forms;

/// <summary>
/// Main application dashboard with direct shortcut action buttons and live KPI summary cards.
/// Header menu removed in favor of quick keyboard-driven dashboard buttons.
/// </summary>
public partial class MainForm : Form
{
    private Panel _cardBills    = null!;
    private Panel _cardPayments = null!;
    private Panel _cardOutst    = null!;
    private System.Windows.Forms.Timer _clockTimer = null!;

    public MainForm()
    {
        InitializeComponent();
        ApplyStyling();
        SetupTimer();
        RefreshDashboard();
    }

    // ─── Initialization & Styling ─────────────────────────────────────────────

    private void ApplyStyling()
    {
        BackColor = UiHelper.Background;
        Font      = UiHelper.FormFont;

        // Header Styling
        panelHeader.BackColor = UiHelper.Primary;

        // Dashboard Panel
        panelDashboard.BackColor = UiHelper.Background;

        // KPI Summary Cards
        _cardBills    = UiHelper.CreateDashboardCard("TODAY'S BILLS", "₹0.00", Color.FromArgb(25, 118, 210));
        _cardPayments = UiHelper.CreateDashboardCard("TODAY'S PAYMENTS", "₹0.00", Color.FromArgb(27, 94, 32));
        _cardOutst    = UiHelper.CreateDashboardCard("TOTAL OUTSTANDING", "₹0.00", Color.FromArgb(183, 28, 28));

        foreach (var card in new[] { _cardBills, _cardPayments, _cardOutst })
        {
            card.Size   = new Size(260, 90);
            card.Margin = new Padding(6, 4, 12, 4);
        }

        flpCards.Controls.Clear();
        flpCards.Controls.Add(_cardBills);
        flpCards.Controls.Add(_cardPayments);
        flpCards.Controls.Add(_cardOutst);

        // Populate Shortcut Action Buttons
        SetupShortcutButtons();

        // Status Strip
        statusStrip.BackColor = UiHelper.PrimaryDark;
        lblStatus.ForeColor   = Color.White;
        lblDateTime.ForeColor = Color.LightSteelBlue;
    }

    private void SetupShortcutButtons()
    {
        flpShortcuts.Controls.Clear();

        var btnPartyMaster = UiHelper.CreateShortcutButton(
            "F2", "Party Master", "Add, View & Manage Parties",
            Color.FromArgb(230, 81, 0), (_, _) => OpenPartyMaster());

        var btnBillEntry = UiHelper.CreateShortcutButton(
            "F3", "New Bill Entry", "Generate & Print Sales Bill",
            Color.FromArgb(25, 118, 210), (_, _) => OpenBillEntry());

        var btnBillList = UiHelper.CreateShortcutButton(
            "F4", "Bill History", "View & Search All Bills",
            Color.FromArgb(2, 136, 209), (_, _) => OpenBillList());

        var btnPaymentEntry = UiHelper.CreateShortcutButton(
            "F5", "New Payment", "Record Cash Payment Received",
            Color.FromArgb(46, 125, 50), (_, _) => OpenPaymentEntry());

        var btnPaymentList = UiHelper.CreateShortcutButton(
            "F6", "Payment History", "View & Search All Payments",
            Color.FromArgb(56, 142, 60), (_, _) => OpenPaymentList());

        var btnOutstanding = UiHelper.CreateShortcutButton(
            "F7", "Outstanding Report", "Party Balance & Ledger Summary",
            Color.FromArgb(123, 31, 162), (_, _) => OpenOutstandingReport());

        var btnBackup = UiHelper.CreateShortcutButton(
            "F8", "Backup Data", "Backup Database File to Folder",
            Color.FromArgb(69, 90, 100), (_, _) => ExecuteBackup());

        var btnExit = UiHelper.CreateShortcutButton(
            "Esc", "Exit Application", "Close DataEntryDesk Safely",
            Color.FromArgb(198, 40, 40), (_, _) => ConfirmExit());

        flpShortcuts.Controls.AddRange(new Control[] {
            btnPartyMaster,
            btnBillEntry,
            btnBillList,
            btnPaymentEntry,
            btnPaymentList,
            btnOutstanding,
            btnBackup,
            btnExit
        });
    }

    private void SetupTimer()
    {
        _clockTimer          = new System.Windows.Forms.Timer { Interval = 1000 };
        _clockTimer.Tick    += (_, _) => UpdateClock();
        _clockTimer.Start();
        UpdateClock();
    }

    private void UpdateClock()
    {
        lblDateTime.Text = "  " + DateTime.Now.ToString("ddd, dd MMM yyyy  HH:mm:ss");
    }

    // ─── Dashboard Refresh ────────────────────────────────────────────────────

    private void RefreshDashboard()
    {
        try
        {
            var summary = ServiceLocator.ReportRepo.GetDashboardSummary();
            UiHelper.UpdateCardAmount(_cardBills,    CurrencyHelper.FormatRupees(summary.TodayBillsTotal));
            UiHelper.UpdateCardAmount(_cardPayments, CurrencyHelper.FormatRupees(summary.TodayPaymentsTotal));
            UiHelper.UpdateCardAmount(_cardOutst,    CurrencyHelper.FormatRupees(summary.TotalOutstanding));
            lblStatus.Text = "System Ready | Press shortcut key (F2-F8) or click button";
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "Dashboard refresh failed");
            lblStatus.Text = "Dashboard refresh failed.";
        }
    }

    // ─── Actions ──────────────────────────────────────────────────────────────

    private void OpenPartyMaster()        => OpenForm(new PartyMasterForm());
    private void OpenBillEntry()          => OpenForm(new PartyBillEntryForm());
    private void OpenBillList()           => OpenForm(new BillListForm());
    private void OpenPaymentEntry()       => OpenForm(new PaymentEntryForm());
    private void OpenPaymentList()        => OpenForm(new PaymentListForm());
    private void OpenOutstandingReport()  => OpenForm(new OutstandingReportForm());

    private void ExecuteBackup()
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "Select Destination Folder for Database Backup",
            UseDescriptionForTitle = true
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        var (success, message, _) = ServiceLocator.Backup.Backup(dlg.SelectedPath);
        if (success)
            UiHelper.ShowSuccess(message, "Backup Successful");
        else
            UiHelper.ShowError(message, "Backup Failed");
    }

    private void ConfirmExit()
    {
        if (UiHelper.Confirm("Are you sure you want to exit DataEntryDesk?", "Exit Application"))
            Application.Exit();
    }

    private Form? _activeChildForm = null;

    private void ShowDashboard()
    {
        if (_activeChildForm != null)
        {
            _activeChildForm.Close();
            _activeChildForm.Dispose();
            _activeChildForm = null;
        }
        panelDashboard.Visible = true;
        panelDashboard.BringToFront();
        RefreshDashboard();
    }

    private void OpenForm(Form form)
    {
        if (_activeChildForm != null)
        {
            _activeChildForm.Close();
            _activeChildForm.Dispose();
            _activeChildForm = null;
        }

        _activeChildForm     = form;
        form.TopLevel        = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock            = DockStyle.Fill;

        panelDashboard.Visible = false;
        panelMainContainer.Controls.Add(form);

        form.FormClosed += (_, _) =>
        {
            _activeChildForm = null;
            panelDashboard.Visible = true;
            panelDashboard.BringToFront();
            RefreshDashboard();
        };

        form.Show();
        form.BringToFront();
    }

    // ─── Global Keyboard Shortcuts ───────────────────────────────────────────

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.F1: ShowDashboard();         return true;
            case Keys.F2: OpenPartyMaster();       return true;
            case Keys.F3: OpenBillEntry();         return true;
            case Keys.F4: OpenBillList();          return true;
            case Keys.F5: OpenPaymentEntry();      return true;
            case Keys.F6: OpenPaymentList();       return true;
            case Keys.F7: OpenOutstandingReport(); return true;
            case Keys.F8: ExecuteBackup();         return true;
            case Keys.Escape: ConfirmExit();       return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            if (!UiHelper.Confirm("Are you sure you want to exit DataEntryDesk?", "Exit Application"))
                e.Cancel = true;
        }
        base.OnFormClosing(e);
    }
}
