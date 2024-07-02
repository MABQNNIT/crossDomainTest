#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.Shared;
using Star.JobSearch.ClientApi.V1.Joblog;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JoblogV1Facade : ServiceFacadeBase<JoblogClient>
    {
        private readonly IJobSearchDefaultDataProvider _defaultDataProvider;
        private readonly IJobSearchEndpointProvider _endpointProvider;

        public JoblogV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IJobSearchDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IJobSearchEndpointProvider>();
        }

        public async Task<Guid> CreateAndenLogning(CreateJoblogOtherEntryRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateAndenLogningAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateAndenLogning(Action<CreateJoblogOtherEntryRequestDtoWrapper>? action = null)
        {
            CreateJoblogOtherEntryRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAndenLogningInJoblogV1Facade();
            action?.Invoke(input);
            CreateJoblogOtherEntryRequestDto body = input.Build();

            return await CreateAndenLogning(body);
        }

        public class CreateJoblogOtherEntryRequestDtoWrapper
        {
             public DateTime CreatedDate { get; set; }
             public DateTime LastModifiedDate { get; set; }
             public string Title { get; set; }
             public string CompanyName { get; set; }
             public string CompanyAddressStreet { get; set; }
             public string CompanyPostCode { get; set; }
             public string CompanyTown { get; set; }
             public string CompanyCountry { get; set; }
             public string CompanyContactPerson { get; set; }
             public string CompanyPhone { get; set; }
             public string CompanyEmail { get; set; }
             public string Comment { get; set; }
             public GeoCoordinateDto GeoCoordinates { get; set; }
             public JoblogStatusTypeCodeList JobSearchEntryCitizenStatusType { get; set; }
             public AndenlogningTypeCodeList? OtherEntryType { get; set; }

             public CreateJoblogOtherEntryRequestDto Build()
             {
                 return new CreateJoblogOtherEntryRequestDto(CompanyAddressStreet, LastModifiedDate, OtherEntryType, JobSearchEntryCitizenStatusType, CompanyTown, CompanyEmail, GeoCoordinates, Comment, CompanyContactPerson, CompanyCountry, CreatedDate, CompanyPostCode, CompanyPhone, Title, CompanyName);
             }
        }

        public async Task<Guid> CreateJoblog(CreateJoblogEntryRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateJoblogAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateJoblog(Action<CreateJoblogEntryRequestDtoWrapper>? action = null)
        {
            CreateJoblogEntryRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJoblogInJoblogV1Facade();
            action?.Invoke(input);
            CreateJoblogEntryRequestDto body = input.Build();

            return await CreateJoblog(body);
        }

        public class CreateJoblogEntryRequestDtoWrapper
        {
             public DateTime CreatedDate { get; set; }
             public DateTime LastModifiedDate { get; set; }
             public string Title { get; set; }
             public string CompanyName { get; set; }
             public string CompanyAddressStreet { get; set; }
             public string CompanyPostCode { get; set; }
             public string CompanyTown { get; set; }
             public string CompanyCountry { get; set; }
             public string CompanyContactPerson { get; set; }
             public string CompanyPhone { get; set; }
             public string CompanyEmail { get; set; }
             public string Comment { get; set; }
             public GeoCoordinateDto GeoCoordinates { get; set; }
             public JoblogStatusTypeCodeList JobSearchEntryCitizenStatusType { get; set; }
             public JobsoegningsstatusTypeCodeList JobSearchStatusType { get; set; }
             public AnsoegningsomraadeTypeCodeList? CompanyArea { get; set; }
             public string JobnetJobPosting { get; set; }
             public KendsskabTilJobTypeCodeList? JobApplicationSource { get; set; }
             public AnsoegelsesformTypeCodeList? TypeOfSubmission { get; set; }
             public string TypeOfSubmissionDescription { get; set; }
             public DateTime? SubmissionDate { get; set; }
             public DateTime? SubmissionDeadlineDate { get; set; }
             public JobConditionTypeCodeList? WeeklyWorkTimeType { get; set; }
             public int? HoursPerWeek { get; set; }
             public string JobPostingURL { get; set; }

             public CreateJoblogEntryRequestDto Build()
             {
                 return new CreateJoblogEntryRequestDto(CompanyAddressStreet, LastModifiedDate, SubmissionDate, TypeOfSubmission, TypeOfSubmissionDescription, SubmissionDeadlineDate, WeeklyWorkTimeType, JobSearchEntryCitizenStatusType, CompanyTown, CompanyEmail, GeoCoordinates, JobnetJobPosting, JobPostingURL, JobSearchStatusType, JobApplicationSource, Comment, CompanyContactPerson, CompanyCountry, CreatedDate, CompanyPostCode, CompanyPhone, HoursPerWeek, Title, CompanyName, CompanyArea);
             }
        }

        public async Task<GetJobSearchEntryResponseDto> GetJoblog(Guid joblogIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJoblogAsync(civilRegistrationIdentifier, joblogIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJoblogOtherEntryResponseDto> GetJoblogAndenLogning(Guid joblogIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJoblogAndenLogningAsync(civilRegistrationIdentifier, joblogIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override JoblogClient GetServiceClient(HttpClient httpClient) => new JoblogClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.ImpersonatedAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.ImpersonatedAuthority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.CallingAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.CallingAuthority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto((RequestUserTypeCodeList)securityContext.Caller.CallerType, securityContext.Caller.Email, securityContext.Caller.Identifier, securityContext.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
