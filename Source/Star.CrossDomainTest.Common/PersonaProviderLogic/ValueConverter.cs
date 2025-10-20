using Star.Foundation.Framework.Extensions;
using System.ComponentModel;
using System.Globalization;

namespace Star.CrossDomainTest.Common.PersonaProviderLogic;

public static class ValueConverter
{
    private static readonly IFormatProvider Culture = CultureInfo.InvariantCulture;

    public static T? ConvertFromString<T>(this string? value)
    {
        var result = ConvertFromString(value, typeof(T));
        if (result is null)
        {
            return default;
        }

        return (T?)ConvertFromString(value, typeof(T));
    }

    public static object? ConvertFromString(this string? value, Type targetType)
    {
        if (value is null || string.IsNullOrEmpty(value))
        {
            return null;
        }

        // Håndter Nullable<T>
        var actualType = Nullable.GetUnderlyingType(targetType) ?? targetType;

        // Direkte typer først
        if (actualType == typeof(string))
        {
            return value;
        }

        if (actualType.IsEnum)
        {
            return Enum.Parse(actualType, value, ignoreCase: true);
        }

        if (actualType == typeof(Guid))
        {
            return Guid.Parse(value);
        }

        if (actualType == typeof(DateTime))
        {
            if (DateTime.TryParseExact(value, "o", Culture, DateTimeStyles.RoundtripKind, out var dt))
            {
                return dt;
            }
        }

        if (actualType == typeof(DateTimeOffset))
        {
            if (DateTimeOffset.TryParseExact(value, "o", Culture, DateTimeStyles.RoundtripKind, out var dto))
            {
                return dto;
            }
        }

        if (actualType == typeof(TimeSpan))
        {
            return TimeSpan.Parse(value, Culture);
        }

        if (actualType == typeof(bool))
        {
            return bool.Parse(value);
        }

        if (actualType == typeof(byte[]))
        {
            return Convert.FromBase64String(value);
        }

        if (actualType == typeof(Uri))
        {
            return new Uri(value, UriKind.RelativeOrAbsolute);
        }

        // Tal mv.: brug ChangeType med InvariantCulture
        if (actualType.In(typeof(int), typeof(long), typeof(short), typeof(byte), typeof(uint), typeof(ulong), typeof(ushort), typeof(sbyte), typeof(float), typeof(double), typeof(decimal), typeof(char)))
        {
            return Convert.ChangeType(value, actualType, Culture);
        }

        // Fallback: TypeConverter med InvariantCulture
        var typeConverter = TypeDescriptor.GetConverter(targetType);
        return typeConverter.ConvertFromString(value);
    }

    public static string? ConvertToString(this object? value)
    {
        if (value == null)
        {
            return null;
        }

        switch (value)
        {
            case string s:
                return s;

            case byte[] s:
                return Convert.ToBase64String(s);

            case Enum e:
                return Convert.ChangeType(e, Enum.GetUnderlyingType(e.GetType()))?.ToString();

            case Guid g:
                return g.ToString();

            case DateTime dt:
                return dt.ToString("o", Culture);

            case DateTimeOffset dto:
                return dto.ToString("o", Culture);

            case DateOnly dateOnly:
                return dateOnly.ToString("o", Culture);

            case IFormattable formattable:
                // Brug altid InvariantCulture for at undgå komma/punktum-problemer
                return formattable.ToString(null, Culture);

            default:
                return value.ToString();
        }
    }
}