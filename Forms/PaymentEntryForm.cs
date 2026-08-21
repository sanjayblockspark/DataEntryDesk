using DataEntryDesk.Helpers;
using DataEntryDesk.Models;

namespace DataEntryDesk.Forms;

/// <summary>
/// Payment Entry — autocomplete party, auto date, auto payment number, CASH mode only.
/// </summary>
public partial class PaymentEntryForm : Form
{
    private int  _selectedPartyId      = 0;
    private int  _editingPaymentId     = 0;
    private bool _suppressAutocomplete = false;
    private System.Windows.Forms.Timer _autocompleteTimer = null!;
    private ListBox _suggestionBox = null!;

    public PaymentEntryForm()
    {
        InitializeComponent();
        ApplyStyling();
        SetupAutocomplete();
        ResetForm();
    }

    public void LoadPaymentForEdit(int paymentId)
    {
        var pay = ServiceLocator.Payment.GetById(paymentId);
        if (pay == null) { UiHelper.ShowError("Payment not found."); return; }

        _editingPaymentId = pay.PaymentID;
        _selectedPartyId  = pay.PartyID;
        lblFormTitle.Text = $"  Edit Payment — {pay.PaymentNo}";
        txtPaymentNo.Text = pay.PaymentNo;

        _suppressAutocomplete = true;
        txtPartyName.Text     = pay.PartyName;
        _suppressAutocomplete = false;

        dtpDate.Value     = pay.PaymentDate;
        txtAmount.Text    = pay.Amount.ToString("F2");
        txtNote.Text      = pay.Note;

        btnSave.Text      = "Update Payment (Ctrl+S)";
        btnDelete.Visible = true;
    }

    private void ApplyStyling()
    {
        BackColor = UiHelper.Background;
        panelHeader.BackColor  = UiHelper.Primary;
        lblFormTitle.Font      = new Font("Segoe UI", 14, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.White;
        panelForm.BackColor    = UiHelper.CardBackground;
        panelBtns.BackColor    = UiHelper.CardBackground;

        UiHelper.StylePrimary(btnSave);
        UiHelper.StyleSecondary(btnClear);
        UiHelper.StyleSecondary(btnClose);

        // Error labels
        foreach (var lbl in new[] { lblErrParty, lblErrAmount })
        {
            lbl.Font = new Font("Segoe UI", 8.5f);
            lbl.ForeColor = UiHelper.Danger;
            lbl.Visible = false;
        }
    }

    // ─── AutoComplete ─────────────────────────────────────────────────────────
    // Same pattern as PartyBillEntryForm

    private void SetupAutocomplete()
    {
        _autocompleteTimer        = new System.Windows.Forms.Timer { Interval = 300 };
        _autocompleteTimer.Tick  += AutocompleteTimer_Tick;

        _suggestionBox = new ListBox
        {
            Visible    = false,
            DrawMode   = DrawMode.OwnerDrawFixed,
            ItemHeight = 24,
            Font       = UiHelper.FormFont
        };
        _suggestionBox.DrawItem += SuggestionBox_DrawItem;
        _suggestionBox.Click    += SuggestionBox_Click;
        _suggestionBox.KeyDown  += SuggestionBox_KeyDown;
        Controls.Add(_suggestionBox);
        _suggestionBox.BringToFront();
    }

    private void txtPartyName_TextChanged(object sender, EventArgs e)
    {
        if (_suppressAutocomplete) return;
        _selectedPartyId = 0;
        _autocompleteTimer.Stop(); _autocompleteTimer.Start();
    }

    private void AutocompleteTimer_Tick(object? sender, EventArgs e)
    {
        _autocompleteTimer.Stop();
        ShowSuggestions(txtPartyName.Text);
    }

    private void ShowSuggestions(string prefix)
    {
        if (string.IsNullOrWhiteSpace(prefix)) { HideSuggestions(); return; }
        try
        {
            var parties = ServiceLocator.Party.GetForAutoComplete(prefix);
            _suggestionBox.Items.Clear();
            foreach (var p in parties) _suggestionBox.Items.Add(p);
            _suggestionBox.Items.Add("+ Add New Party");
            if (_suggestionBox.Items.Count == 0) { HideSuggestions(); return; }
            var loc = panelForm.PointToScreen(new Point(txtPartyName.Left, txtPartyName.Bottom));
            var formLoc = PointToClient(loc);
            _suggestionBox.SetBounds(formLoc.X, formLoc.Y, txtPartyName.Width, Math.Min(_suggestionBox.Items.Count * 24, 180));
            _suggestionBox.Visible = true; _suggestionBox.BringToFront();
        }
        catch { HideSuggestions(); }
    }

    private void HideSuggestions()
    {
        _suggestionBox.Visible = false; _suggestionBox.Items.Clear();
    }

    private void SuggestionBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;
        bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        e.Graphics.FillRectangle(selected ? new SolidBrush(UiHelper.PrimaryLight) : Brushes.White, e.Bounds);
        var item = _suggestionBox.Items[e.Index];
        string text = item is Party p ? p.PartyName : item?.ToString() ?? "";
        bool isAdd  = text.StartsWith("+");
        using var brush = new SolidBrush(selected ? Color.White : (isAdd ? UiHelper.Success : UiHelper.TextPrimary));
        e.Graphics.DrawString(text, UiHelper.FormFont, brush, e.Bounds.X + 6, e.Bounds.Y + 4);
    }

    private void SuggestionBox_Click(object? sender, EventArgs e) => SelectSuggestion();

