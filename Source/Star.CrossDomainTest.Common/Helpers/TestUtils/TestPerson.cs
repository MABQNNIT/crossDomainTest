namespace Star.CrossDomainTest.Common.Helpers.TestUtils;

public class TestPerson
{
    public static readonly TestPerson NullPerson = new TestPerson("not set", null, null);

    public TestPerson(string civilRegistrationIdentifier, string? jobCenter, string? unemploymentFund)
    {
        CivilRegistrationIdentifier = civilRegistrationIdentifier;
        JobCenter = jobCenter;
        UnemploymentFund = unemploymentFund;
    }

    public string CivilRegistrationIdentifier { get; set; }

    public string? JobCenter { get; }

    public string? UnemploymentFund { get; }
}