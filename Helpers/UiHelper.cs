using System.Windows.Forms;

namespace DataEntryDesk.Helpers;

/// <summary>
/// UI utilities — button styling, DataGridView theming, message boxes.
/// </summary>
public static class UiHelper
{
    // ─── Color Palette ────────────────────────────────────────────────────────

    public static readonly Color Primary         = Color.FromArgb(13, 71, 161);
    public static readonly Color PrimaryLight    = Color.FromArgb(25, 118, 210);
    public static readonly Color PrimaryDark     = Color.FromArgb(0, 40, 104);
    public static readonly Color Success         = Color.FromArgb(27, 94, 32);
    public static readonly Color Danger          = Color.FromArgb(183, 28, 28);
    public static readonly Color Warning         = Color.FromArgb(230, 81, 0);
    public static readonly Color Secondary       = Color.FromArgb(66, 66, 66);
    public static readonly Color Background      = Color.FromArgb(245, 247, 250);
    public static readonly Color CardBackground  = Color.White;
    public static readonly Color GridHeader      = Color.FromArgb(13, 71, 161);
    public static readonly Color GridAltRow      = Color.FromArgb(232, 240, 254);
    public static readonly Color BorderColor     = Color.FromArgb(189, 189, 189);
    public static readonly Color TextPrimary     = Color.FromArgb(33, 33, 33);
    public static readonly Color TextSecondary   = Color.FromArgb(97, 97, 97);

    // ─── Fonts ────────────────────────────────────────────────────────────────

    public static readonly Font FormFont        = new("Segoe UI", 10);
    public static readonly Font LabelFont       = new("Segoe UI", 10);
    public static readonly Font LabelBoldFont   = new("Segoe UI", 10, FontStyle.Bold);
    public static readonly Font TitleFont       = new("Segoe UI", 14, FontStyle.Bold);
    public static readonly Font CardAmountFont  = new("Segoe UI", 20, FontStyle.Bold);
    public static readonly Font CardLabelFont   = new("Segoe UI", 9);
    public static readonly Font GridFont        = new("Segoe UI", 9);
    public static readonly Font GridHeaderFont  = new("Segoe UI", 9, FontStyle.Bold);
    public static readonly Font ButtonFont      = new("Segoe UI", 10, FontStyle.Bold);

    // ─── Button Styling ───────────────────────────────────────────────────────

    public static void StylePrimary(Button btn)
    {
        btn.BackColor   = Primary;
        btn.ForeColor   = Color.White;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize  = 0;
        btn.FlatAppearance.MouseOverBackColor = PrimaryLight;
        btn.Font        = ButtonFont;
        btn.Cursor      = Cursors.Hand;
        btn.Height      = 36;
    }

