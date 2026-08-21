using System.Drawing;
using System.Drawing.Printing;
using DataEntryDesk.Models;
using DataEntryDesk.Helpers;

namespace DataEntryDesk.Services;

/// <summary>
/// Handles direct Windows printing for Bills, Payments, and Outstanding Reports
/// using GDI+ PrintDocument (no external dependency).
/// </summary>
public class PrintService
{
    private readonly string _companyName;
    private readonly string _companyAddress;
    private readonly string _companyPhone;

    public PrintService()
    {
        var s = AppSettings.Instance;
        _companyName    = s.CompanyName;
        _companyAddress = s.CompanyAddress;
        _companyPhone   = s.CompanyPhone;
    }

    // ─── Print Bill ───────────────────────────────────────────────────────────

    public void PrintBill(Bill bill, bool showPreview = false)
    {
        var doc = new PrintDocument();
        doc.DocumentName = $"Bill {bill.BillNo}";
        doc.PrintPage += (_, e) => DrawBill(e, bill);

        if (showPreview)
        {
            using var dlg = new PrintPreviewDialog { Document = doc };
            dlg.WindowState = FormWindowState.Maximized;
            dlg.ShowDialog();
        }
        else
        {
            using var dlg = new PrintDialog { Document = doc };
            if (dlg.ShowDialog() == DialogResult.OK)
                doc.Print();
        }
    }

    public void PrintPayment(Payment payment, bool showPreview = false)
    {
        var doc = new PrintDocument();
        doc.DocumentName = $"Payment {payment.PaymentNo}";
        doc.PrintPage += (_, e) => DrawPayment(e, payment);

        if (showPreview)
        {
            using var dlg = new PrintPreviewDialog { Document = doc };
            dlg.WindowState = FormWindowState.Maximized;
            dlg.ShowDialog();
        }
        else
        {
            using var dlg = new PrintDialog { Document = doc };
            if (dlg.ShowDialog() == DialogResult.OK)
                doc.Print();
        }
    }

    public void PrintOutstanding(
        string partyLabel,
        DateTime? fromDate,
        DateTime? toDate,
        decimal openingBalance,
        decimal totalBills,
        decimal totalPayments,
        List<OutstandingTransaction> transactions,
        bool showPreview = false)
    {
        var doc = new PrintDocument();
        doc.DocumentName = "Outstanding Report";
        doc.PrintPage += (_, e) => DrawOutstanding(e, partyLabel, fromDate, toDate,
                                                     openingBalance, totalBills, totalPayments, transactions);

        if (showPreview)
        {
            using var dlg = new PrintPreviewDialog { Document = doc };
            dlg.WindowState = FormWindowState.Maximized;
            dlg.ShowDialog();
        }
        else
        {
            using var dlg = new PrintDialog { Document = doc };
            if (dlg.ShowDialog() == DialogResult.OK)
                doc.Print();
        }
    }

    // ─── Drawing Methods ──────────────────────────────────────────────────────

