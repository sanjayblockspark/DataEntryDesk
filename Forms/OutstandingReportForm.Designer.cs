namespace DataEntryDesk.Forms;

partial class OutstandingReportForm
{
    private System.ComponentModel.IContainer components = null!;

    private Panel          panelHeader   = null!;
    private Label          lblTitle      = null!;
    private Panel          panelFilters  = null!;
    private ComboBox       cboParty      = null!;
    private CheckBox       chkFrom       = null!;
    private DateTimePicker dtpFrom       = null!;
    private CheckBox       chkTo         = null!;
    private DateTimePicker dtpTo         = null!;
    private Button         btnSearch     = null!;
    private Button         btnClear      = null!;
    private Panel          panelContent  = null!;
    private DataGridView   dgvTransactions = null!;
    private Label          lblCount      = null!;
    private Panel          panelSummary  = null!;
    private Label          lblOpening    = null!;
    private Label          lblTotalBills = null!;
    private Label          lblTotalPay   = null!;
    private Label          lblSepLine    = null!;
    private Label          lblOutstanding= null!;
    private Panel          panelBtns     = null!;
    private Button         btnPrint      = null!;
    private Button         btnClose      = null!;

    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        panelHeader = new Panel { Dock = DockStyle.Top, Height = 50 };
        lblTitle = new Label { Text = "  Outstanding Report", AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        panelHeader.Controls.Add(lblTitle);

        // Filters
        panelFilters = new Panel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(10, 8, 10, 6) };

        var lblPartyFilter = new Label { Text = "Party:", AutoSize = true, Location = new Point(10, 12) };
        cboParty = new ComboBox { Location = new Point(56, 8), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
        chkFrom  = new CheckBox { Text = "From:", Location = new Point(310, 12), AutoSize = true };
        dtpFrom  = new DateTimePicker { Location = new Point(366, 8), Width = 120, Format = DateTimePickerFormat.Short, Enabled = false };
        chkTo    = new CheckBox { Text = "To:", Location = new Point(498, 12), AutoSize = true };
        dtpTo    = new DateTimePicker { Location = new Point(532, 8), Width = 120, Format = DateTimePickerFormat.Short, Value = DateTime.Today, Enabled = false };
        btnSearch = new Button { Text = "Search (F5)", Location = new Point(666, 8), Size = new Size(110, 30) };
        btnClear  = new Button { Text = "Clear",       Location = new Point(782, 8), Size = new Size(70,  30) };

        chkFrom.CheckedChanged += (_, _) => dtpFrom.Enabled = chkFrom.Checked;
        chkTo.CheckedChanged   += (_, _) => dtpTo.Enabled   = chkTo.Checked;
        btnSearch.Click += btnSearch_Click;
        btnClear.Click  += btnClear_Click;

        panelFilters.Controls.AddRange(new Control[] { lblPartyFilter, cboParty, chkFrom, dtpFrom, chkTo, dtpTo, btnSearch, btnClear });

        // Summary panel
        panelSummary = new Panel { Dock = DockStyle.Bottom, Height = 110, Padding = new Padding(16, 8, 16, 8) };
        var boldF = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        lblOpening   = SL(0,  8, "");
        lblTotalBills= SL(0, 28, "");
        lblTotalPay  = SL(0, 48, "");
        lblSepLine   = new Label { AutoSize=false, Location=new Point(0,68), Width=600, Height=2, BorderStyle=BorderStyle.Fixed3D };
        lblOutstanding = new Label
        {
            AutoSize = false, Location = new Point(0, 74), Size = new Size(600, 28),
            Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Helpers.UiHelper.Danger
        };
        panelSummary.Controls.AddRange(new Control[] { lblOpening, lblTotalBills, lblTotalPay, lblSepLine, lblOutstanding });

        // Content
        panelContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 4, 10, 0) };
        dgvTransactions = new DataGridView { Dock = DockStyle.Fill };
        lblCount = new Label { Dock = DockStyle.Bottom, Height = 22, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.Gray };
        panelContent.Controls.Add(dgvTransactions);
        panelContent.Controls.Add(lblCount);

        // Buttons
        panelBtns = new Panel { Dock = DockStyle.Bottom, Height = 54 };
        btnPrint = new Button { Text = "🖨 Print",      Location = new Point(14, 10), Size = new Size(100, 36) };
        btnClose = new Button { Text = "Close (Esc)", Location = new Point(122, 10), Size = new Size(110, 36) };
        btnPrint.Click += btnPrint_Click;
        btnClose.Click += btnClose_Click;
        panelBtns.Controls.AddRange(new Control[] { btnPrint, btnClose });

        Controls.Add(panelContent);
        Controls.Add(panelSummary);
        Controls.Add(panelBtns);
        Controls.Add(panelFilters);
        Controls.Add(panelHeader);

        Text = "Outstanding Report"; Size = new Size(1000, 700); MinimumSize = new Size(860, 580);
        StartPosition = FormStartPosition.CenterScreen; Font = new Font("Segoe UI", 10);
    }

    private static Label SL(int x, int y, string text) =>
        new() { AutoSize = false, Location = new Point(x, y), Size = new Size(600, 20),
                Text = text, Font = new Font("Segoe UI", 9.5f) };
}
