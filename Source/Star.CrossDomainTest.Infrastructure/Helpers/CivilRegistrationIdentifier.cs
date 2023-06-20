using System;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class CivilRegistrationIdentifier
{
    public string Value { get; }
    public DateOnly BirthDate { get; }

    public CivilRegistrationIdentifier(string value)
    {
        if (value.Length != 10)
        {
            throw new ArgumentException("CivilRegistrationIdentifier must be have the length of 10");
        }
        Value = value;
        BirthDate = GetBirthDay();
    }

    private DateOnly GetBirthDay()
    {
        string day = Value.Substring(0, 2); // Fødselsdagen (DD)
        string month = Value.Substring(2, 2); // Fødselsmåneden (MM)
        string year = Value.Substring(4, 2); // Fødselsåret (YY)
        string dob = year + month + day; // Fødselsdatoen (ÅÅMMDD)

        string century = (int.Parse(Value[6].ToString()) < 4) ? "19" : "20"; // Århundredet (19 eller 20)

        if (!DateTime.TryParseExact(century + dob, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None,
                out DateTime birthDate))
        {
            throw new ArgumentException("Invalid CivilRegistrationIdentifier date");
        }

        return DateOnly.FromDateTime(birthDate);
    }

    public int GetAge()
    {
        int age = DateTime.Today.Year - BirthDate.Year;
        return age;
    }
}