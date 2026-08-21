using System.Globalization;

namespace DataEntryDesk.Helpers;

/// <summary>
/// Indian currency formatting utilities.
/// </summary>
public static class CurrencyHelper
{
    private static readonly CultureInfo _inCulture = new("en-IN");

    /// <summary>
    /// Formats a decimal as an Indian Rupee amount: ₹1,23,456.00
    /// </summary>
    public static string FormatRupees(decimal amount) =>
        "₹" + amount.ToString("N2", _inCulture);

    /// <summary>
    /// Formats without the ₹ symbol: 1,23,456.00
    /// </summary>
    public static string FormatAmount(decimal amount) =>
        amount.ToString("N2", _inCulture);

    /// <summary>
    /// Parses a string (may contain ₹ or commas) to decimal. Returns 0 on failure.
    /// </summary>
    public static decimal ParseAmount(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return 0m;
        string cleaned = input.Replace("₹", "").Replace(",", "").Trim();
        return decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result)
            ? result
            : 0m;
    }
}
