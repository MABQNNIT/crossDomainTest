namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    internal static class Extensions
    {
        public static string StringJoin(this IEnumerable<string> list, string separator)
        {
            return string.Join(separator, list);
        }

        public static bool In<T>(this T item, IEnumerable<T> items)
        {
            return items.Contains(item);
        }

        public static bool In<T>(this T item, params T[] items)
        {
            return items.Contains(item);
        }
    }
}
