namespace DataEntryDesk.Forms;

partial class PartyBillEntryForm
{
    private System.ComponentModel.IContainer components = null!;

    private Panel          panelHeader   = null!;
    private Label          lblFormTitle  = null!;
    private Panel          panelTop      = null!;
    private Label          lblPartyName  = null!;
    private TextBox        txtPartyName  = null!;
    private Label          lblPartyIdHidden = null!;   // Hidden label stores selected PartyID
    private Label          lblDate       = null!;
    private DateTimePicker dtpDate       = null!;
    private Label          lblBillNo     = null!;
    private TextBox        txtBillNo     = null!;
    private Panel          panelGrid     = null!;
    private DataGridView   dgvItems      = null!;
    private Button         btnAddRow     = null!;
    private Panel          panelFooter   = null!;
    private Label          lblTotal      = null!;
    private Button         btnSave       = null!;
    private Button         btnClear      = null!;
    private Button         btnDelete     = null!;
    private Button         btnClose      = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        // ── Header ────────────────────────────────────────────────────────────
        panelHeader = new Panel { Dock = DockStyle.Top, Height = 55 };
        lblFormTitle = new Label
        {
            Text      = "  Party Bill Entry",
            AutoSize  = false,
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        panelHeader.Controls.Add(lblFormTitle);

        // ── Top Panel ─────────────────────────────────────────────────────────
        panelTop = new Panel { Dock = DockStyle.Top, Height = 75, Padding = new Padding(14, 10, 14, 8) };

        lblPartyName = MakeLabel("Party Name *", 14, 12);
        txtPartyName = new TextBox
        {
            PlaceholderText = "Start typing party name...",
            Location  = new Point(110, 10),
            Width     = 260,
            Height    = 26
        };
        txtPartyName.TextChanged += txtPartyName_TextChanged;
        txtPartyName.KeyDown     += txtPartyName_KeyDown;

        // Hidden label to store partyID (not visible)
        lblPartyIdHidden = new Label { Visible = false, Location = new Point(0, 0), Text = "0" };

        lblDate = MakeLabel("Date *", 396, 12);
        dtpDate = new DateTimePicker
        {
            Format   = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Location = new Point(448, 8),
            Width    = 140,
            Value    = DateTime.Today
        };

        lblBillNo = MakeLabel("Bill No", 614, 12);
        txtBillNo = new TextBox { Location = new Point(670, 8), Width = 160, ReadOnly = true, BackColor = Color.FromArgb(240,240,240) };

        // Second row – shortcut tip
        var lblTip = new Label
        {
            Text      = "  Ctrl+S = Save  |  Ctrl+N = New  |  Esc = Close  |  Del = Delete Row",
            AutoSize  = false,
            Location  = new Point(14, 42),
            Size      = new Size(820, 20),
            ForeColor = Color.Gray,
            Font      = new Font("Segoe UI", 8)
        };

        panelTop.Controls.AddRange(new Control[] { lblPartyName, txtPartyName, lblPartyIdHidden,
            lblDate, dtpDate, lblBillNo, txtBillNo, lblTip });

        // ── Grid Panel ────────────────────────────────────────────────────────
        panelGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 8, 14, 0) };
        dgvItems  = new DataGridView { Dock = DockStyle.Fill };
        dgvItems.CellEndEdit     += dgvItems_CellEndEdit;
        dgvItems.KeyDown         += dgvItems_KeyDown;
        dgvItems.CellValidating  += dgvItems_CellValidating;

        btnAddRow = new Button
        {
            Text     = "+ Add Row",
            Dock     = DockStyle.Bottom,
            Height   = 30,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderColor = Helpers.UiHelper.BorderColor }
        };
        btnAddRow.Click += btnAddRow_Click;

        panelGrid.Controls.Add(dgvItems);
        panelGrid.Controls.Add(btnAddRow);

        // ── Footer ────────────────────────────────────────────────────────────
        panelFooter = new Panel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(14, 8, 14, 8) };

        lblTotal = new Label
        {
            Text      = "Total:  ₹0.00",
            AutoSize  = false,
            Location  = new Point(14, 14),
            Size      = new Size(200, 32),
            TextAlign = ContentAlignment.MiddleLeft
        };

        btnSave   = new Button { Text = "Save Bill (Ctrl+S)", Location = new Point(340, 10), Size = new Size(160, 36) };
        btnClear  = new Button { Text = "Clear (Ctrl+N)",     Location = new Point(508, 10), Size = new Size(130, 36) };
        btnDelete = new Button { Text = "Delete Bill",        Location = new Point(646, 10), Size = new Size(110, 36), Visible = false };
        btnClose  = new Button { Text = "Close (Esc)",        Location = new Point(764, 10), Size = new Size(110, 36) };

        Helpers.UiHelper.StyleDanger(btnDelete);

        btnSave.Click   += btnSave_Click;
        btnClear.Click  += btnClear_Click;
        btnDelete.Click += btnDelete_Click;
        btnClose.Click  += btnClose_Click;

        panelFooter.Controls.AddRange(new Control[] { lblTotal, btnSave, btnClear, btnDelete, btnClose });

        // ── Form ──────────────────────────────────────────────────────────────
        Controls.Add(panelGrid);
        Controls.Add(panelFooter);
        Controls.Add(panelTop);
        Controls.Add(panelHeader);

        Text          = "Party Bill Entry";
        Size          = new Size(920, 640);
        MinimumSize   = new Size(860, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Font          = new Font("Segoe UI", 10);
        KeyPreview    = true;
    }

    private static Label MakeLabel(string text, int x, int y) =>
        new() { Text = text, AutoSize = true, Location = new Point(x, y + 5), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
}
