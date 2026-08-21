namespace DataEntryDesk.Forms;

partial class PartyMasterForm
{
    private System.ComponentModel.IContainer components = null!;

    // ─── Controls ─────────────────────────────────────────────────────────────
    private Panel         panelLeft          = null!;
    private Panel         panelRight         = null!;
    private Label         lblTitle           = null!;
    private Label         lblName            = null!;
    private TextBox       txtName            = null!;
    private Label         lblErrName         = null!;
    private Label         lblMobile          = null!;
    private TextBox       txtMobile          = null!;
    private Label         lblErrMobile       = null!;
    private Label         lblAddress         = null!;
    private TextBox       txtAddress         = null!;
    private Label         lblOpeningBalance  = null!;
    private TextBox       txtOpeningBalance  = null!;
    private Label         lblErrBalance      = null!;
    private CheckBox      chkActive          = null!;
    private Button        btnNew             = null!;
    private Button        btnSave            = null!;
    private Button        btnUpdate          = null!;
    private Button        btnDeactivate      = null!;
    private Button        btnClear           = null!;
    private Button        btnClose           = null!;
    private Panel         panelSearch        = null!;
    private TextBox       txtSearchName      = null!;
    private TextBox       txtSearchMobile    = null!;
    private Button        btnSearch          = null!;
    private Button        btnClearSearch     = null!;
    private DataGridView  dgvParties         = null!;
    private Label         lblCount           = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        // ── Left Panel (Form Fields) ───────────────────────────────────────────
        panelLeft = new Panel
        {
            Dock      = DockStyle.Left,
            Width     = 300,
            Padding   = new Padding(16),
            BackColor = Color.White
        };

        lblTitle = new Label { Text = "Party Master", AutoSize = true, Location = new Point(16, 14) };

        int y = 50;
        lblName = MakeLabel("Party Name *", 16, y); y += 20;
        txtName = MakeTextBox(16, y, 262); y += 28;
        lblErrName = MakeErrLabel(16, y); y += 18;

        lblMobile = MakeLabel("Mobile", 16, y); y += 20;
        txtMobile = MakeTextBox(16, y, 262); y += 28;
        lblErrMobile = MakeErrLabel(16, y); y += 18;

        lblAddress = MakeLabel("Address", 16, y); y += 20;
        txtAddress = new TextBox { Location = new Point(16, y), Size = new Size(262, 56), Multiline = true, ScrollBars = ScrollBars.Vertical }; y += 64;

        lblOpeningBalance = MakeLabel("Opening Balance (₹)", 16, y); y += 20;
        txtOpeningBalance = MakeTextBox(16, y, 180); y += 28;
        lblErrBalance = MakeErrLabel(16, y); y += 18;
        txtOpeningBalance.Text = "0.00";
        txtOpeningBalance.KeyPress += Helpers.ValidationHelper.NumericOnly_KeyPress;

        chkActive = new CheckBox { Text = "Active", Checked = true, Location = new Point(16, y), AutoSize = true }; y += 30;

        // Buttons
        btnNew        = MakeButton("New",          16, y, 120); 
        btnSave       = MakeButton("Save",         146, y, 120); y += 44;
        btnUpdate     = MakeButton("Update",       16, y, 120);
        btnDeactivate = MakeButton("Deactivate",   146, y, 120); y += 44;
        btnClear      = MakeButton("Clear",        16, y, 120);
        btnClose      = MakeButton("Close",        146, y, 120);

        btnNew.Click        += btnNew_Click;
        btnSave.Click       += btnSave_Click;
        btnUpdate.Click     += btnUpdate_Click;
        btnDeactivate.Click += btnDeactivate_Click;
        btnClear.Click      += btnClear_Click;
        btnClose.Click      += btnClose_Click;

        panelLeft.Controls.AddRange(new Control[]
        {
            lblTitle, lblName, txtName, lblErrName,
            lblMobile, txtMobile, lblErrMobile,
            lblAddress, txtAddress,
            lblOpeningBalance, txtOpeningBalance, lblErrBalance,
            chkActive, btnNew, btnSave, btnUpdate, btnDeactivate, btnClear, btnClose
        });

        // ── Right Panel (Search + Grid) ────────────────────────────────────────
        panelRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

        panelSearch = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White, Padding = new Padding(8) };
        txtSearchName   = new TextBox { PlaceholderText = "Search by party name...", Location = new Point(8,  10), Width = 180 };
        txtSearchMobile = new TextBox { PlaceholderText = "Mobile...",               Location = new Point(196, 10), Width = 120 };
        btnSearch       = new Button  { Text = "Search",  Location = new Point(324, 8),  Size = new Size(70, 28) };
        btnClearSearch  = new Button  { Text = "Clear",   Location = new Point(400, 8),  Size = new Size(60, 28) };

        txtSearchName.KeyDown += txtSearchName_KeyDown;
        btnSearch.Click       += btnSearch_Click;
        btnClearSearch.Click  += btnClearSearch_Click;

        panelSearch.Controls.AddRange(new Control[] { txtSearchName, txtSearchMobile, btnSearch, btnClearSearch });

        dgvParties = new DataGridView { Dock = DockStyle.Fill };
        dgvParties.SelectionChanged += dgvParties_SelectionChanged;
        dgvParties.DoubleClick      += dgvParties_DoubleClick;

        lblCount = new Label { Dock = DockStyle.Bottom, Height = 22, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.Gray };

        panelRight.Controls.Add(dgvParties);
        panelRight.Controls.Add(lblCount);
        panelRight.Controls.Add(panelSearch);

        // ── Form ──────────────────────────────────────────────────────────────
        Controls.Add(panelRight);
        Controls.Add(panelLeft);

        Text          = "Party Master";
        Size          = new Size(960, 620);
        MinimumSize   = new Size(860, 500);
        StartPosition = FormStartPosition.CenterScreen;
        Font          = new Font("Segoe UI", 10);
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private static Label MakeLabel(string text, int x, int y) =>
        new() { Text = text, AutoSize = true, Location = new Point(x, y), Font = new Font("Segoe UI", 9, FontStyle.Bold) };

    private static TextBox MakeTextBox(int x, int y, int w) =>
        new() { Location = new Point(x, y), Width = w };

    private static Button MakeButton(string text, int x, int y, int w) =>
        new() { Text = text, Location = new Point(x, y), Size = new Size(w, 36) };

    private static Label MakeErrLabel(int x, int y) =>
        new() { AutoSize = true, Location = new Point(x, y), ForeColor = Color.FromArgb(183, 28, 28), Font = new Font("Segoe UI", 8.5f) };
}
