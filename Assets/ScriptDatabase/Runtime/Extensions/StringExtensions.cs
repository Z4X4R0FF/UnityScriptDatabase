namespace Game.Extensions
{
    using System;

    public static class StringExtensions
    {
        /// <remarks>https://stackoverflow.com/questions/228038/best-way-to-reverse-a-string</remarks>
        public static string Reverse(this string s)
        {
            char[] chars = s.ToCharArray();
            Array.Reverse(chars);

            return new string(chars);
        }
    }
}