    private void SuggestionBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter) { SelectSuggestion(); e.Handled = true; }
        if (e.KeyCode == Keys.Escape) { HideSuggestions(); txtPartyName.Focus(); e.Handled = true; }
    }

    private void SelectSuggestion()
    {
        if (_suggestionBox.SelectedItem == null) return;
        if (_suggestionBox.SelectedItem is Party party)
        {
            _suppressAutocomplete = true;
            txtPartyName.Text     = party.PartyName;
            _selectedPartyId      = party.PartyID;
            _suppressAutocomplete = false;
            HideSuggestions(); dtpDate.Focus();
        }
        else if (_suggestionBox.SelectedItem?.ToString()?.StartsWith("+") == true)
        {
            HideSuggestions();
            using var popup = new PartyMasterForm(isPopup: true);
            if (!string.IsNullOrWhiteSpace(txtPartyName.Text))
                popup.PreFillPartyName(txtPartyName.Text.Trim());
            if (popup.ShowDialog() == DialogResult.OK && popup.NewPartyId > 0)
            {
                var p = ServiceLocator.Party.GetById(popup.NewPartyId);
                if (p != null)
                {
                    _suppressAutocomplete = true;
                    txtPartyName.Text = p.PartyName;
                    _selectedPartyId  = p.PartyID;
                    _suppressAutocomplete = false;
                }
            }
        }
    }

    private void txtPartyName_KeyDown(object sender, KeyEventArgs e)
    {
        if (_suggestionBox.Visible && e.KeyCode == Keys.Down)
        { _suggestionBox.Focus(); if (_suggestionBox.Items.Count > 0) _suggestionBox.SelectedIndex = 0; e.Handled = true; }
        else if (e.KeyCode == Keys.Escape) HideSuggestions();
        else if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; dtpDate.Focus(); }
    }

    // ─── Save ─────────────────────────────────────────────────────────────────

    private void btnSave_Click(object sender, EventArgs e)
    {
        ValidationHelper.ClearErrors(new[] { lblErrParty, lblErrAmount });
        bool valid = true;
        if (_selectedPartyId <= 0)
        {
            ValidationHelper.ShowError(lblErrParty, "Please select a valid party."); valid = false;
        }
        if (!ValidationHelper.IsPositiveAmount(txtAmount.Text, out decimal amount))
        {
            ValidationHelper.ShowError(lblErrAmount, "Amount must be greater than zero."); valid = false;
        }
        if (!valid) return;

        try
        {
            var payment = new Payment
            {
                PartyID     = _selectedPartyId,
                PaymentDate = dtpDate.Value.Date,
                Amount      = amount,
                Note        = txtNote.Text.Trim(),
                PaymentMode = "CASH"
            };

            if (_editingPaymentId > 0)
            {
                payment.PaymentID = _editingPaymentId;
                payment.PaymentNo = txtPaymentNo.Text;
                var (okUpdate, errUpdate) = ServiceLocator.Payment.UpdatePayment(payment);
                if (!okUpdate) { UiHelper.ShowError(errUpdate); return; }
                UiHelper.ShowSuccess($"Payment '{payment.PaymentNo}' updated successfully!");
                Close();
                return;
            }

            var (ok, err, savedPayment) = ServiceLocator.Payment.SavePayment(payment);
            if (!ok) { UiHelper.ShowError(err); return; }

            var result = MessageBox.Show(
                $"Payment saved!\n\nPayment No: {savedPayment!.PaymentNo}\nParty: {txtPartyName.Text}\nAmount: {CurrencyHelper.FormatRupees(savedPayment.Amount)}\n\nPrint?",
                "Payment Saved", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                using var printForm = new PaymentPrintForm(savedPayment);
                printForm.ShowDialog();
                ResetForm();
            }
            else if (result == DialogResult.No) ResetForm();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "Save payment failed");
            UiHelper.ShowError("Failed to save payment. Please try again.");
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (_editingPaymentId <= 0) return;
        if (UiHelper.Confirm($"Are you sure you want to delete Payment '{txtPaymentNo.Text}'?", "Delete Payment"))
        {
            var (ok, err) = ServiceLocator.Payment.DeletePayment(_editingPaymentId);
            if (!ok) { UiHelper.ShowError(err); return; }
            UiHelper.ShowSuccess("Payment deleted successfully.");
            Close();
        }
    }

    private void ResetForm()
    {
        _editingPaymentId = 0;
        _selectedPartyId  = 0;
        lblFormTitle.Text = "  Payment Entry";
        btnSave.Text      = "Save Payment (Ctrl+S)";
        btnDelete.Visible = false;

        _suppressAutocomplete = true;
        txtPartyName.Text = "";
        _suppressAutocomplete = false;
        dtpDate.Value    = DateTime.Today;
        txtPaymentNo.Text = ServiceLocator.Payment.PeekNextPaymentNo();
        txtAmount.Text    = "";
        txtNote.Text      = "";
        HideSuggestions();
        txtPartyName.Focus();
    }

    private void btnClear_Click(object sender, EventArgs e) { if (UiHelper.Confirm("Clear form?")) ResetForm(); }
    private void btnClose_Click(object sender, EventArgs e) => Close();

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.S: btnSave_Click(this, EventArgs.Empty); return true;
            case Keys.Control | Keys.N: ResetForm(); return true;
            case Keys.Escape:           Close(); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnDeactivate(EventArgs e) { HideSuggestions(); base.OnDeactivate(e); }
}
