using DataEntryDesk.Helpers;
using DataEntryDesk.Models;

namespace DataEntryDesk.Forms;

/// <summary>
/// Party Bill Entry form — autocomplete party, auto-date, auto bill-no,
/// items DataGridView with Sr.No auto-increment and running total.
/// </summary>
public partial class PartyBillEntryForm : Form
{
    private int    _selectedPartyId      = 0;
    private int    _editingBillId        = 0;
    private bool   _suppressAutocomplete = false;
    private System.Windows.Forms.Timer _autocompleteTimer = null!;
    private ListBox _suggestionBox = null!;

    public PartyBillEntryForm()
    {
        InitializeComponent();
        ApplyStyling();
        SetupAutocomplete();
        ResetForm();
    }

    public void LoadBillForEdit(int billId)
    {
        var bill = ServiceLocator.Bill.GetById(billId);
        if (bill == null) { UiHelper.ShowError("Bill not found."); return; }

        _editingBillId   = bill.BillID;
        _selectedPartyId = bill.PartyID;
        lblFormTitle.Text = $"  Edit Bill — {bill.BillNo}";
        txtBillNo.Text    = bill.BillNo;

        _suppressAutocomplete = true;
        txtPartyName.Text     = bill.PartyName;
        _suppressAutocomplete = false;

        dtpDate.Value     = bill.BillDate;

        dgvItems.Rows.Clear();
        foreach (var d in bill.Details)
        {
            int idx = dgvItems.Rows.Add();
            var r   = dgvItems.Rows[idx];
            r.Cells["SrNo"].Value     = d.SrNo;
            r.Cells["ItemName"].Value = d.ItemName;
            r.Cells["Note"].Value     = d.Note;
            r.Cells["Qty"].Value      = d.Qty.ToString("0.##");
            r.Cells["Price"].Value    = d.Price.ToString("F2");
            r.Cells["Total"].Value    = CurrencyHelper.FormatRupees(d.Total);
        }

        btnSave.Text      = "Update Bill (Ctrl+S)";
        btnDelete.Visible = true;
        RecalcTotal();
    }

    // ─── Styling ──────────────────────────────────────────────────────────────

