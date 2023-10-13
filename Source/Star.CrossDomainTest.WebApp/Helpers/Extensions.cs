using System.Security.Cryptography;
using System.Text;
using Star.CrossDomainTest.WebApp.DomainModel;

namespace Star.CrossDomainTest.WebApp.Helpers
{
    public static class Extensions
    {
        public static string StringJoin<T>(this IEnumerable<T> values, string separator)
        {
            return string.Join(separator, values);
        }

        public static bool In<T>(this T item, params T[] collection)
        {
            return collection.Contains(item);
        }

        public static IEnumerable<CodeListItem> GetCodeListItems(this Type enumType)
        {
            if (enumType.IsEnum)
            {
                foreach (object item in Enum.GetValues(enumType))
                {
                    yield return new CodeListItem(item.ToString()!, (int)item);
                }
            }
        }

        public static string Hash(this string input)
        {
            using (MD5 hash = MD5.Create())
            {
                return string.Join
                (
                    "",
                    from ba in hash.ComputeHash
                    (
                        Encoding.UTF8.GetBytes(input)
                    )
                    select ba.ToString("x2")
                );
            }
        }
    }
}
