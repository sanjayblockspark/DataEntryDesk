using DataEntryDesk.Helpers;
using DataEntryDesk.Models;

namespace DataEntryDesk.Forms;

/// <summary>
/// Party Master — Create, Read, Update, Deactivate parties.
/// Can be opened as a standalone form or as a popup from transaction screens.
/// </summary>
public partial class PartyMasterForm : Form
{
    private int _selectedPartyId = 0;
    public  int NewPartyId       { get; private set; } = 0;  // Set when opened as popup

    private readonly bool _isPopup;

    public PartyMasterForm(bool isPopup = false)
    {
        _isPopup = isPopup;
        InitializeComponent();
        ApplyStyling();
        LoadParties();
    }

    // ─── Styling ──────────────────────────────────────────────────────────────

    private void ApplyStyling()
    {
        BackColor = UiHelper.Background;
        Font      = UiHelper.FormFont;

        panelLeft.BackColor  = UiHelper.CardBackground;
        panelRight.BackColor = UiHelper.Background;

        lblTitle.Font      = UiHelper.TitleFont;
        lblTitle.ForeColor = UiHelper.Primary;

        UiHelper.StylePrimary(btnSave);
        UiHelper.StylePrimary(btnUpdate);
        UiHelper.StyleWarning(btnDeactivate);
        UiHelper.StyleSecondary(btnNew);
        UiHelper.StyleSecondary(btnClear);
        UiHelper.StyleSecondary(btnClose);
        UiHelper.StylePrimary(btnSearch);
        UiHelper.StyleSecondary(btnClearSearch);
        UiHelper.StyleGrid(dgvParties);

        // Column setup
        dgvParties.Columns.Clear();
        dgvParties.Columns.Add(new DataGridViewTextBoxColumn { Name="PartyID",  HeaderText="ID",       Width=40,  Visible=false });
        dgvParties.Columns.Add(new DataGridViewTextBoxColumn { Name="PartyName",HeaderText="Party Name",Width=200, AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill });
        dgvParties.Columns.Add(new DataGridViewTextBoxColumn { Name="Mobile",   HeaderText="Mobile",   Width=110 });
        dgvParties.Columns.Add(new DataGridViewTextBoxColumn { Name="Balance",  HeaderText="Opening Bal.",Width=110 });
        dgvParties.Columns.Add(new DataGridViewTextBoxColumn { Name="Active",   HeaderText="Active",   Width=55 });

        // Error labels
        foreach (var lbl in new[] { lblErrName, lblErrMobile, lblErrBalance })
        {
            lbl.Font      = new Font("Segoe UI", 8.5f);
            lbl.ForeColor = UiHelper.Danger;
            lbl.Visible   = false;
        }

        SetFormMode(FormMode.View);
    }

    // ─── Data Loading ─────────────────────────────────────────────────────────