    private void ApplyStyling()
    {
        BackColor = UiHelper.Background;
        Font      = UiHelper.FormFont;

        panelHeader.BackColor  = UiHelper.Primary;
        panelHeader.ForeColor  = Color.White;
        lblFormTitle.Font      = new Font("Segoe UI", 14, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.White;

        panelTop.BackColor  = UiHelper.CardBackground;
        panelGrid.BackColor = UiHelper.CardBackground;
        panelFooter.BackColor = UiHelper.CardBackground;

        UiHelper.StylePrimary(btnSave);
        UiHelper.StyleSecondary(btnClear);
        UiHelper.StyleSecondary(btnClose);
        UiHelper.StylePrimary(btnAddRow);

        // Grid setup
        SetupItemsGrid();

        lblTotal.Font      = new Font("Segoe UI", 14, FontStyle.Bold);
        lblTotal.ForeColor = UiHelper.Primary;
    }

    private void SetupItemsGrid()
    {
        dgvItems.Columns.Clear();

        var colSrNo = new DataGridViewTextBoxColumn
        {
            Name = "SrNo", HeaderText = "Sr.No", Width = 55, ReadOnly = true,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
        };
        var colName = new DataGridViewTextBoxColumn
        {
            Name = "ItemName", HeaderText = "Item Name", Width = 220, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        };
        var colNote = new DataGridViewTextBoxColumn
        {
            Name = "Note", HeaderText = "Note", Width = 150
        };
        var colQty = new DataGridViewTextBoxColumn
        {
            Name = "Qty", HeaderText = "Qty", Width = 70,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.##" }
        };
        var colPrice = new DataGridViewTextBoxColumn
        {
            Name = "Price", HeaderText = "Price (₹)", Width = 100,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2" }
        };
        var colTotal = new DataGridViewTextBoxColumn
        {
            Name = "Total", HeaderText = "Total (₹)", Width = 110, ReadOnly = true,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2" }
        };

        dgvItems.Columns.AddRange(colSrNo, colName, colNote, colQty, colPrice, colTotal);
        UiHelper.StyleGrid(dgvItems);
        dgvItems.ReadOnly           = false;
        dgvItems.AllowUserToAddRows  = true;
        dgvItems.EditMode           = DataGridViewEditMode.EditOnEnter;
        dgvItems.CellEnter         += dgvItems_CellEnter;
    }

    // ─── AutoComplete Party ───────────────────────────────────────────────────

    private void SetupAutocomplete()
    {
        _autocompleteTimer          = new System.Windows.Forms.Timer { Interval = 300 };
        _autocompleteTimer.Tick    += AutocompleteTimer_Tick;

        _suggestionBox = new ListBox
        {
            Visible    = false,
            IntegralHeight = true,
            DrawMode   = DrawMode.OwnerDrawFixed,
            ItemHeight = 24,
            Font       = UiHelper.FormFont
        };
        _suggestionBox.DrawItem     += SuggestionBox_DrawItem;
        _suggestionBox.Click        += SuggestionBox_Click;
        _suggestionBox.KeyDown      += SuggestionBox_KeyDown;

        // Add to form (position dynamically)
        Controls.Add(_suggestionBox);
        _suggestionBox.BringToFront();
    }

    private void txtPartyName_TextChanged(object sender, EventArgs e)
    {
        if (_suppressAutocomplete) return;
        _selectedPartyId = 0;
        lblPartyIdHidden.Text = "0";
        _autocompleteTimer.Stop();
        _autocompleteTimer.Start();
    }

    private void AutocompleteTimer_Tick(object? sender, EventArgs e)
    {
        _autocompleteTimer.Stop();
        ShowSuggestions(txtPartyName.Text);
    }

    private void ShowSuggestions(string prefix)
    {
        if (string.IsNullOrWhiteSpace(prefix) || prefix.Length < 1)
        {
            HideSuggestions(); return;
        }
        try
        {
            var parties = ServiceLocator.Party.GetForAutoComplete(prefix);
            _suggestionBox.Items.Clear();

            foreach (var p in parties)
                _suggestionBox.Items.Add(p);

            _suggestionBox.Items.Add("+ Add New Party");

            if (_suggestionBox.Items.Count == 0) { HideSuggestions(); return; }

            // Position under txtPartyName
            var loc = panelTop.PointToScreen(new Point(txtPartyName.Left, txtPartyName.Bottom));
            var formLoc = PointToClient(loc);
            _suggestionBox.SetBounds(formLoc.X, formLoc.Y, txtPartyName.Width, Math.Min(_suggestionBox.Items.Count * 24, 180));
            _suggestionBox.Visible = true;
            _suggestionBox.BringToFront();
        }
        catch { HideSuggestions(); }
    }

    private void HideSuggestions()
    {
        _suggestionBox.Visible = false;
        _suggestionBox.Items.Clear();
    }

    private void SuggestionBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;
        bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        e.Graphics.FillRectangle(selected ? new SolidBrush(UiHelper.PrimaryLight) : Brushes.White,
            e.Bounds);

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
            txtPartyName.Text  = party.PartyName;
            _selectedPartyId   = party.PartyID;
            lblPartyIdHidden.Text = party.PartyID.ToString();
            _suppressAutocomplete = false;
            HideSuggestions();
            dtpDate.Focus();
        }
        else if (_suggestionBox.SelectedItem?.ToString()?.StartsWith("+") == true)
        {
            HideSuggestions();
            OpenAddPartyPopup();
        }
    }

    private void OpenAddPartyPopup()
    {
        using var popup = new PartyMasterForm(isPopup: true);
        // Pre-fill the party name typed
        if (!string.IsNullOrWhiteSpace(txtPartyName.Text))
        {
            // Accessing controls of the popup is cleaner via a public method
            popup.PreFillPartyName(txtPartyName.Text.Trim());
        }
        if (popup.ShowDialog() == DialogResult.OK && popup.NewPartyId > 0)
        {
            var newParty = ServiceLocator.Party.GetById(popup.NewPartyId);
            if (newParty != null)
            {
                _suppressAutocomplete = true;
                txtPartyName.Text     = newParty.PartyName;
                _selectedPartyId      = newParty.PartyID;
                lblPartyIdHidden.Text = newParty.PartyID.ToString();
                _suppressAutocomplete = false;
            }
        }
    }

    private void txtPartyName_KeyDown(object sender, KeyEventArgs e)
    {
        if (_suggestionBox.Visible)
        {
            if (e.KeyCode == Keys.Down)
            {
                _suggestionBox.Focus();
                if (_suggestionBox.Items.Count > 0)
                    _suggestionBox.SelectedIndex = 0;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape) { HideSuggestions(); e.Handled = true; }
        }
        else if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            dtpDate.Focus();
        }
    }

    private void MainForm_Click(object sender, EventArgs e) => HideSuggestions();

    // ─── Grid Logic ───────────────────────────────────────────────────────────

    private void dgvItems_CellEnter(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.ColumnIndex == dgvItems.Columns["SrNo"]!.Index || e.ColumnIndex == dgvItems.Columns["Total"]!.Index)
        {
            BeginInvoke(new Action(() =>
            {
                if (dgvItems.CurrentRow != null && dgvItems.Columns["ItemName"] != null)
                {
                    if (e.ColumnIndex == dgvItems.Columns["SrNo"]!.Index)
                        dgvItems.CurrentCell = dgvItems.CurrentRow.Cells["ItemName"];
                    else if (e.ColumnIndex == dgvItems.Columns["Total"]!.Index)
                    {
                        int nextRow = dgvItems.CurrentRow.Index + 1;
                        if (nextRow < dgvItems.Rows.Count)
                            dgvItems.CurrentCell = dgvItems.Rows[nextRow].Cells["ItemName"];
                    }
                }
            }));
        }
    }

    private void dgvItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        RenumberRows();
        RecalcTotal();
    }

    private void dgvItems_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete && dgvItems.CurrentRow != null &&
            !dgvItems.CurrentRow.IsNewRow)
        {
            dgvItems.Rows.Remove(dgvItems.CurrentRow);
            RenumberRows();
            RecalcTotal();
        }
    }

    private void dgvItems_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
    {
        if (dgvItems.Rows[e.RowIndex].IsNewRow) return;
        if (e.ColumnIndex == dgvItems.Columns["Price"]!.Index)
        {
            string? val = e.FormattedValue?.ToString();
            if (!string.IsNullOrWhiteSpace(val) &&
                (!decimal.TryParse(val.Replace(",", ""), out decimal d) || d < 0))
            {
                UiHelper.ShowError("Price must be a valid positive number.");
                e.Cancel = true;
            }
        }
    }

    private void RenumberRows()
    {
        int srNo = 1;
        foreach (DataGridViewRow row in dgvItems.Rows)
        {
            if (!row.IsNewRow)
                row.Cells["SrNo"].Value = srNo++;
        }
    }

    private void RecalcTotal()
    {
        decimal grandTotal = 0m;
        foreach (DataGridViewRow row in dgvItems.Rows)
        {
            if (row.IsNewRow) continue;

            string? qtyStr   = row.Cells["Qty"].Value?.ToString();
            string? priceStr = row.Cells["Price"].Value?.ToString();

            decimal qty = 1m;
            if (!string.IsNullOrWhiteSpace(qtyStr) && decimal.TryParse(qtyStr.Replace(",", ""), out decimal q) && q > 0)
                qty = q;
            else
                row.Cells["Qty"].Value = "1";

            decimal price = 0m;
            if (!string.IsNullOrWhiteSpace(priceStr) && decimal.TryParse(priceStr.Replace(",", ""), out decimal p))
                price = p;

            decimal lineTotal = qty * price;
            row.Cells["Total"].Value = CurrencyHelper.FormatRupees(lineTotal);
            grandTotal += lineTotal;
        }
        lblTotal.Text = "Total:  " + CurrencyHelper.FormatRupees(grandTotal);
    }

    private void btnAddRow_Click(object sender, EventArgs e)
    {
        int newIdx = dgvItems.Rows.Add();
        dgvItems.Rows[newIdx].Cells["SrNo"].Value = dgvItems.Rows.Count;
        dgvItems.Rows[newIdx].Cells["Qty"].Value  = "1";
        dgvItems.CurrentCell = dgvItems.Rows[newIdx].Cells["ItemName"];
        dgvItems.BeginEdit(true);
    }

    // ─── Save ─────────────────────────────────────────────────────────────────

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (!ValidateForm()) return;
        try
        {
            var bill = BuildBill();

            if (_editingBillId > 0)
            {
                bill.BillID = _editingBillId;
                bill.BillNo = txtBillNo.Text;
                var (okUpdate, errUpdate) = ServiceLocator.Bill.UpdateBill(bill);
                if (!okUpdate) { UiHelper.ShowError(errUpdate); return; }
                UiHelper.ShowSuccess($"Bill '{bill.BillNo}' updated successfully!");
                Close();
                return;
            }

            var (ok, err, savedBill) = ServiceLocator.Bill.SaveBill(bill);
            if (!ok) { UiHelper.ShowError(err); return; }

            string msg = $"Bill saved successfully!\n\nBill No: {savedBill!.BillNo}\nParty: {txtPartyName.Text}\nTotal: {CurrencyHelper.FormatRupees(savedBill.TotalAmount)}";

            var dlgResult = MessageBox.Show(msg + "\n\nWhat would you like to do next?",
                "Bill Saved",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1,
                0,
                false);

            // Yes = Print, No = New Bill, Cancel = Stay
            if (dlgResult == DialogResult.Yes)
            {
                var billFull = ServiceLocator.Bill.GetById(savedBill.BillID);
                if (billFull != null)
                {
                    using var printForm = new BillPrintForm(billFull);
                    printForm.ShowDialog();
                }
                ResetForm();
            }
            else if (dlgResult == DialogResult.No)
            {
                ResetForm();
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "Bill save failed");
            UiHelper.ShowError("Failed to save bill. Please try again.");
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (_editingBillId <= 0) return;
        if (UiHelper.Confirm($"Are you sure you want to delete Bill '{txtBillNo.Text}'?", "Delete Bill"))
        {
            var (ok, err) = ServiceLocator.Bill.DeleteBill(_editingBillId);
            if (!ok) { UiHelper.ShowError(err); return; }
            UiHelper.ShowSuccess("Bill deleted successfully.");
            Close();
        }
    }

    private Bill BuildBill()
    {
        var bill = new Bill
        {
            PartyID  = _selectedPartyId,
            BillDate = dtpDate.Value.Date
        };

        foreach (DataGridViewRow row in dgvItems.Rows)
        {
            if (row.IsNewRow) continue;
            string? name  = row.Cells["ItemName"].Value?.ToString();
            string? note  = row.Cells["Note"].Value?.ToString()  ?? "";
            string? qty   = row.Cells["Qty"].Value?.ToString();
            string? price = row.Cells["Price"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(name)) continue;

            decimal q = 1m;
            if (!string.IsNullOrWhiteSpace(qty) && decimal.TryParse(qty.Replace(",", ""), out decimal parsedQ) && parsedQ > 0)
                q = parsedQ;

            decimal.TryParse(price?.Replace(",", ""), out decimal p);
            bill.Details.Add(new BillDetail { ItemName = name, Note = note ?? "", Qty = q, Price = p });
        }
        return bill;
    }

    private bool ValidateForm()
    {
        string typedPartyName = txtPartyName.Text.Trim();
        if (string.IsNullOrWhiteSpace(typedPartyName))
        {
            UiHelper.ShowError("Please enter or select a party.");
            txtPartyName.Focus();
            return false;
        }

        // Auto-create party if not already selected or found
        if (_selectedPartyId <= 0)
        {
            var matches = ServiceLocator.Party.Search(typedPartyName, null);
            var existing = matches.FirstOrDefault(p => string.Equals(p.PartyName, typedPartyName, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                _selectedPartyId = existing.PartyID;
                lblPartyIdHidden.Text = existing.PartyID.ToString();
            }
            else
            {
                var newParty = new Party
                {
                    PartyName = typedPartyName,
                    IsActive  = true,
                    OpeningBalance = 0m
                };
                var (ok, err, newId) = ServiceLocator.Party.Save(newParty);
                if (ok && newId > 0)
                {
                    _selectedPartyId = newId;
                    lblPartyIdHidden.Text = newId.ToString();
                }
                else
                {
                    UiHelper.ShowError($"Could not create party '{typedPartyName}': {err}");
                    txtPartyName.Focus();
                    return false;
                }
            }
        }

        bool hasRows = false;
        foreach (DataGridViewRow row in dgvItems.Rows)
        {
            if (row.IsNewRow) continue;
            hasRows = true;
            string? name = row.Cells["ItemName"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(name))
            {
                UiHelper.ShowError("Item name is required in all rows.");
                return false;
            }
            string? price = row.Cells["Price"].Value?.ToString();
            if (!decimal.TryParse(price?.Replace(",", ""), out decimal p) || p <= 0)
            {
                UiHelper.ShowError("Price must be greater than zero in all rows.");
                return false;
            }
        }
        if (!hasRows)
        {
            UiHelper.ShowError("Please add at least one item.");
            return false;
        }
        return true;
    }

    private void ResetForm()
    {
        _editingBillId    = 0;
        _selectedPartyId  = 0;
        lblFormTitle.Text = "  Party Bill Entry";
        btnSave.Text      = "Save Bill (Ctrl+S)";
        btnDelete.Visible = false;

        _suppressAutocomplete = true;
        txtPartyName.Text = "";
        _suppressAutocomplete = false;
        lblPartyIdHidden.Text = "0";
        dtpDate.Value         = DateTime.Today;
        txtBillNo.Text        = ServiceLocator.Bill.PeekNextBillNo();
        dgvItems.Rows.Clear();
        lblTotal.Text         = "Total:  ₹0.00";
        HideSuggestions();
        txtPartyName.Focus();
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        if (UiHelper.Confirm("Clear the current form?"))
            ResetForm();
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.S: btnSave_Click(this, EventArgs.Empty); return true;
            case Keys.Escape:           Close(); return true;
            case Keys.Control | Keys.N: ResetForm(); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnDeactivate(EventArgs e) { HideSuggestions(); base.OnDeactivate(e); }
}
