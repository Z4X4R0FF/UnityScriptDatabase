namespace Game.Utilities
{
    public static class ObjectUtils
    {
        /// <summary>
        /// Clears a reference and hands back what it used to point at, so ownership can be
        /// transferred in one statement: <c>Consume(ObjectUtils.Nullify(ref _pending));</c>
        /// </summary>
        public static T Nullify<T>(ref T value) where T : class
        {
            T previous = value;
            value = null;

            return previous;
        }
    }
}
