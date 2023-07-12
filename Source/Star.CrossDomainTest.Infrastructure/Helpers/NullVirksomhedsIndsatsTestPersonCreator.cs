using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.CrossDomainTest;
using Star.VirksomhedsIndsats.DomainModel.CodeLists.Static;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class NullVirksomhedsIndsatsTestPersonCreator : IVirksomhedsIndsatsTestPersonCreator
{
    public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null) => Task.CompletedTask;

    public IVirksomhedsIndsatsTestPersonCreator AsCompanyRecruitmentCandidate(FormidlingsstatusTypeCodeList? formidlingsstatus, JobordreTypeCodeList? jobordreType, JobordrestatusTypeCodeList? jobordrestatus) => this;

    public IVirksomhedsIndsatsTestPersonCreator AsMultipleCompanyRecruitmentCandidates(JobordreTypeCodeList jobordreType, JobordrestatusTypeCodeList jobordrestatus, (FormidlingsstatusTypeCodeList formidlingsstatus, JobordrehaendelseTypeCodeList jobordrehaendelseType)[] eventAndCandidates, bool internJobordre = false) => this;

    public IVirksomhedsIndsatsTestPersonCreator InContactGroup(ContactGroupTypeCodeList contactGroupType, DateTime startDateTime, DateTime? endDateTime = null) => this;

    public IVirksomhedsIndsatsTestPersonCreator WithDefaultBorgerStamdata() => this;

    public IVirksomhedsIndsatsTestPersonCreator WithJobCenter(int jobCenterCode) => this;

    public IVirksomhedsIndsatsTestPersonCreator WithPersonCivilRegistrationStatusType(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus) => this;

    public IVirksomhedsIndsatsTestPersonCreator WithUnemploymentFund(UnemploymentFundEnum unemploymentFund, DateTime startDate, DateTime? endDate = null) => this;

    public IVirksomhedsIndsatsTestPersonCreator WithUnemploymentFund(UnemploymentFundEnum unemploymentFund) => this;

    public IVirksomhedsIndsatsTestPersonCreator WithUnemploymentFund(string unemploymentFundCode, DateTime startDate, DateTime? endDate) => this;
}