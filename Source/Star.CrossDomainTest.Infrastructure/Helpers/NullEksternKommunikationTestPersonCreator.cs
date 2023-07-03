using System;
using System.Threading.Tasks;
using Star.EksternKommunikation.CrossDomainTest;
using Star.EksternKommunikation.DomainModel.CodeLists.Static;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class NullEksternKommunikationTestPersonCreator : IEksternKommunikationTestPersonCreator
{
    public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null) => Task.CompletedTask;
    public IEksternKommunikationTestPersonCreator WithMunicipality(string municipalityCode) => this;
    public IEksternKommunikationTestPersonCreator WithJobCenter(string jobCenterCode) => this;
    public IEksternKommunikationTestPersonCreator WithUnemploymentFund(string unemploymentFundCode) => this;
    public IEksternKommunikationTestPersonCreator WithUnemploymentFund(string unemploymentFundCode, DateTime startDate, DateTime? endDate) => this;
    public IEksternKommunikationTestPersonCreator WithContactGroup(ContactGroupTypeCodeList contactGroupId, DateTime? startDate = null, DateTime? endDate = null) => this;
}