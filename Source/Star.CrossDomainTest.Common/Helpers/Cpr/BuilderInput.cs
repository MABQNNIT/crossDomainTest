using Star.Foundation.CrossDomainTestFramework;

namespace Star.CrossDomainTest.Common.Helpers.Cpr;

public record BuilderInput(string CivilRegistrationIdentifier) : IBuilderInput;