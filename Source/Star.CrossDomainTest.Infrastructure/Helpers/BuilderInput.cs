using Star.Foundation.CrossDomainTestFramework;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public record BuilderInput(string CivilRegistrationIdentifier) : IBuilderInput;