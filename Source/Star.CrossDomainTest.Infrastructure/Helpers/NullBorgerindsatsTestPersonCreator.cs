using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerindsats.DomainModel.CodeLists.Static;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;
using System;
using System.Threading.Tasks;
using PersonCivilRegistrationStatusTypeCodeList = Star.Borgerindsats.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class NullBorgerindsatsTestPersonCreator : IBorgerindsatsTestPersonCreator
{
    public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null) => Task.CompletedTask;

    public IBorgerindsatsTestPersonCreator WithAsylumTransition(DateTime asylumDate, short municipality, string? correctionComment = null, DateTime? earlyDate = null, DateTime? earlyIntegrationDate = null) => this;

    public IBorgerindsatsTestPersonCreator WithContactGroup(ContactGroupTypeCodeList contactGroupTypeId) => this;

    public IBorgerindsatsTestPersonCreator WithJobCenter(string jobCenterCode) => this;

    public IBorgerindsatsTestPersonCreator WithMunicipalityJobCenterRelation(int jobCenterCode, int municipalityCode) => this;

    public IBorgerindsatsTestPersonCreator WithPersonAddress(DateTime? protectedStartDate = null, DateTime? protectedEndDate = null) => this;

    public IBorgerindsatsTestPersonCreator WithPersonCivilRegistrationStatusType(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus) => this;
}