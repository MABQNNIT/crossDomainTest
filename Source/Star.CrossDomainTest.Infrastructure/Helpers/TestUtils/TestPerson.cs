namespace Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

public class TestPerson
{
    internal TestPerson(string civilRegistrationIdentifier, string? jobCenter, string? unemploymentFund)
    {
        CivilRegistrationIdentifier = civilRegistrationIdentifier;
        JobCenter = jobCenter;
        UnemploymentFund = unemploymentFund;
    }

    public string CivilRegistrationIdentifier { get; internal set; }

    public string? JobCenter { get; }

    public string? UnemploymentFund { get; }
}