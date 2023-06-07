namespace Star.CrossDomainTest.Infrastructure.Helpers;

//public interface TestPerson
//{
//    public string CivilRegistrationIdentifier { get; }

//    public string JobCenter { get; }

//    public string UnemploymentFund { get; }
//}

public class TestPerson
{
    public TestPerson(string civilRegistrationIdentifier, string jobCenter, string unemploymentFund)
    {
        CivilRegistrationIdentifier = civilRegistrationIdentifier;
        JobCenter = jobCenter;
        UnemploymentFund = unemploymentFund;
    }

    public string CivilRegistrationIdentifier { get; internal set; }

    public string JobCenter { get; }

    public string UnemploymentFund { get; }
}