    private void LoadParties(string? name = null, string? mobile = null)
    {
        try
        {
            var parties = ServiceLocator.Party.Search(name, mobile);
            dgvParties.Rows.Clear();
            foreach (var p in parties)
            {
                dgvParties.Rows.Add(p.PartyID, p.PartyName, p.Mobile,
                    CurrencyHelper.FormatRupees(p.OpeningBalance),
                    p.IsActive ? "✔" : "✘");
            }
            lblCount.Text = $"{parties.Count} record(s)";
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "Error loading parties");
            UiHelper.ShowError("Failed to load parties.");
        }
    }

    // ─── Form Modes ───────────────────────────────────────────────────────────

    private enum FormMode { View, New, Edit }

    private void SetFormMode(FormMode mode)
    {
        bool isEdit = mode == FormMode.Edit;
        bool isNew  = mode == FormMode.New;

        txtName.Enabled           = isEdit || isNew;
        txtMobile.Enabled         = isEdit || isNew;
        txtAddress.Enabled        = isEdit || isNew;
        txtOpeningBalance.Enabled = isEdit || isNew;
        chkActive.Enabled         = isEdit;

        btnSave.Enabled       = isNew;
        btnUpdate.Enabled     = isEdit;
        btnDeactivate.Enabled = isEdit;
        btnNew.Enabled        = mode == FormMode.View;
        btnClear.Enabled      = isEdit || isNew;
    }

    // ─── Button Handlers ──────────────────────────────────────────────────────

    private void btnNew_Click(object sender, EventArgs e)
    {
        ClearForm();
        SetFormMode(FormMode.New);
        txtName.Focus();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (!ValidateForm()) return;
        try
        {
            var party = BuildPartyFromForm();
            var (ok, err, newId) = ServiceLocator.Party.Save(party);
            if (!ok) { UiHelper.ShowError(err); return; }

            NewPartyId = newId;
            UiHelper.ShowSuccess($"Party saved successfully.\nParty: {party.PartyName}");
            LoadParties();
            ClearForm();
            SetFormMode(FormMode.View);

            if (_isPopup) DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "Save party failed");
            UiHelper.ShowError("Failed to save party. Please try again.");
        }
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (_selectedPartyId <= 0) { UiHelper.ShowWarning("Please select a party to update."); return; }
        if (!ValidateForm()) return;
        try
        {
            var party = BuildPartyFromForm();
            party.PartyID = _selectedPartyId;
            var (ok, err) = ServiceLocator.Party.Update(party);
            if (!ok) { UiHelper.ShowError(err); return; }

            UiHelper.ShowSuccess("Party updated successfully.");
            LoadParties();
            ClearForm();
            SetFormMode(FormMode.View);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "Update party failed");
            UiHelper.ShowError("Failed to update party.");
        }
    }

    private void btnDeactivate_Click(object sender, EventArgs e)
    {
        if (_selectedPartyId <= 0) return;
        string action = ServiceLocator.Party.HasTransactions(_selectedPartyId)
            ? "deactivate (it has transactions)"
            : "delete";
        if (!UiHelper.Confirm($"Are you sure you want to {action} this party?")) return;
        try
        {
            ServiceLocator.Party.Deactivate(_selectedPartyId);
            UiHelper.ShowSuccess("Party deactivated.");
            LoadParties();
            ClearForm();
            SetFormMode(FormMode.View);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "Deactivate party failed");
            UiHelper.ShowError("Failed to deactivate party.");
        }
    }

    private void btnClear_Click(object sender, EventArgs e)    => ClearForm();
    private void btnClose_Click(object sender, EventArgs e)    => Close();
    private void btnSearch_Click(object sender, EventArgs e)   => LoadParties(txtSearchName.Text, txtSearchMobile.Text);
    private void btnClearSearch_Click(object sender, EventArgs e)
    {
        txtSearchName.Clear(); txtSearchMobile.Clear();
        LoadParties();
    }

    private void dgvParties_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvParties.CurrentRow == null) return;
        var row = dgvParties.CurrentRow;
        int id  = Convert.ToInt32(row.Cells["PartyID"].Value);
        if (id == 0) return;

        var party = ServiceLocator.Party.GetById(id);
        if (party == null) return;

        _selectedPartyId             = party.PartyID;
        txtName.Text                 = party.PartyName;
        txtMobile.Text               = party.Mobile;
        txtAddress.Text              = party.Address;
        txtOpeningBalance.Text       = party.OpeningBalance.ToString("N2");
        chkActive.Checked            = party.IsActive;
        SetFormMode(FormMode.Edit);
    }

    private void dgvParties_DoubleClick(object sender, EventArgs e)
    {
        if (_isPopup && _selectedPartyId > 0)
        {
            NewPartyId    = _selectedPartyId;
            DialogResult  = DialogResult.OK;
        }
    }

    private void txtSearchName_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter) { btnSearch_Click(sender, e); e.Handled = true; }
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private Party BuildPartyFromForm()
    {
        return new Party
        {
            PartyName      = txtName.Text.Trim(),
            Mobile         = txtMobile.Text.Trim(),
            Address        = txtAddress.Text.Trim(),
            OpeningBalance = CurrencyHelper.ParseAmount(txtOpeningBalance.Text),
            IsActive       = chkActive.Checked
        };
    }

    private bool ValidateForm()
    {
        bool valid = true;
        ValidationHelper.ClearErrors(new[] { lblErrName, lblErrMobile, lblErrBalance });

        if (!ValidationHelper.IsRequired(txtName.Text))
        {
            ValidationHelper.ShowError(lblErrName, "Party name is required."); valid = false;
        }
        if (!string.IsNullOrWhiteSpace(txtOpeningBalance.Text) &&
            !decimal.TryParse(txtOpeningBalance.Text.Replace(",", ""), out _))
        {
            ValidationHelper.ShowError(lblErrBalance, "Invalid opening balance."); valid = false;
        }
        return valid;
    }

    /// <summary>Called when opened as popup to pre-fill the party name.</summary>
    public void PreFillPartyName(string name)
    {
        txtName.Text = name;
        SetFormMode(FormMode.New);
        txtName.Focus();
    }

    private void ClearForm()
    {
        _selectedPartyId        = 0;
        txtName.Text            = "";
        txtMobile.Text          = "";
        txtAddress.Text         = "";
        txtOpeningBalance.Text  = "0.00";
        chkActive.Checked       = true;
        ValidationHelper.ClearErrors(new[] { lblErrName, lblErrMobile, lblErrBalance });
        SetFormMode(FormMode.View);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Escape: Close(); return true;
            case Keys.F5:     LoadParties(); return true;
            case Keys.Control | Keys.N: btnNew_Click(this, EventArgs.Empty); return true;
            case Keys.Control | Keys.S: btnSave_Click(this, EventArgs.Empty); return true;
            case Keys.Control | Keys.F: txtSearchName.Focus(); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