    private void DrawBill(PrintPageEventArgs e, Bill bill)
    {
        var g      = e.Graphics!;
        float left = e.MarginBounds.Left;
        float top  = e.MarginBounds.Top;
        float w    = e.MarginBounds.Width;
        float y    = top;

        var titleFont  = new Font("Arial", 16, FontStyle.Bold);
        var boldFont   = new Font("Arial", 10, FontStyle.Bold);
        var regFont    = new Font("Arial", 10, FontStyle.Regular);
        var smallFont  = new Font("Arial", 8, FontStyle.Regular);
        var headerBrush = new SolidBrush(Color.FromArgb(13, 71, 161));
        var textBrush   = Brushes.Black;

        // Company Header
        g.DrawString(_companyName, titleFont, headerBrush, left, y); y += 22;
        g.DrawString(_companyAddress, smallFont, Brushes.Gray, left, y); y += 14;
        g.DrawString(_companyPhone, smallFont, Brushes.Gray, left, y); y += 20;

        // Title
        string title = "PARTY BILL";
        var titleSize = g.MeasureString(title, boldFont);
        g.DrawString(title, boldFont, headerBrush, left + (w - titleSize.Width) / 2, y); y += 20;

        // Divider
        g.DrawLine(new Pen(Color.FromArgb(13, 71, 161), 2), left, y, left + w, y); y += 10;

        // Bill Info
        g.DrawString($"Bill No: {bill.BillNo}", boldFont, textBrush, left, y);
        g.DrawString($"Date: {bill.BillDate:dd/MM/yyyy}", boldFont, textBrush, left + w / 2, y); y += 18;
        g.DrawString($"Party: {bill.PartyName}", regFont, textBrush, left, y); y += 24;

        // Items header
        var cols   = new float[] { 40, 170, 130, 50, 70, 90 };
        var labels = new[] { "Sr.No", "Item Name", "Note", "Qty", "Price", "Total" };
        float x    = left;
        g.FillRectangle(headerBrush, left, y, w, 20);
        foreach (var (lbl, cw) in labels.Zip(cols))
        {
            var lbounds = new RectangleF(x + 3, y + 3, cw - 6, 16);
            g.DrawString(lbl, boldFont, Brushes.White, lbounds);
            x += cw;
        }
        y += 20;

        // Items
        foreach (var item in bill.Details)
        {
            x = left;
            var values = new[] {
                item.SrNo.ToString(),
                item.ItemName,
                item.Note,
                item.Qty.ToString("0.##"),
                CurrencyHelper.FormatRupees(item.Price),
                CurrencyHelper.FormatRupees(item.Total)
            };
            foreach (var (val, cw) in values.Zip(cols))
            {
                var bounds = new RectangleF(x + 3, y + 2, cw - 6, 18);
                g.DrawString(val, regFont, textBrush, bounds);
                x += cw;
            }
            y += 20;
        }

        // Total
        g.DrawLine(Pens.Black, left, y, left + w, y); y += 4;
        string totalStr = CurrencyHelper.FormatRupees(bill.TotalAmount);
        var totalSize = g.MeasureString(totalStr, boldFont);
        g.DrawString("Total Amount:", boldFont, textBrush, left, y);
        g.DrawString(totalStr, boldFont, textBrush, left + w - totalSize.Width, y); y += 25;

        // Footer
        g.DrawLine(Pens.LightGray, left, y, left + w, y); y += 5;
        g.DrawString("This is a computer generated document.", smallFont, Brushes.Gray, left, y);

        // Cleanup
        titleFont.Dispose(); boldFont.Dispose(); regFont.Dispose(); smallFont.Dispose();
        headerBrush.Dispose();
    }

    private void DrawPayment(PrintPageEventArgs e, Payment payment)
    {
        var g     = e.Graphics!;
        float left = e.MarginBounds.Left;
        float w    = e.MarginBounds.Width;
        float y    = e.MarginBounds.Top;

        var titleFont  = new Font("Arial", 14, FontStyle.Bold);
        var boldFont   = new Font("Arial", 10, FontStyle.Bold);
        var regFont    = new Font("Arial", 10, FontStyle.Regular);
        var smallFont  = new Font("Arial", 8, FontStyle.Regular);
        var headerBrush = new SolidBrush(Color.FromArgb(13, 71, 161));

        g.DrawString(_companyName, titleFont, headerBrush, left, y); y += 20;
        g.DrawString(_companyAddress, smallFont, Brushes.Gray, left, y); y += 14;
        g.DrawString(_companyPhone, smallFont, Brushes.Gray, left, y); y += 20;

        string title = "PAYMENT RECEIPT";
        var sz = g.MeasureString(title, titleFont);
        g.DrawString(title, titleFont, headerBrush, left + (w - sz.Width) / 2, y); y += 24;
        g.DrawLine(new Pen(Color.FromArgb(13, 71, 161), 2), left, y, left + w, y); y += 12;

        void InfoRow(string label, string value)
        {
            g.DrawString(label, boldFont, Brushes.Black, left, y);
            g.DrawString(value, regFont,  Brushes.Black, left + 150, y);
            y += 20;
        }

        InfoRow("Payment No  :", payment.PaymentNo);
        InfoRow("Date        :", payment.PaymentDate.ToString("dd/MM/yyyy"));
        InfoRow("Party       :", payment.PartyName);
        InfoRow("Mode        :", "CASH");
        InfoRow("Amount      :", CurrencyHelper.FormatRupees(payment.Amount));
        if (!string.IsNullOrWhiteSpace(payment.Note))
            InfoRow("Note        :", payment.Note);

        y += 10;
        g.DrawLine(Pens.LightGray, left, y, left + w, y); y += 6;
        g.DrawString("This is a computer generated document.", smallFont, Brushes.Gray, left, y);

        titleFont.Dispose(); boldFont.Dispose(); regFont.Dispose(); smallFont.Dispose(); headerBrush.Dispose();
    }

