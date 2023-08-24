using Star.CrossDomainTest.WebApp.DomainModel;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public interface IPersonaProvider
    {
        IEnumerable<PersonaModel> GetPersonas();
    }
}