    public static void StyleSuccess(Button btn)
    {
        btn.BackColor   = Success;
        btn.ForeColor   = Color.White;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize  = 0;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 125, 50);
        btn.Font        = ButtonFont;
        btn.Cursor      = Cursors.Hand;
        btn.Height      = 36;
    }

    public static void StyleDanger(Button btn)
    {
        btn.BackColor   = Danger;
        btn.ForeColor   = Color.White;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize  = 0;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 47, 47);
        btn.Font        = ButtonFont;
        btn.Cursor      = Cursors.Hand;
        btn.Height      = 36;
    }

    public static void StyleSecondary(Button btn)
    {
        btn.BackColor   = Color.White;
        btn.ForeColor   = Secondary;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = BorderColor;
        btn.FlatAppearance.BorderSize  = 1;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 238, 238);
        btn.Font        = ButtonFont;
        btn.Cursor      = Cursors.Hand;
        btn.Height      = 36;
    }

    public static void StyleWarning(Button btn)
    {
        btn.BackColor   = Warning;
        btn.ForeColor   = Color.White;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize  = 0;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 124, 0);
        btn.Font        = ButtonFont;
        btn.Cursor      = Cursors.Hand;
        btn.Height      = 36;
    }

    // ─── DataGridView Styling ─────────────────────────────────────────────────

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor             = CardBackground;
        grid.BorderStyle                 = BorderStyle.None;
        grid.CellBorderStyle             = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor                   = Color.FromArgb(226, 232, 240);
        grid.DefaultCellStyle.Font       = GridFont;
        grid.DefaultCellStyle.ForeColor  = TextPrimary;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254); // Crisp Soft Ice Blue
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);  // High-Contrast Deep Navy Text
        grid.DefaultCellStyle.Padding    = new Padding(6, 4, 6, 4);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
        grid.ColumnHeadersDefaultCellStyle.BackColor   = Color.FromArgb(30, 41, 59); // Slate Dark Navy Header
        grid.ColumnHeadersDefaultCellStyle.ForeColor   = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font        = GridHeaderFont;
        grid.ColumnHeadersDefaultCellStyle.Padding     = new Padding(6, 6, 6, 6);
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight         = 38;
        grid.RowHeadersVisible           = false;
        grid.EnableHeadersVisualStyles   = false;
        grid.SelectionMode               = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect                 = false;
        grid.ReadOnly                    = true;
        grid.AllowUserToAddRows          = false;
        grid.AllowUserToDeleteRows       = false;
        grid.AutoSizeRowsMode            = DataGridViewAutoSizeRowsMode.None;
        grid.RowTemplate.Height          = 34;
        grid.Font                        = GridFont;
    }

    // ─── Message Helpers ──────────────────────────────────────────────────────

    public static void ShowSuccess(string message, string title = "Success") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void ShowError(string message, string title = "Error") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static void ShowWarning(string message, string title = "Warning") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Confirm(string message, string title = "Confirm") =>
        MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    // ─── TextBox Styling ──────────────────────────────────────────────────────

    public static void StyleTextBox(TextBox tb)
    {
        tb.Font       = FormFont;
        tb.BackColor  = Color.White;
        tb.ForeColor  = TextPrimary;
        tb.BorderStyle = BorderStyle.FixedSingle;
    }

    // ─── Panel Card ───────────────────────────────────────────────────────────

    public static Panel CreateDashboardCard(string title, string amount, Color accentColor)
    {
        var card = new Panel
        {
            BackColor   = CardBackground,
            Padding     = new Padding(16),
            Margin      = new Padding(8)
        };
        card.Paint += (s, e) =>
        {
            var g = e.Graphics;
            using var pen  = new Pen(accentColor, 4);
            g.DrawLine(pen, 0, 0, 0, card.Height);
            using var borderPen = new Pen(Color.FromArgb(224, 224, 224), 1);
            g.DrawRectangle(borderPen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var lblTitle = new Label
        {
            Text      = title,
            Font      = CardLabelFont,
            ForeColor = TextSecondary,
            AutoSize  = false,
            Width     = 200,
            Height    = 20,
            Location  = new Point(16, 14),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var lblAmount = new Label
        {
            Text      = amount,
            Font      = CardAmountFont,
            ForeColor = accentColor,
            AutoSize  = false,
            Width     = 220,
            Height    = 36,
            Location  = new Point(16, 36),
            TextAlign = ContentAlignment.MiddleLeft,
            Tag       = "amount"
        };

        card.Controls.Add(lblTitle);
        card.Controls.Add(lblAmount);
        return card;
    }

    public static void UpdateCardAmount(Panel card, string amount)
    {
        foreach (Control ctrl in card.Controls)
        {
            if (ctrl is Label lbl && lbl.Tag?.ToString() == "amount")
            {
                lbl.Text = amount;
                break;
            }
        }
    }

    // ─── Shortcut Action Button ──────────────────────────────────────────────

    public static Button CreateShortcutButton(string shortcutKey, string title, string subtitle, Color color, EventHandler onClick)
    {
        var btn = new Button
        {
            Size = new Size(270, 76),
            Margin = new Padding(8),
            BackColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderColor = Color.FromArgb(220, 224, 230);
        btn.FlatAppearance.BorderSize  = 1;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 246, 255);

        btn.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Accent Bar
            using var barBrush = new SolidBrush(color);
            g.FillRectangle(barBrush, 0, 0, 6, btn.Height);

            // Shortcut Badge [F2], etc.
            using var badgeBg = new SolidBrush(color);
            var badgeRect = new Rectangle(14, 16, 44, 26);
            g.FillRectangle(badgeBg, badgeRect);

            using var badgeFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            var keySize = g.MeasureString(shortcutKey, badgeFont);
            g.DrawString(shortcutKey, badgeFont, Brushes.White,
                badgeRect.X + (badgeRect.Width - keySize.Width) / 2,
                badgeRect.Y + (badgeRect.Height - keySize.Height) / 2);

            // Title
            using var titleFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            using var titleBrush = new SolidBrush(TextPrimary);
            g.DrawString(title, titleFont, titleBrush, 66, 16);

            // Subtitle
            using var subFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            using var subBrush = new SolidBrush(TextSecondary);
            g.DrawString(subtitle, subFont, subBrush, 66, 38);
        };

        btn.Click += onClick;
        return btn;
    }
}
