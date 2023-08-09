using Star.Foundation.CrossDomainTestFramework;
using Star.Match.CrossDomainTest;
using Star.Match.DomainModel.CodeLists.Static;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class NullMatchTestPersonCreator : IMatchTestPersonCreator
{
    public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null) => Task.CompletedTask;

    public IMatchTestPersonCreator WithPersonCivilRegistrationStatusType(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus) => this;
}