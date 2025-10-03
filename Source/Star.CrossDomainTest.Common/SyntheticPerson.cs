using Star.CrossDomainTest.Common.PersonaProviderLogic;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Common
{
    public record SyntheticPerson
    {
        public required string CivilRegistrationIdentifier { get; init; }
        public required DateTime CreatedDateTime { get; init; }
        public required DateTime ExpiryDateTime { get; init; }
        public required IEnumerable<BuilderInstruction> BuilderInstructions { get; init; }
        public required ISecurityContext CreatedBy { get; init; }
    }
}
