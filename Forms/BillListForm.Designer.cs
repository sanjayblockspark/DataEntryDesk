namespace DataEntryDesk.Forms;

partial class BillListForm
{
    private System.ComponentModel.IContainer components = null!;

    private Panel         panelHeader  = null!;
    private Label         lblTitle     = null!;
    private Panel         panelFilters = null!;
    private TextBox       txtPartySearch = null!;
    private TextBox       txtBillNo    = null!;
    private CheckBox      chkFrom      = null!;
    private DateTimePicker dtpFrom     = null!;
    private CheckBox      chkTo        = null!;
    private DateTimePicker dtpTo       = null!;
    private Button        btnSearch    = null!;
    private Button        btnClear     = null!;
    private Panel         panelContent = null!;
    private DataGridView  dgvBills     = null!;
    private Label         lblCount     = null!;
    private Panel         panelBtns   = null!;
    private Button        btnPrint    = null!;
    private Button        btnEdit     = null!;
    private Button        btnDelete   = null!;
    private Button        btnClose    = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        panelHeader = new Panel { Dock = DockStyle.Top, Height = 50 };
        lblTitle = new Label { Text = "  Bill List", AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        panelHeader.Controls.Add(lblTitle);

        // Filters
        panelFilters = new Panel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(10, 6, 10, 6) };
        txtPartySearch = new TextBox { PlaceholderText = "Search party...", Location = new Point(10, 10), Width = 180 };
        txtBillNo      = new TextBox { PlaceholderText = "Bill No...",      Location = new Point(198, 10), Width = 140 };
        chkFrom = new CheckBox { Text = "From:", Location = new Point(350, 12), AutoSize = true };
        dtpFrom = new DateTimePicker { Location = new Point(406, 8), Width = 120, Format = DateTimePickerFormat.Short, Enabled = false };
        chkTo   = new CheckBox { Text = "To:", Location = new Point(536, 12), AutoSize = true };
        dtpTo   = new DateTimePicker { Location = new Point(572, 8), Width = 120, Format = DateTimePickerFormat.Short, Value = DateTime.Today, Enabled = false };
        btnSearch = new Button { Text = "Search (F5)", Location = new Point(702, 8), Size = new Size(100, 30) };
        btnClear  = new Button { Text = "Clear",       Location = new Point(808, 8), Size = new Size(70,  30) };

        chkFrom.CheckedChanged += (_, _) => dtpFrom.Enabled = chkFrom.Checked;
        chkTo.CheckedChanged   += (_, _) => dtpTo.Enabled   = chkTo.Checked;
        btnSearch.Click += btnSearch_Click;
        btnClear.Click  += btnClear_Click;

        panelFilters.Controls.AddRange(new Control[] { txtPartySearch, txtBillNo, chkFrom, dtpFrom, chkTo, dtpTo, btnSearch, btnClear });

        // Content
        panelContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 4, 10, 0) };
        dgvBills = new DataGridView { Dock = DockStyle.Fill };
        dgvBills.DoubleClick += dgvBills_DoubleClick;
        lblCount = new Label { Dock = DockStyle.Bottom, Height = 22, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.Gray };
        panelContent.Controls.Add(dgvBills);
        panelContent.Controls.Add(lblCount);

        // Buttons
        panelBtns = new Panel { Dock = DockStyle.Bottom, Height = 54 };
        btnPrint  = new Button { Text = "🖨 Print",    Location = new Point(14, 10), Size = new Size(100, 36) };
        btnEdit   = new Button { Text = "✏ Edit",      Location = new Point(122, 10), Size = new Size(100, 36) };
        btnDelete = new Button { Text = "🗑 Delete",    Location = new Point(230, 10), Size = new Size(100, 36) };
        btnClose  = new Button { Text = "Close (Esc)", Location = new Point(338, 10), Size = new Size(110, 36) };

        Helpers.UiHelper.StyleDanger(btnDelete);

        btnPrint.Click  += btnPrint_Click;
        btnEdit.Click   += btnEdit_Click;
        btnDelete.Click += btnDelete_Click;
        btnClose.Click  += btnClose_Click;
        panelBtns.Controls.AddRange(new Control[] { btnPrint, btnEdit, btnDelete, btnClose });

        Controls.Add(panelContent);
        Controls.Add(panelBtns);
        Controls.Add(panelFilters);
        Controls.Add(panelHeader);

        Text = "Bill List"; Size = new Size(960, 600); StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
    }
}
