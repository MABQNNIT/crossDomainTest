using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic
{
    public interface IPersonaProvider
    {
        Persona GetPersona(Func<DataCatalog, ITestPersonBuilder> func);
        //IEnumerable<Persona> GetPersonas();
    }
}