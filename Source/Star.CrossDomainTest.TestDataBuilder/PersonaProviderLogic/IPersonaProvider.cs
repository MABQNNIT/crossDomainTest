using Star.CrossDomainTest.Common;

namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic
{
    public interface IPersonaProvider
    {
        Persona GetPersona(Func<DataCatalog, ITestPersonBuilder> func);
        //IEnumerable<Persona> GetPersonas();
    }
}