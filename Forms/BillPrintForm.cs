using DataEntryDesk.Helpers;
using DataEntryDesk.Models;

namespace DataEntryDesk.Forms;

/// <summary>
/// BillPrintForm — displays a full bill with items and allows Print and PDF export.
/// </summary>
public partial class BillPrintForm : Form
{
    private readonly Bill _bill;

    public BillPrintForm(Bill bill)
    {
        _bill = bill;
        InitializeComponent();
        ApplyStyling();
        LoadBill();
    }

    private void ApplyStyling()
    {
        BackColor = UiHelper.Background;
        panelHeader.BackColor = UiHelper.Primary;
        lblTitle.Font      = new Font("Segoe UI", 14, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        panelContent.BackColor = UiHelper.CardBackground;

        UiHelper.StylePrimary(btnPrint);
        UiHelper.StyleSecondary(btnClose);
        UiHelper.StyleGrid(dgvItems);
    }

    private void LoadBill()
    {
        Text = $"Bill — {_bill.BillNo}";

        lblBillNo.Text    = $"Bill No:  {_bill.BillNo}";
        lblDate.Text      = $"Date:     {_bill.BillDate:dd/MM/yyyy}";
        lblParty.Text     = $"Party:    {_bill.PartyName}";

        // Company info
        lblCompany.Text   = AppSettings.Instance.CompanyName;
        lblCompanyAddr.Text = AppSettings.Instance.CompanyAddress;

        // Items grid
        dgvItems.Columns.Clear();
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "SrNo", HeaderText = "Sr.No", Width = 55, ReadOnly = true,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ItemName", HeaderText = "Item Name", Width = 260, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Note", HeaderText = "Note", Width = 150
        });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Qty", HeaderText = "Qty", Width = 80,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Price", HeaderText = "Price (₹)", Width = 110,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Total", HeaderText = "Total (₹)", Width = 120,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
        });

        foreach (var d in _bill.Details)
        {
            dgvItems.Rows.Add(
                d.SrNo,
                d.ItemName,
                d.Note,
                d.Qty.ToString("0.##"),
                CurrencyHelper.FormatRupees(d.Price),
                CurrencyHelper.FormatRupees(d.Total));
        }

        lblTotal.Text = $"Total Amount:  {CurrencyHelper.FormatRupees(_bill.TotalAmount)}";
    }

    private void btnPrint_Click(object sender, EventArgs e)
    {
        try   { ServiceLocator.Print.PrintBill(_bill, showPreview: false); }
        catch (Exception ex) { Serilog.Log.Error(ex, "Print bill failed"); UiHelper.ShowError("Print failed."); }
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Escape:           Close(); return true;
            case Keys.Control | Keys.P: btnPrint_Click(this, EventArgs.Empty); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
