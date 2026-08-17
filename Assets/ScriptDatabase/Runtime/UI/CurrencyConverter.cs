namespace Game.UI
{
    using System.Globalization;

    /// <summary>
    /// Compacts large numbers for display: 1500 becomes "1.5K", 2000000 becomes "2M".
    /// </summary>
    /// <remarks>
    /// Formatting is invariant-culture on purpose. A device set to a locale that uses a comma as
    /// the decimal separator must still produce "1.5K", both because the suffixes are English and
    /// because mixed separators inside one HUD look like a bug.
    /// </remarks>
    public static class CurrencyConverter
    {
        private const long Thousand = 1_000L;
        private const long Million = 1_000_000L;
        private const long Billion = 1_000_000_000L;

        public static string FormatCurrency(long amount)
        {
            string sign = amount < 0 ? "-" : string.Empty;

            // Negating long.MinValue overflows, so the magnitude is taken in unsigned space.
            ulong magnitude = amount < 0 ? (ulong)-(amount + 1) + 1UL : (ulong)amount;

            return sign + FormatMagnitude(magnitude);
        }

        private static string FormatMagnitude(ulong magnitude)
        {
            if (magnitude < Thousand)
                return magnitude.ToString(CultureInfo.InvariantCulture);

            if (magnitude < Million)
                return Scaled(magnitude, Thousand, "0.##") + "K";

            if (magnitude < Billion)
                return Scaled(magnitude, Million, "0.#") + "M";

            return Scaled(magnitude, Billion, "0.#") + "B";
        }

        private static string Scaled(ulong magnitude, long unit, string format) =>
            ((double)magnitude / unit).ToString(format, CultureInfo.InvariantCulture);
    }
}
