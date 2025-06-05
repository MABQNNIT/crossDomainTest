using MudBlazor;
using Star.CrossDomainTest.WebApp2.Components;
using System.Security.Cryptography;
using System.Text;

namespace Star.CrossDomainTest.WebApp.DomainModel
{
    public class EnumValue2
    {
        public required int Value { get; init; }
        public required string Name { get; init; }
    }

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

        public static DateOnly ToDateOnly(this DateTime dateTime)
        {
            return DateOnly.FromDateTime(dateTime);
        }

        public static DateTime ToDateTime(this DateOnly dateOnly)
        {
            return dateOnly.ToDateTime(TimeOnly.MinValue);
        }

        //public static IEnumerable<EnumValue2> GetEnumValues(Type type)
        //{
        //    Type actualType = Nullable.GetUnderlyingType(type) ?? type;

        //    foreach (object item in Enum.GetValues(actualType))
        //    {
        //        yield return new EnumValue2
        //        {
        //            Name = item.ToString(),
        //            Value = (int)item
        //        };
        //    }
        //}

        public static Type GetUnderlyingType(this Type type)
        {
            return Nullable.GetUnderlyingType(type) ?? type;
        }

        public static IEnumerable<CodeListItem> GetCodeListItems(this Type type)
        {
            Type actualType = type.GetUnderlyingType();
            if (actualType.IsEnum)
            {
                foreach (object item in Enum.GetValues(actualType))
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

        public static void Replace<T>(this List<T> list, T item, T replacement)
        {
            int index = list.IndexOf(item);

            if (index == -1)
            {
                throw new IndexOutOfRangeException("Item not found");
            }

            list.Remove(item);
            list.Insert(index, replacement);
        }

        public static async Task<bool> ConfirmAsync(this IDialogService dialogService, string title, string message)
        {
            var parameters = new DialogParameters
            {
                { "Message", "Are you sure you want to clear your person?" },
            };
            IDialogReference reference = await dialogService.ShowAsync<ConfirmDialog>("Confirmation", parameters, new DialogOptions { CloseButton = true });

            DialogResult? result = await reference.Result;

            return result?.Canceled == false;
        }
    }
}
