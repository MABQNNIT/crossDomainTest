using Star.CrossDomainTest.Common;

namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic
{
    public interface IPersonaProvider
    {
        Persona GetPersona(Func<DataCatalog, ICrossDomainTestPersonBuilder> func);
        //IEnumerable<Persona> GetPersonas();
    }
}