namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public interface ITestPerson
    {
        public string CivilRegistrationIdentifier { get; }

        public string JobCenter { get; }

        public string UnemploymentFund { get; }
    }

    public class TestPerson : ITestPerson
    {
        public TestPerson(string civilRegistrationIdentifier, string jobCenter, string unemploymentFund)
        {
            CivilRegistrationIdentifier = civilRegistrationIdentifier;
            JobCenter = jobCenter;
            UnemploymentFund = unemploymentFund;
        }

        public string CivilRegistrationIdentifier { get; }

        public string JobCenter { get; }

        public string UnemploymentFund { get; }
    }
}