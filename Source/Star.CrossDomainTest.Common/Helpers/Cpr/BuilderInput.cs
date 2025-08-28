using Star.Foundation.CrossDomainTestFramework;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Cpr;

public record BuilderInput(string CivilRegistrationIdentifier) : IBuilderInput;