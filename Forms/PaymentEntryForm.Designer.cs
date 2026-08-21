namespace DataEntryDesk.Forms;

partial class PaymentEntryForm
{
    private System.ComponentModel.IContainer components = null!;

    private Panel          panelHeader   = null!;
    private Label          lblFormTitle  = null!;
    private Panel          panelForm     = null!;
    private Label          lblPartyName  = null!;
    private TextBox        txtPartyName  = null!;
    private Label          lblErrParty   = null!;
    private Label          lblDate       = null!;
    private DateTimePicker dtpDate       = null!;
    private Label          lblPaymentNo  = null!;
    private TextBox        txtPaymentNo  = null!;
    private Label          lblAmount     = null!;
    private TextBox        txtAmount     = null!;
    private Label          lblErrAmount  = null!;
    private Label          lblNote       = null!;
    private TextBox        txtNote       = null!;
    private Label          lblMode       = null!;
    private TextBox        txtMode       = null!;
    private Panel          panelBtns     = null!;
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

        panelHeader = new Panel { Dock = DockStyle.Top, Height = 55 };
        lblFormTitle = new Label { Text = "  Payment Entry", AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        panelHeader.Controls.Add(lblFormTitle);

        panelForm = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 20, 30, 10) };

        int y = 20;
        lblPartyName = ML("Party Name *", 0, y); y += 22;
        txtPartyName = TB(0, y, 340); txtPartyName.PlaceholderText = "Start typing party name...";
        txtPartyName.TextChanged += txtPartyName_TextChanged;
        txtPartyName.KeyDown     += txtPartyName_KeyDown;
        y += 28;
        lblErrParty = EL(0, y); y += 18;

        lblDate = ML("Date *", 0, y); y += 22;
        dtpDate = new DateTimePicker { Location = new Point(0, y), Width = 160, Format = DateTimePickerFormat.Short, Value = DateTime.Today }; y += 32;

        lblPaymentNo = ML("Payment No (Auto)", 0, y); y += 22;
        txtPaymentNo = TB(0, y, 200); txtPaymentNo.ReadOnly = true; txtPaymentNo.BackColor = Color.FromArgb(240, 240, 240); y += 32;

        lblAmount = ML("Amount (₹) *", 0, y); y += 22;
        txtAmount = TB(0, y, 200); txtAmount.KeyPress += Helpers.ValidationHelper.NumericOnly_KeyPress; y += 28;
        lblErrAmount = EL(0, y); y += 18;

        lblNote = ML("Note (Optional)", 0, y); y += 22;
        txtNote = new TextBox { Location = new Point(0, y), Size = new Size(400, 56), Multiline = true, ScrollBars = ScrollBars.Vertical }; y += 64;

        lblMode = ML("Payment Mode", 0, y); y += 22;
        txtMode = TB(0, y, 120); txtMode.Text = "CASH"; txtMode.ReadOnly = true;
        txtMode.BackColor = Color.FromArgb(200, 230, 201); txtMode.ForeColor = Helpers.UiHelper.Success;
        txtMode.Font = new Font("Segoe UI", 11, FontStyle.Bold);

        panelForm.Controls.AddRange(new Control[]
        {
            lblPartyName, txtPartyName, lblErrParty,
            lblDate, dtpDate,
            lblPaymentNo, txtPaymentNo,
            lblAmount, txtAmount, lblErrAmount,
            lblNote, txtNote,
            lblMode, txtMode
        });

        panelBtns = new Panel { Dock = DockStyle.Bottom, Height = 58 };
        btnSave   = new Button { Text = "Save Payment (Ctrl+S)", Location = new Point(20, 12), Size = new Size(180, 36) };
        btnClear  = new Button { Text = "Clear (Ctrl+N)",        Location = new Point(206, 12), Size = new Size(120, 36) };
        btnDelete = new Button { Text = "Delete",                Location = new Point(332, 12), Size = new Size(100, 36), Visible = false };
        btnClose  = new Button { Text = "Close (Esc)",           Location = new Point(438, 12), Size = new Size(110, 36) };

        Helpers.UiHelper.StyleDanger(btnDelete);

        btnSave.Click   += btnSave_Click;
        btnClear.Click  += btnClear_Click;
        btnDelete.Click += btnDelete_Click;
        btnClose.Click  += btnClose_Click;
        panelBtns.Controls.AddRange(new Control[] { btnSave, btnClear, btnDelete, btnClose });

        Controls.Add(panelForm);
        Controls.Add(panelBtns);
        Controls.Add(panelHeader);

        Text = "Payment Entry"; Size = new Size(520, 640); StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10); KeyPreview = true;
    }

    private static Label    ML(string t, int x, int y) => new() { Text = t, AutoSize = true, Location = new Point(x, y), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
    private static TextBox  TB(int x, int y, int w)    => new() { Location = new Point(x, y), Width = w };
    private static Label    EL(int x, int y)            => new() { AutoSize = true, Location = new Point(x, y), ForeColor = Helpers.UiHelper.Danger, Font = new Font("Segoe UI", 8.5f) };
}
