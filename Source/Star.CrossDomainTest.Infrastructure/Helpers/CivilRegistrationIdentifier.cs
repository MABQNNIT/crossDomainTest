using System;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class CivilRegistrationIdentifier
{
    public string Value { get; }

    public CivilRegistrationIdentifier(string value)
    {
        Value = value;
    }

    public int GetAge()
    {
        if (Value.Length != 10)
            throw new ArgumentException("CPR-nummeret skal være 10 cifre.");

        string day = Value.Substring(0, 2);  // Fødselsdagen (DD)
        string month = Value.Substring(2, 2);  // Fødselsmåneden (MM)
        string year = Value.Substring(4, 2);  // Fødselsåret (YY)
        string dob = year + month + day;  // Fødselsdatoen (ÅÅMMDD)

        string century = (int.Parse(Value[6].ToString()) < 4) ? "19" : "20";  // Århundredet (19 eller 20)

        DateTime birthDate;
        if (!DateTime.TryParseExact(century + dob, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out birthDate))
            throw new ArgumentException("Ugyldigt CPR-nummer.");

        int age = DateTime.Today.Year - birthDate.Year;
        if (birthDate > DateTime.Today.AddYears(-age))
            age--;  // Endnu ikke har haft fødselsdag i år

        return age;
    }

    public static implicit operator CivilRegistrationIdentifier(string value)
    {
        return new CivilRegistrationIdentifier(value);
    }
}