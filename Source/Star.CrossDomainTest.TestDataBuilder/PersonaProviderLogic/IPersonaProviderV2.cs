using Star.CrossDomainTest.Common;

namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic
{
    public interface IPersonaProviderV2
    {
        PersonaV2 GetPersona(Func<DataCatalog, ICrossDomainTestPersonBuilder> func);
    }
}