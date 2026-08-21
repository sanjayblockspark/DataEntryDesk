namespace DataEntryDesk.Forms;

partial class PaymentPrintForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel  panelHeader   = null!;
    private Label  lblTitle      = null!;
    private Panel  panelContent  = null!;
    private Label  lblCompany    = null!;
    private Label  lblCompanyAddr = null!;
    private Label  lblPaymentNo  = null!;
    private Label  lblDate       = null!;
    private Label  lblParty      = null!;
    private Label  lblMode       = null!;
    private Label  lblAmount     = null!;
    private Label  lblNote       = null!;
    private Panel  panelBtns     = null!;
    private Button btnPrint      = null!;
    private Button btnClose      = null!;

    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        panelHeader = new Panel { Dock = DockStyle.Top, Height = 50 };
        lblTitle = new Label { Text = "  Payment Receipt", AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        panelHeader.Controls.Add(lblTitle);

        panelContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 20, 30, 10) };
        int y = 20;
        lblCompany     = IL(0, y, 400, 26, new Font("Segoe UI", 13, FontStyle.Bold), Helpers.UiHelper.Primary); y += 30;
        lblCompanyAddr = IL(0, y, 500, 18, new Font("Segoe UI", 9),  Color.Gray); y += 28;

        var sep = new Label { AutoSize=false, Location=new Point(0,y), Width=500, Height=2, BorderStyle=BorderStyle.Fixed3D }; y += 12;

        lblPaymentNo = IL(0, y, 500, 24, new Font("Segoe UI", 11, FontStyle.Bold), Helpers.UiHelper.TextPrimary); y += 28;
        lblDate      = IL(0, y, 400, 22, new Font("Segoe UI", 10), Helpers.UiHelper.TextPrimary); y += 26;
        lblParty     = IL(0, y, 500, 22, new Font("Segoe UI", 10), Helpers.UiHelper.TextPrimary); y += 26;
        lblMode      = IL(0, y, 300, 22, new Font("Segoe UI", 10), Helpers.UiHelper.Success); y += 26;
        lblAmount    = IL(0, y, 400, 28, new Font("Segoe UI", 14, FontStyle.Bold), Helpers.UiHelper.Primary); y += 34;
        lblNote      = IL(0, y, 500, 22, new Font("Segoe UI", 10), Helpers.UiHelper.TextSecondary);

        panelContent.Controls.AddRange(new Control[] { lblCompany, lblCompanyAddr, sep, lblPaymentNo, lblDate, lblParty, lblMode, lblAmount, lblNote });

        panelBtns = new Panel { Dock = DockStyle.Bottom, Height = 54 };
        btnPrint = new Button { Text = "🖨 Print (Ctrl+P)", Location = new Point(30, 12), Size = new Size(160, 36) };
        btnClose = new Button { Text = "Close (Esc)",      Location = new Point(198, 12), Size = new Size(110, 36) };
        btnPrint.Click += btnPrint_Click; btnClose.Click += btnClose_Click;
        panelBtns.Controls.AddRange(new Control[] { btnPrint, btnClose });

        Controls.Add(panelContent); Controls.Add(panelBtns); Controls.Add(panelHeader);
        Text = "Payment Receipt"; Size = new Size(620, 500); StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
    }

    private static Label IL(int x, int y, int w, int h, Font f, Color c) =>
        new() { AutoSize=false, Location=new Point(x,y), Size=new Size(w,h), Font=f, ForeColor=c };
}
