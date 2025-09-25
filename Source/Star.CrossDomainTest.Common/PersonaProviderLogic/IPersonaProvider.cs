using Star.CrossDomainTest.Common.BuilderInvocation;

namespace Star.CrossDomainTest.Common.PersonaProviderLogic
{
    public interface IPersonaProvider
    {
        IEnumerable<BuilderInstruction> GetPersonaInstructions(Func<DataCatalog, ICrossDomainTestPersonBuilder> func);
    }
}