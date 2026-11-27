using System.Globalization;

namespace AmlTrainer.Core
{
    public static class LedgerAmountRange
    {
        public static bool TryParse(string lower, string upper, out double minimum, out double? maximum, out string error)
        {
            minimum = 0;
            maximum = null;
            error = "";
            if (!Read(lower, out var min) || !Read(upper, out var max))
            {
                error = "Use non-negative HKD amounts with at most 2 decimal places.";
                return false;
            }
            minimum = (double)(min ?? 0);
            maximum = max.HasValue ? (double?)max.Value : null;
            if (maximum.HasValue && maximum.Value < minimum)
            {
                error = "Maximum must be at least the minimum.";
                return false;
            }
            return true;
        }

        private static bool Read(string text, out decimal? amount)
        {
            amount = null;
            if (string.IsNullOrWhiteSpace(text)) return true;
            if (!decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
                || value < 0 || decimal.Round(value, 2) != value) return false;
            amount = value;
            return true;
        }
    }
}
