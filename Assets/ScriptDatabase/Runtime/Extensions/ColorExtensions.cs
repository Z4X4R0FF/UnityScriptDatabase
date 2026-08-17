namespace Game.Extensions
{
    using UnityEngine;

    public static class ColorExtensions
    {
        public static Color WithAlpha(this Color color, float alpha) =>
            new Color(color.r, color.g, color.b, alpha);

        /// <summary>
        /// "#RRGGBB" string, suitable for rich text tags such as <c>&lt;color=#FF0000&gt;</c>.
        /// Alpha is ignored.
        /// </summary>
        public static string ToHexRgb(this Color color) =>
            $"#{ToByte(color.r):X2}{ToByte(color.g):X2}{ToByte(color.b):X2}";

        private static byte ToByte(float value) => (byte)(Mathf.Clamp01(value) * 255f);
    }
}