    private void DrawOutstanding(PrintPageEventArgs e, string partyLabel, DateTime? from, DateTime? to,
        decimal opening, decimal bills, decimal payments, List<OutstandingTransaction> txns)
    {
        var g      = e.Graphics!;
        float left = e.MarginBounds.Left;
        float w    = e.MarginBounds.Width;
        float y    = e.MarginBounds.Top;

        var titleFont  = new Font("Arial", 14, FontStyle.Bold);
        var boldFont   = new Font("Arial", 9, FontStyle.Bold);
        var regFont    = new Font("Arial", 9, FontStyle.Regular);
        var smallFont  = new Font("Arial", 8, FontStyle.Regular);
        var hdrBrush   = new SolidBrush(Color.FromArgb(13, 71, 161));
        var billBrush  = new SolidBrush(Color.FromArgb(183, 28, 28));
        var payBrush   = new SolidBrush(Color.FromArgb(27, 94, 32));

        g.DrawString(_companyName, titleFont, hdrBrush, left, y); y += 22;
        string title = "OUTSTANDING REPORT";
        var sz = g.MeasureString(title, titleFont);
        g.DrawString(title, titleFont, hdrBrush, left + (w - sz.Width) / 2, y); y += 24;
        g.DrawLine(new Pen(Color.FromArgb(13, 71, 161), 2), left, y, left + w, y); y += 10;

        g.DrawString($"Party: {partyLabel}", boldFont, Brushes.Black, left, y);
        string range = (from?.ToString("dd/MM/yyyy") ?? "All") + " to " + (to?.ToString("dd/MM/yyyy") ?? "All");
        var rsz = g.MeasureString(range, boldFont);
        g.DrawString(range, boldFont, Brushes.Black, left + w - rsz.Width, y); y += 20;

        // Table header
        var cols = new float[] { 70, 70, 240, 100 };
        var hdrs = new[] { "Date", "Type", "Reference No", "Amount" };
        float x  = left;
        g.FillRectangle(hdrBrush, left, y, w, 18);
        foreach (var (h, cw) in hdrs.Zip(cols))
        { g.DrawString(h, boldFont, Brushes.White, new RectangleF(x + 2, y + 2, cw - 4, 16)); x += cw; }
        y += 18;

        foreach (var tx in txns)
        {
            x = left;
            bool isBill = tx.TransactionType == "BILL";
            var br = isBill ? billBrush : payBrush;
            var vals = new[] { tx.TransactionDate.ToString("dd/MM/yyyy"), tx.TransactionType, tx.ReferenceNo,
                               CurrencyHelper.FormatRupees(tx.Amount) };
            foreach (var (v, cw) in vals.Zip(cols))
            { g.DrawString(v, regFont, br, new RectangleF(x + 2, y + 2, cw - 4, 16)); x += cw; }
            y += 18;
        }

        y += 8;
        g.DrawLine(Pens.Black, left, y, left + w, y); y += 8;
        void SumRow(string lbl, decimal val, bool bd = false)
        {
            var f = bd ? boldFont : regFont;
            g.DrawString(lbl, f, Brushes.Black, left, y);
            var vs = CurrencyHelper.FormatRupees(val);
            var vsz = g.MeasureString(vs, f);
            g.DrawString(vs, f, Brushes.Black, left + w - vsz.Width, y);
            y += 18;
        }
        SumRow("Opening Balance :", opening);
        SumRow("Total Bill Amount :", bills);
        SumRow("Total Payment Amount :", payments);
        g.DrawLine(Pens.DarkGray, left, y, left + w, y); y += 4;
        SumRow("Outstanding Amount :", opening + bills - payments, bd: true);

        titleFont.Dispose(); boldFont.Dispose(); regFont.Dispose(); smallFont.Dispose();
        hdrBrush.Dispose(); billBrush.Dispose(); payBrush.Dispose();
    }
}
