namespace DataEntryDesk.Forms;

partial class BillPrintForm
{
    private System.ComponentModel.IContainer components = null!;

    private Panel        panelHeader  = null!;
    private Label        lblTitle     = null!;
    private Panel        panelContent = null!;
    private Label        lblCompany   = null!;
    private Label        lblCompanyAddr = null!;
    private Label        lblBillNo    = null!;
    private Label        lblDate      = null!;
    private Label        lblParty     = null!;
    private DataGridView dgvItems     = null!;
    private Label        lblTotal     = null!;
    private Panel        panelBtns    = null!;
    private Button       btnPrint     = null!;
    private Button       btnClose     = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        // Header
        panelHeader = new Panel { Dock = DockStyle.Top, Height = 50 };
        lblTitle = new Label { Text = "  Bill Details", AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        panelHeader.Controls.Add(lblTitle);

        // Content
        panelContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

        lblCompany = new Label
        {
            AutoSize = false, Location = new Point(20, 10), Size = new Size(400, 22),
            Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Helpers.UiHelper.Primary
        };
        lblCompanyAddr = new Label
        {
            AutoSize = false, Location = new Point(20, 34), Size = new Size(500, 18),
            Font = new Font("Segoe UI", 9), ForeColor = Color.Gray
        };

        lblBillNo = new Label { AutoSize = false, Location = new Point(20, 62),  Size = new Size(300, 22), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        lblDate   = new Label { AutoSize = false, Location = new Point(20, 86),  Size = new Size(300, 22), Font = new Font("Segoe UI", 10) };
        lblParty  = new Label { AutoSize = false, Location = new Point(20, 110), Size = new Size(600, 22), Font = new Font("Segoe UI", 10) };

        dgvItems = new DataGridView
        {
            Location = new Point(20, 145),
            Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            Size     = new Size(150, 300)
        };

        lblTotal = new Label
        {
            AutoSize = false, Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            Location = new Point(20, 460),
            Size     = new Size(500, 30),
            Font     = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Helpers.UiHelper.Primary
        };

        panelContent.Controls.AddRange(new Control[] { lblCompany, lblCompanyAddr, lblBillNo, lblDate, lblParty, dgvItems, lblTotal });

        // Buttons
        panelBtns = new Panel { Dock = DockStyle.Bottom, Height = 54 };
        btnPrint = new Button { Text = "🖨 Print (Ctrl+P)", Location = new Point(14, 10), Size = new Size(160, 36) };
        btnClose = new Button { Text = "Close (Esc)",      Location = new Point(182, 10), Size = new Size(110, 36) };

        btnPrint.Click += btnPrint_Click;
        btnClose.Click += btnClose_Click;

        panelBtns.Controls.AddRange(new Control[] { btnPrint, btnClose });

        Controls.Add(panelContent);
        Controls.Add(panelBtns);
        Controls.Add(panelHeader);

        Text          = "Bill Details";
        Size          = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Font          = new Font("Segoe UI", 10);
    }
}
