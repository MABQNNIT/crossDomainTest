using System.Globalization;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    internal static class ValueFormatter
    {
        public static string ToString(object value, string sqlTypeName)
        {
            var culture = CultureInfo.InvariantCulture;
            switch (sqlTypeName.ToLowerInvariant())
            {
                // --- Heltal ---
                case "tinyint":
                case "smallint":
                case "int":
                case "bigint":
                    return Convert.ToString(value, culture);

                // --- Bool ---
                case "bit":
                    var b = value is bool bo ? bo : Convert.ToBoolean(value, culture);
                    return b ? "true" : "false";

                // --- Decimale tal ---
                case "decimal":
                case "numeric":
                case "money":
                case "smallmoney":
                    // G29 giver “pæn” kort repræsentation uden tab af præcision for decimal
                    return ((IFormattable)value).ToString("G29", culture);

                // --- Flydende tal ---
                case "float":  // SQL float ~ double
                    return Convert.ToDouble(value, culture).ToString("R", culture); // Round-trip
                case "real":   // SQL real ~ float (Single)
                    return Convert.ToSingle(value, culture).ToString("R", culture); // Round-trip

                // --- GUID ---
                case "uniqueidentifier":
                    return ((Guid)value).ToString("D");

                // --- Dato/tid (bevar præcision) ---
                case "date":
                    // Kun dato
                    return AsDate(value).ToString("yyyy-MM-dd", culture);

                case "datetime2":
                    // Op til 7 decimalsekunder (SQL Server maks). Brug ISO 8601 “O” og trim evt. overflødige 0'er.
                    return AsDateTime(value).ToString("yyyy-MM-dd'T'HH':'mm':'ss.FFFFFFFK", culture);

                case "datetimeoffset":
                    // JSON/ISO 8601 round-trip
                    return AsDateTimeOffset(value).ToString("O", culture); // "yyyy-MM-ddTHH:mm:ss.fffffffK"

                case "datetime":
                    // ~ millisekund (0–3 decimaler). Bevar 3 for stabilitet.
                    return AsDateTime(value).ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff", culture);

                case "smalldatetime":
                    // Minut-præcision
                    return AsDateTime(value).ToString("yyyy-MM-dd'T'HH':'mm", culture);

                case "time":
                    // Op til 7 decimalsekunder
                    var ts = value is TimeSpan tsv ? tsv : TimeSpan.Parse(Convert.ToString(value, culture)!, culture);
                    return ts.ToString(@"hh\:mm\:ss\.FFFFFFF", culture);

                // --- Binær ---
                case "binary":
                case "varbinary":
                case "image":
                    return Convert.ToBase64String((byte[])value);

                // --- Tekst/XML (som de er) ---
                case "nchar":
                case "nvarchar":
                case "char":
                case "varchar":
                case "text":
                case "ntext":
                case "xml":
                default:
                    return Convert.ToString(value, culture);
            }

            // Helpers lokalt for at håndtere inddata fleksibelt:
            static DateTime AsDate(object v)
                => v switch
                {
                    DateTime dt => dt.Date, // behold dato
                    DateOnly d => d.ToDateTime(TimeOnly.MinValue),
                    _ => DateTime.Parse(Convert.ToString(v, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
                };

            static DateTime AsDateTime(object v)
                => v switch
                {
                    DateTime dt => dt,
                    DateTimeOffset dto => dto.UtcDateTime, // eller dto.LocalDateTime alt efter din strategi
                    _ => DateTime.Parse(Convert.ToString(v, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
                };

            static DateTimeOffset AsDateTimeOffset(object v)
                => v switch
                {
                    DateTimeOffset dto => dto,
                    DateTime dt => new DateTimeOffset(dt, dt.Kind switch
                    {
                        DateTimeKind.Utc => TimeSpan.Zero,
                        DateTimeKind.Local => TimeZoneInfo.Local.GetUtcOffset(dt),
                        _ => TimeSpan.Zero // antag UTC hvis Unspecified
                    }),
                    _ => DateTimeOffset.Parse(Convert.ToString(v, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
                };
        }

    }
}
