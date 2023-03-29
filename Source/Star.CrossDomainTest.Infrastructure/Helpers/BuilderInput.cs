using Star.Foundation.CrossDomainTestFramework;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public class BuilderInput : IBuilderInput
    {
        public BuilderInput(string civilRegistrationIdentifier)
        {
            CivilRegistrationIdentifier = civilRegistrationIdentifier;
        }

        public string CivilRegistrationIdentifier { get; }
    }
}