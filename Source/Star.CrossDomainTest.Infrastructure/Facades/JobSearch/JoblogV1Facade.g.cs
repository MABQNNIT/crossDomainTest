#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.ClientApi.V1.Joblog;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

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

        public async Task<Guid> CreateJoblogDocument(Guid joblogIdentifier, CreateJoblogDocumentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateJoblogDocumentAsync(civilRegistrationIdentifier, joblogIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateJoblogDocument(Guid joblogIdentifier, Action<CreateJoblogDocumentRequestDtoWrapper>? action = null)
        {
            CreateJoblogDocumentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJoblogDocumentInJoblogV1Facade();
            action?.Invoke(input);
            CreateJoblogDocumentRequestDto body = input.Build();

            return await CreateJoblogDocument(joblogIdentifier, body);
        }

        public class CreateJoblogDocumentRequestDtoWrapper
        {
             public string DocumentTitle { get; set; }
             public JoblogDokumentTypeCodeList JoblogDocumentType { get; set; }
             public DokumentStatusTypeCodeList DocumentStatusType { get; set; }
             public DokumentTypeCodeList DocumentExtensionType { get; set; }
             public Byte[] JoblogDocument { get; set; }

             public CreateJoblogDocumentRequestDto Build()
             {
                 return new CreateJoblogDocumentRequestDto(DocumentTitle, JoblogDocument, DocumentExtensionType, DocumentStatusType, JoblogDocumentType);
             }
        }

        public async Task<Guid> CreateJoblogOtherEntry(CreateJoblogOtherEntryRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateJoblogOtherEntryAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateJoblogOtherEntry(Action<CreateJoblogOtherEntryRequestDtoWrapper>? action = null)
        {
            CreateJoblogOtherEntryRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJoblogOtherEntryInJoblogV1Facade();
            action?.Invoke(input);
            CreateJoblogOtherEntryRequestDto body = input.Build();

            return await CreateJoblogOtherEntry(body);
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

        public async Task DeleteJoblog(Guid joblogIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteJoblogAsync(civilRegistrationIdentifier, joblogIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteJoblogDocument(Guid dokumentIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteJoblogDocumentAsync(civilRegistrationIdentifier, dokumentIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteJoblogOtherEntry(Guid joblogIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteJoblogOtherEntryAsync(civilRegistrationIdentifier, joblogIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetJoblogEntryResponseDto> GetEntries(DateTime? fraDato, DateTime? tilDato, IEnumerable<JobsoegningsstatusTypeCodeList> jobsoegningsstatuser, Boolean? andenlogning, JoblogStatusTypeCodeList? joblogStatus, string soege)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEntriesAsync(civilRegistrationIdentifier, fraDato, tilDato, jobsoegningsstatuser, andenlogning, joblogStatus, soege, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetHistoryJoblogResponseDto> GetEntriesHistory()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEntriesHistoryAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJoblogDocumentResponseDto> GetJoblogDocument(Guid dokumentIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJoblogDocumentAsync(civilRegistrationIdentifier, dokumentIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobSearchEntryResponseDto> GetJoblogJobsearch(Guid joblogIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJoblogJobsearchAsync(civilRegistrationIdentifier, joblogIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetMaximalDistanceInKmResponseDto> GetJoblogMaximumDistanceInKm(DateTime? fraTidspunkt)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJoblogMaximumDistanceInKmAsync(civilRegistrationIdentifier, fraTidspunkt, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJoblogOtherEntryResponseDto> GetJoblogOtherEntry(Guid joblogIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJoblogOtherEntryAsync(civilRegistrationIdentifier, joblogIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJoblogPersonsResponseDto> GetJoblogPersons(JoblogPersonsFilterRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.GetJoblogPersonsAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<GetJoblogPersonsResponseDto> GetJoblogPersons(Action<JoblogPersonsFilterRequestDtoWrapper>? action = null)
        {
            JoblogPersonsFilterRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetJoblogPersonsInJoblogV1Facade();
            action?.Invoke(input);
            JoblogPersonsFilterRequestDto body = input.Build();

            return await GetJoblogPersons(body);
        }

        public class JoblogPersonsFilterRequestDtoWrapper
        {
             public DateTime StartDate { get; set; }
             public DateTime EndDate { get; set; }
             public ICollection<JoblogMaalgruppeTypeCodeList> TargetGroups { get; set; }
             public int? MinActiveJoblogs { get; set; }
             public int? MaxActiveJoblogs { get; set; }
             public int? MinZipCodes { get; set; }
             public int? MaxZipCodes { get; set; }
             public int? MinDaysWithJoblogRequired { get; set; }
             public int? MaxDaysWithJoblogRequired { get; set; }
             public int? UnemploymentFundBranchCode { get; set; }
             public ICollection<KendsskabTilJobTypeCodeList> JobApplicationSourceTypes { get; set; }
             public int? MaxJobApplications { get; set; }
             public int? MaxJobCvs { get; set; }
             public PagingOptionsDto PagingOptions { get; set; }
             public JoblogTravelTimeFilterDto TravelTime { get; set; }
             public JoblogDistanceFilterDto Distance { get; set; }

             public JoblogPersonsFilterRequestDto Build()
             {
                 return new JoblogPersonsFilterRequestDto(Distance, UnemploymentFundBranchCode, TargetGroups, JobApplicationSourceTypes, MaxActiveJoblogs, MaxJobApplications, MaxZipCodes, MaxDaysWithJoblogRequired, MaxJobCvs, MinActiveJoblogs, MinZipCodes, MinDaysWithJoblogRequired, TravelTime, PagingOptions, EndDate, StartDate);
             }
        }

        public async Task<GetOccupationFromJobSearchResponseDto> GetOccupationsFromJobSearchEntries(DateTime? fromDate)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetOccupationsFromJobSearchEntriesAsync(civilRegistrationIdentifier, fromDate, activeOrganisation, requestUserMetadata));
        }

        public async Task SetJobSearchEntryJobSearchStatus(Guid joblogIdentifier, SetJobSearchEntryJobSearchStatusRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SetJobSearchEntryJobSearchStatusAsync(civilRegistrationIdentifier, joblogIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SetJobSearchEntryJobSearchStatus(Guid joblogIdentifier, Action<SetJobSearchEntryJobSearchStatusRequestDtoWrapper>? action = null)
        {
            SetJobSearchEntryJobSearchStatusRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSetJobSearchEntryJobSearchStatusInJoblogV1Facade();
            action?.Invoke(input);
            SetJobSearchEntryJobSearchStatusRequestDto body = input.Build();

            await SetJobSearchEntryJobSearchStatus(joblogIdentifier, body);
        }

        public class SetJobSearchEntryJobSearchStatusRequestDtoWrapper
        {
             public JobsoegningsstatusTypeCodeList JobSearchEntryStatus { get; set; }

             public SetJobSearchEntryJobSearchStatusRequestDto Build()
             {
                 return new SetJobSearchEntryJobSearchStatusRequestDto(JobSearchEntryStatus);
             }
        }

        public async Task SetJobSearchEntryStatus(Guid joblogIdentifier, SetJobSearchEntryStatusRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SetJobSearchEntryStatusAsync(civilRegistrationIdentifier, joblogIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SetJobSearchEntryStatus(Guid joblogIdentifier, Action<SetJobSearchEntryStatusRequestDtoWrapper>? action = null)
        {
            SetJobSearchEntryStatusRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSetJobSearchEntryStatusInJoblogV1Facade();
            action?.Invoke(input);
            SetJobSearchEntryStatusRequestDto body = input.Build();

            await SetJobSearchEntryStatus(joblogIdentifier, body);
        }

        public class SetJobSearchEntryStatusRequestDtoWrapper
        {
             public JoblogStatusTypeCodeList Status { get; set; }

             public SetJobSearchEntryStatusRequestDto Build()
             {
                 return new SetJobSearchEntryStatusRequestDto(Status);
             }
        }

        public async Task SetOtherEntryStatus(Guid joblogIdentifier, SetOtherEntryStatusRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SetOtherEntryStatusAsync(civilRegistrationIdentifier, joblogIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SetOtherEntryStatus(Guid joblogIdentifier, Action<SetOtherEntryStatusRequestDtoWrapper>? action = null)
        {
            SetOtherEntryStatusRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSetOtherEntryStatusInJoblogV1Facade();
            action?.Invoke(input);
            SetOtherEntryStatusRequestDto body = input.Build();

            await SetOtherEntryStatus(joblogIdentifier, body);
        }

        public class SetOtherEntryStatusRequestDtoWrapper
        {
             public JoblogStatusTypeCodeList OtherEntryStatus { get; set; }

             public SetOtherEntryStatusRequestDto Build()
             {
                 return new SetOtherEntryStatusRequestDto(OtherEntryStatus);
             }
        }

        public async Task UpdateJoblog(Guid joblogIdentifier, UpdateJoblogEntryRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJoblogAsync(civilRegistrationIdentifier, joblogIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJoblog(Guid joblogIdentifier, Action<UpdateJoblogEntryRequestDtoWrapper>? action = null)
        {
            UpdateJoblogEntryRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJoblogInJoblogV1Facade();
            action?.Invoke(input);
            UpdateJoblogEntryRequestDto body = input.Build();

            await UpdateJoblog(joblogIdentifier, body);
        }

        public class UpdateJoblogEntryRequestDtoWrapper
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

             public UpdateJoblogEntryRequestDto Build()
             {
                 return new UpdateJoblogEntryRequestDto(CompanyAddressStreet, LastModifiedDate, SubmissionDate, TypeOfSubmission, TypeOfSubmissionDescription, SubmissionDeadlineDate, WeeklyWorkTimeType, JobSearchEntryCitizenStatusType, CompanyTown, CompanyEmail, GeoCoordinates, JobnetJobPosting, JobPostingURL, JobSearchStatusType, JobApplicationSource, Comment, CompanyContactPerson, CompanyCountry, CreatedDate, CompanyPostCode, CompanyPhone, HoursPerWeek, Title, CompanyName, CompanyArea);
             }
        }

        public async Task UpdateJoblogDocument(Guid dokumentIdentifier, UpdateJoblogDocumentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJoblogDocumentAsync(civilRegistrationIdentifier, dokumentIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJoblogDocument(Guid dokumentIdentifier, Action<UpdateJoblogDocumentRequestDtoWrapper>? action = null)
        {
            UpdateJoblogDocumentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJoblogDocumentInJoblogV1Facade();
            action?.Invoke(input);
            UpdateJoblogDocumentRequestDto body = input.Build();

            await UpdateJoblogDocument(dokumentIdentifier, body);
        }

        public class UpdateJoblogDocumentRequestDtoWrapper
        {
             public string DocumentTitle { get; set; }
             public JoblogDokumentTypeCodeList JoblogDocumentType { get; set; }
             public DokumentStatusTypeCodeList DocumentStatusType { get; set; }
             public DokumentTypeCodeList DocumentExtensionType { get; set; }
             public Byte[] JoblogDocument { get; set; }

             public UpdateJoblogDocumentRequestDto Build()
             {
                 return new UpdateJoblogDocumentRequestDto(DocumentTitle, JoblogDocument, DocumentExtensionType, DocumentStatusType, JoblogDocumentType);
             }
        }

        public async Task UpdateJoblogOtherEntry(Guid joblogIdentifier, UpdateJoblogOtherEntryRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJoblogOtherEntryAsync(civilRegistrationIdentifier, joblogIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJoblogOtherEntry(Guid joblogIdentifier, Action<UpdateJoblogOtherEntryRequestDtoWrapper>? action = null)
        {
            UpdateJoblogOtherEntryRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJoblogOtherEntryInJoblogV1Facade();
            action?.Invoke(input);
            UpdateJoblogOtherEntryRequestDto body = input.Build();

            await UpdateJoblogOtherEntry(joblogIdentifier, body);
        }

        public class UpdateJoblogOtherEntryRequestDtoWrapper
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

             public UpdateJoblogOtherEntryRequestDto Build()
             {
                 return new UpdateJoblogOtherEntryRequestDto(CompanyAddressStreet, LastModifiedDate, OtherEntryType, JobSearchEntryCitizenStatusType, CompanyTown, CompanyEmail, GeoCoordinates, Comment, CompanyContactPerson, CompanyCountry, CreatedDate, CompanyPostCode, CompanyPhone, Title, CompanyName);
             }
        }

        protected override JoblogClient GetServiceClient(HttpClient httpClient) => new JoblogClient(httpClient);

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
