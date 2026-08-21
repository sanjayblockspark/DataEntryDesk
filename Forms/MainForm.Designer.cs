namespace DataEntryDesk.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    // ─── Controls ─────────────────────────────────────────────────────────────
    private Panel                 panelHeader       = null!;
    private Label                 lblAppTitle       = null!;
    private Label                 lblSubtitle       = null!;
    private Button                btnHome           = null!;
    private Panel                 panelMainContainer= null!;
    private Panel                 panelDashboard    = null!;
    private Label                 lblDashTitle      = null!;
    private FlowLayoutPanel       flpCards          = null!;
    private Label                 lblShortcutsTitle = null!;
    private FlowLayoutPanel       flpShortcuts      = null!;
    private StatusStrip           statusStrip       = null!;
    private ToolStripStatusLabel  lblStatus         = null!;
    private ToolStripStatusLabel  lblDateTime       = null!;
    private ToolStripStatusLabel  lblSpring         = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        // ── Header Panel ──────────────────────────────────────────────────────
        panelHeader = new Panel
        {
            Dock   = DockStyle.Top,
            Height = 72
        };
        lblAppTitle = new Label
        {
            Text      = "  DataEntryDesk",
            Font      = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize  = false,
            Bounds    = new Rectangle(0, 12, 400, 32),
            TextAlign = ContentAlignment.MiddleLeft
        };
        lblSubtitle = new Label
        {
            Text      = "  Fast & Intelligent Business Billing & Accounting System",
            Font      = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(186, 210, 255),
            AutoSize  = false,
            Bounds    = new Rectangle(0, 42, 450, 22),
            TextAlign = ContentAlignment.MiddleLeft
        };

        btnHome = new Button
        {
            Text      = "🏠 Dashboard (F1)",
            Font      = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(25, 118, 210),
            FlatStyle = FlatStyle.Flat,
            Bounds    = new Rectangle(760, 18, 160, 38),
            Anchor    = AnchorStyles.Top | AnchorStyles.Right,
            Cursor    = Cursors.Hand
        };
        btnHome.FlatAppearance.BorderSize = 0;
        btnHome.Click += (_, _) => ShowDashboard();

        panelHeader.Controls.Add(lblAppTitle);
        panelHeader.Controls.Add(lblSubtitle);
        panelHeader.Controls.Add(btnHome);

        // ── Main Container & Dashboard Panel ─────────────────────────────────
        panelMainContainer = new Panel
        {
            Dock = DockStyle.Fill
        };

        panelDashboard = new Panel
        {
            Dock       = DockStyle.Fill,
            Padding    = new Padding(24),
            AutoScroll = true
        };
        lblDashTitle = new Label
        {
            Text      = "📊 Dashboard Summary — Today",
            Font      = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Helpers.UiHelper.Primary,
            AutoSize  = false,
            Bounds    = new Rectangle(20, 16, 400, 28),
            TextAlign = ContentAlignment.MiddleLeft
        };
        flpCards = new FlowLayoutPanel
        {
            Bounds        = new Rectangle(20, 48, 1000, 105),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents  = false,
            AutoSize      = false
        };

        lblShortcutsTitle = new Label
        {
            Text      = "⚡ Main Operations & Keyboard Shortcuts",
            Font      = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Helpers.UiHelper.Primary,
            AutoSize  = false,
            Bounds    = new Rectangle(20, 165, 500, 28),
            TextAlign = ContentAlignment.MiddleLeft
        };

        flpShortcuts = new FlowLayoutPanel
        {
            Bounds        = new Rectangle(20, 198, 1100, 340),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents  = true,
            AutoScroll    = true
        };

        panelDashboard.Controls.Add(lblDashTitle);
        panelDashboard.Controls.Add(flpCards);
        panelDashboard.Controls.Add(lblShortcutsTitle);
        panelDashboard.Controls.Add(flpShortcuts);

        panelMainContainer.Controls.Add(panelDashboard);

        // ── Status Strip ──────────────────────────────────────────────────────
        statusStrip = new StatusStrip();
        lblStatus   = new ToolStripStatusLabel("Ready") { Spring = false };
        lblSpring   = new ToolStripStatusLabel { Spring = true };
        lblDateTime = new ToolStripStatusLabel(DateTime.Now.ToString("ddd, dd MMM yyyy HH:mm:ss"));
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblSpring, lblDateTime });

        // ── Form Assembly ─────────────────────────────────────────────────────
        Controls.Add(panelMainContainer);
        Controls.Add(panelHeader);
        Controls.Add(statusStrip);

        Text            = "DataEntryDesk — Business Billing & Accounting";
        Size            = new Size(1000, 650);
        MinimumSize     = new Size(880, 560);
        StartPosition   = FormStartPosition.CenterScreen;
        WindowState     = FormWindowState.Maximized;
        Font            = new Font("Segoe UI", 10);
    }
}
