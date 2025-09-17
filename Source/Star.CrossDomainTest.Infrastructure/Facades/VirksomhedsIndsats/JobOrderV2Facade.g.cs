#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.VirksomhedsIndsats.ClientApi.V2.JobOrder;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobOrderV2Facade : ServiceFacadeBase<JobOrderClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobOrderV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<Guid> CreateJobOrder(CreateJobOrderRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateJobOrderAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateJobOrder(Action<CreateJobOrderRequestDtoWrapper>? action = null)
        {
            CreateJobOrderRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJobOrderInJobOrderV2Facade();
            action?.Invoke(input);
            CreateJobOrderRequestDto body = input.Build();

            return await CreateJobOrder(body);
        }

        public class CreateJobOrderRequestDtoWrapper
        {
             public string Title { get; set; }
             public string Position { get; set; }
             public string ConceptUriDa { get; set; }
             public Guid? AliasIdentifier { get; set; }
             public string JobDescription { get; set; }
             public string Comment { get; set; }
             public JobordreTypeCodeList Type { get; set; }
             public JobordrestatusTypeCodeList Status { get; set; }
             public Boolean StandingJobOrder { get; set; }
             public DateTime? ExpectedStartDate { get; set; }
             public int? Period { get; set; }
             public DateTime? ValidToDate { get; set; }
             public JobordresvarTypeCodeList? RespondType { get; set; }
             public int? MaximumNumberOfResponses { get; set; }
             public UgentligArbejdstidTypeCodeList? WeeklyWorkTimeType { get; set; }
             public ICollection<ArbejdstidsforholdTypeCodeList> WorkTimeConditions { get; set; }
             public int? HoursPerWeek { get; set; }
             public Boolean IsInternal { get; set; }
             public int? NumberOfPositions { get; set; }
             public string EmployerName { get; set; }
             public AddressDto EmployerAddress { get; set; }
             public ContactPersonDto EmployerContactPerson { get; set; }
             public AuthorityDto ResponsibleAuthority { get; set; }
             public Boolean CreatedByCompany { get; set; }
             public int? JobAdId { get; set; }
             public Boolean WantsEmailNotification { get; set; }
             public ResponsibleAuthorityDto RecruitmentCaseworker { get; set; }
             public string InternalAuthorityComment { get; set; }
             public ICollection<AuthorityDto> PrimaryAuthorities { get; set; }
             public Boolean CaseWorkerAllowed { get; set; }
             public Guid? Id { get; set; }
             public EmployerDto Employer { get; set; }

             public CreateJobOrderRequestDto Build()
             {
                 return new CreateJobOrderRequestDto(AliasIdentifier, ResponsibleAuthority, NumberOfPositions, WorkTimeConditions, ConceptUriDa, ExpectedStartDate, IsInternal, InternalAuthorityComment, JobAdId, Period, JobDescription, Id, Comment, Status, Position, RespondType, Title, Type, EmployerContactPerson, StandingJobOrder, MaximumNumberOfResponses, WantsEmailNotification, CreatedByCompany, PrimaryAuthorities, ValidToDate, HoursPerWeek, RecruitmentCaseworker, CaseWorkerAllowed, Employer, EmployerAddress, EmployerName, WeeklyWorkTimeType);
             }
        }

        public async Task<Guid> CreateJobOrderMediation(CreateJobOrderMediationRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateJobOrderMediationAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateJobOrderMediation(Action<CreateJobOrderMediationRequestDtoWrapper>? action = null)
        {
            CreateJobOrderMediationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJobOrderMediationInJobOrderV2Facade();
            action?.Invoke(input);
            CreateJobOrderMediationRequestDto body = input.Build();

            return await CreateJobOrderMediation(body);
        }

        public class CreateJobOrderMediationRequestDtoWrapper
        {
             public Guid JobOrderId { get; set; }
             public Guid? MediationId { get; set; }
             public string Description { get; set; }
             public ResponsibleAuthorityDto ResponsibleAuthority { get; set; }
             public ICollection<MediationCandidateDto> Candidates { get; set; }

             public CreateJobOrderMediationRequestDto Build()
             {
                 return new CreateJobOrderMediationRequestDto(ResponsibleAuthority, Description, MediationId, JobOrderId, Candidates);
             }
        }

        public async Task<GetCompanyJobcenterAffiliationResponseDto> GetCompanyJobcenterAffiliation(string cvrNumber, string pNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCompanyJobcenterAffiliationAsync(cvrNumber, pNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobOrderResponseDto> GetJobOrder(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobOrderAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobOrdersByTypeAndStatusResponseDto> GetJobOrdersByTypeAndStatus(JobordreTypeCodeList type, IEnumerable<JobordrestatusTypeCodeList> statuses, DateTime? updatedSince)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobOrdersByTypeAndStatusAsync(type, statuses, updatedSince, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobOrdersForCompanyResponseDto> GetJobOrdersForCompany(string cvrNumber, string pNumber, JobordreTypeCodeList type, IEnumerable<JobordrestatusTypeCodeList> statuses)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobOrdersForCompanyAsync(cvrNumber, pNumber, type, statuses, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateJobOrder(Guid id, UpdateJobOrderRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobOrderAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobOrder(Guid id, Action<UpdateJobOrderRequestDtoWrapper>? action = null)
        {
            UpdateJobOrderRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobOrderInJobOrderV2Facade();
            action?.Invoke(input);
            UpdateJobOrderRequestDto body = input.Build();

            await UpdateJobOrder(id, body);
        }

        public class UpdateJobOrderRequestDtoWrapper
        {
             public string Title { get; set; }
             public string Position { get; set; }
             public string ConceptUriDa { get; set; }
             public Guid? AliasIdentifier { get; set; }
             public string JobDescription { get; set; }
             public string Comment { get; set; }
             public JobordreTypeCodeList Type { get; set; }
             public JobordrestatusTypeCodeList Status { get; set; }
             public Boolean StandingJobOrder { get; set; }
             public DateTime? ExpectedStartDate { get; set; }
             public int? Period { get; set; }
             public DateTime? ValidToDate { get; set; }
             public JobordresvarTypeCodeList? RespondType { get; set; }
             public int? MaximumNumberOfResponses { get; set; }
             public UgentligArbejdstidTypeCodeList? WeeklyWorkTimeType { get; set; }
             public ICollection<ArbejdstidsforholdTypeCodeList> WorkTimeConditions { get; set; }
             public int? HoursPerWeek { get; set; }
             public Boolean IsInternal { get; set; }
             public int? NumberOfPositions { get; set; }
             public string EmployerName { get; set; }
             public AddressDto EmployerAddress { get; set; }
             public ContactPersonDto EmployerContactPerson { get; set; }
             public AuthorityDto ResponsibleAuthority { get; set; }
             public Boolean CreatedByCompany { get; set; }
             public int? JobAdId { get; set; }
             public Boolean WantsEmailNotification { get; set; }
             public ResponsibleAuthorityDto RecruitmentCaseworker { get; set; }
             public string InternalAuthorityComment { get; set; }
             public ICollection<AuthorityDto> PrimaryAuthorities { get; set; }
             public Boolean CaseWorkerAllowed { get; set; }
             public string CorrectionComment { get; set; }

             public UpdateJobOrderRequestDto Build()
             {
                 return new UpdateJobOrderRequestDto(AliasIdentifier, ResponsibleAuthority, NumberOfPositions, WorkTimeConditions, ConceptUriDa, ExpectedStartDate, IsInternal, InternalAuthorityComment, JobAdId, Period, JobDescription, Comment, Status, Position, RespondType, Title, Type, EmployerContactPerson, StandingJobOrder, MaximumNumberOfResponses, WantsEmailNotification, CorrectionComment, CreatedByCompany, PrimaryAuthorities, ValidToDate, HoursPerWeek, RecruitmentCaseworker, CaseWorkerAllowed, EmployerAddress, EmployerName, WeeklyWorkTimeType);
             }
        }

        public async Task UpdateJobOrderMediation(UpdateJobOrderMediationRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobOrderMediationAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobOrderMediation(Action<UpdateJobOrderMediationRequestDtoWrapper>? action = null)
        {
            UpdateJobOrderMediationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobOrderMediationInJobOrderV2Facade();
            action?.Invoke(input);
            UpdateJobOrderMediationRequestDto body = input.Build();

            await UpdateJobOrderMediation(body);
        }

        public class UpdateJobOrderMediationRequestDtoWrapper
        {
             public Guid JobOrderId { get; set; }
             public string CivilRegistrationIdentifier { get; set; }
             public FormidlingsstatusTypeCodeList MediationStatus { get; set; }
             public string CandidateComment { get; set; }
             public string CandidateUrl { get; set; }
             public string CorrectionComment { get; set; }

             public UpdateJobOrderMediationRequestDto Build()
             {
                 return new UpdateJobOrderMediationRequestDto(MediationStatus, JobOrderId, CandidateUrl, CandidateComment, CorrectionComment, CivilRegistrationIdentifier);
             }
        }

        public async Task UpdateJobOrderResponsibility(Guid id, UpdateJobOrderResponsibilityRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobOrderResponsibilityAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobOrderResponsibility(Guid id, Action<UpdateJobOrderResponsibilityRequestDtoWrapper>? action = null)
        {
            UpdateJobOrderResponsibilityRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobOrderResponsibilityInJobOrderV2Facade();
            action?.Invoke(input);
            UpdateJobOrderResponsibilityRequestDto body = input.Build();

            await UpdateJobOrderResponsibility(id, body);
        }

        public class UpdateJobOrderResponsibilityRequestDtoWrapper
        {
             public AuthorityDto ResponsibleAuthority { get; set; }
             public OvergivelsesAarsagTypeCodeList ReasonType { get; set; }

             public UpdateJobOrderResponsibilityRequestDto Build()
             {
                 return new UpdateJobOrderResponsibilityRequestDto(ResponsibleAuthority, ReasonType);
             }
        }

        public async Task UpdateJobOrderStatus(Guid id, UpdateJobOrderStatusRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobOrderStatusAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobOrderStatus(Guid id, Action<UpdateJobOrderStatusRequestDtoWrapper>? action = null)
        {
            UpdateJobOrderStatusRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobOrderStatusInJobOrderV2Facade();
            action?.Invoke(input);
            UpdateJobOrderStatusRequestDto body = input.Build();

            await UpdateJobOrderStatus(id, body);
        }

        public class UpdateJobOrderStatusRequestDtoWrapper
        {
             public JobordrestatusTypeCodeList Status { get; set; }
             public string CorrectionComment { get; set; }

             public UpdateJobOrderStatusRequestDto Build()
             {
                 return new UpdateJobOrderStatusRequestDto(Status, CorrectionComment);
             }
        }

        protected override JobOrderClient GetServiceClient(HttpClient httpClient) => new JobOrderClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.Actor.Authority.OrganisationCode, securityContext.Actor.Authority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.GetOriginalActor().Authority.OrganisationCode, securityContext.GetOriginalActor().Authority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto(securityContext.Actor.Caller.CallerType, securityContext.Actor.Caller.Email, securityContext.Actor.Caller.Identifier, securityContext.Actor.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
