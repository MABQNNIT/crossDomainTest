using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.WebApp.DomainModel;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public interface IPersonBuilder
    {
        Task<TestPerson> Build(IEnumerable<BuilderActionModel> actions);
    }
}