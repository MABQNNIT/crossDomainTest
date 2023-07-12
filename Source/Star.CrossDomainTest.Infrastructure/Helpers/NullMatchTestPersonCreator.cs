using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;
using Star.Match.CrossDomainTest;
using Star.Match.DomainModel.CodeLists.Static;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class NullMatchTestPersonCreator : IMatchTestPersonCreator
{
    public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null) => Task.CompletedTask;

    public IMatchTestPersonCreator WithPersonCivilRegistrationStatusType(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus) => this;
}