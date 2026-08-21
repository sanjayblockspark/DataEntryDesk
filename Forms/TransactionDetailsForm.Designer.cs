namespace DataEntryDesk.Forms;

partial class TransactionDetailsForm
{
    private System.ComponentModel.IContainer components = null!;

    private Panel  panelHeader  = null!;
    private Label  lblTitle     = null!;
    private Panel  panelContent = null!;
    private Label  lblLoading   = null!;
    private Panel  panelBtns    = null!;
    private Button btnClose     = null!;

    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        panelHeader = new Panel { Dock = DockStyle.Top, Height = 50 };
        lblTitle = new Label { Text = "  Transaction Details", AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        panelHeader.Controls.Add(lblTitle);

        panelContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
        lblLoading = new Label
        {
            Text = "Loading details...", AutoSize = false, Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 14),
            ForeColor = Helpers.UiHelper.TextSecondary
        };
        panelContent.Controls.Add(lblLoading);

        panelBtns = new Panel { Dock = DockStyle.Bottom, Height = 50 };
        btnClose = new Button { Text = "Close (Esc)", Location = new Point(14, 8), Size = new Size(110, 34) };
        btnClose.Click += btnClose_Click;
        panelBtns.Controls.Add(btnClose);

        Controls.Add(panelContent);
        Controls.Add(panelBtns);
        Controls.Add(panelHeader);

        Text = "Transaction Details"; Size = new Size(500, 300); StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
    }
}
