using System.Windows.Forms;

namespace DataEntryDesk.Helpers;

/// <summary>
/// Validation utilities — shows/hides inline error labels and validates common rules.
/// </summary>
public static class ValidationHelper
{
    // ─── Field Validation ─────────────────────────────────────────────────────

    public static bool IsRequired(string? value) =>
        !string.IsNullOrWhiteSpace(value);

    public static bool IsPositiveAmount(string? text, out decimal amount)
    {
        if (decimal.TryParse(text?.Replace(",", "").Replace("₹", "").Trim(), out amount))
            return amount > 0;
        return false;
    }

    public static bool IsPositiveAmount(decimal value) => value > 0;

    public static bool IsValidDate(DateTimePicker picker) =>
        picker.Value.Date <= DateTime.Today.AddYears(1);

    // ─── Inline Label Helpers ─────────────────────────────────────────────────

    public static void ShowError(Label errorLabel, string message)
    {
        errorLabel.Text      = message;
        errorLabel.Visible   = true;
        errorLabel.ForeColor = Color.FromArgb(183, 28, 28);
    }

    public static void ClearError(Label errorLabel)
    {
        errorLabel.Text    = "";
        errorLabel.Visible = false;
    }

    public static void ClearErrors(IEnumerable<Label> labels)
    {
        foreach (var lbl in labels)
            ClearError(lbl);
    }

    // ─── Numeric TextBox Enforcement ─────────────────────────────────────────

    /// <summary>
    /// Attach to KeyPress to only allow numeric input and a single decimal point.
    /// </summary>
    public static void NumericOnly_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (sender is not TextBox tb) return;
        bool isDigit   = char.IsDigit(e.KeyChar);
        bool isControl = char.IsControl(e.KeyChar);
        bool isDot     = e.KeyChar == '.' && !tb.Text.Contains('.');
        if (!isDigit && !isControl && !isDot)
            e.Handled = true;
    }
}
