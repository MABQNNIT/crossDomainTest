#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.JobSearch.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.EksterneData.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.VirksomhedsIndsats.ClientApi.V2.JobAd;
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
    public partial class JobAdV2Facade : ServiceFacadeBase<JobAdClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobAdV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task CloseJobAd(Guid externalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CloseJobAdAsync(externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<CreateJobAdResponseDto> CreateJobAd(CreateJobAdRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateJobAdAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateJobAdResponseDto> CreateJobAd(Action<CreateJobAdRequestDtoWrapper>? action = null)
        {
            CreateJobAdRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJobAdInJobAdV2Facade();
            action?.Invoke(input);
            CreateJobAdRequestDto body = input.Build();

            return await CreateJobAd(body);
        }

        public class CreateJobAdRequestDtoWrapper
        {
             public JobAdSetDto JobAd { get; set; }
             public Guid? Id { get; set; }

             public CreateJobAdRequestDto Build()
             {
                 return new CreateJobAdRequestDto(Id, JobAd);
             }
        }

        public async Task<CreateTicketResponseDto> CreateTicket(CreateTicketRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateTicketAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateTicketResponseDto> CreateTicket(Action<CreateTicketRequestDtoWrapper>? action = null)
        {
            CreateTicketRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateTicketInJobAdV2Facade();
            action?.Invoke(input);
            CreateTicketRequestDto body = input.Build();

            return await CreateTicket(body);
        }

        public class CreateTicketRequestDtoWrapper
        {
             public Guid JobAdId { get; set; }
             public Guid? Id { get; set; }

             public CreateTicketRequestDto Build()
             {
                 return new CreateTicketRequestDto(Id, JobAdId);
             }
        }

        public async Task DeleteJobAd(Guid externalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteJobAdAsync(externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetHistoryResponseDto> GetHistory(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetHistoryAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAdResponseDto> GetJobAd(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAdByTicketResponseDto> GetJobAdByTicket(Guid ticketId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdByTicketAsync(ticketId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetLogoResponseDto> GetLogo(Guid externalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetLogoAsync(externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetViewsResponseDto> GetViews(DateTime fromDate, string cvrNumber, string pNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetViewsAsync(fromDate, cvrNumber, pNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task IncrementViews(Guid externalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.IncrementViewsAsync(externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<SearchJobAdsResponseDto> SearchJobAds(Boolean includeOwnOnly, IEnumerable<int> responsibleAuthorityCodes, Guid? creatorExternalIdentifier, Guid? contactPersonExternalIdentifier, string cvrNumber, string pNumber, string employerName, int? municipalityCode, RegionTypeCodeList? region, IEnumerable<string> conceptUriDas, GodkendelsesstatusTypeCodeList? approvalStatus, IEnumerable<JobannonceEgenskabSoegeTypeCodeList> searchClassifications, IEnumerable<JobannonceEgenskabTypeCodeList> classifications, IEnumerable<string> countries, DateTime? publicationDateTimeFrom, DateTime? publicationDateTimeTo, DateTime? unpublicationDateTimeFrom, DateTime? unpublicationDateTimeTo, DateTime? updateDateTimeFrom, DateTime? updateDateTimeTo, string partOfExternalIdentifier, int? pageNumber, int? pageSize)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SearchJobAdsAsync(includeOwnOnly, responsibleAuthorityCodes, creatorExternalIdentifier, contactPersonExternalIdentifier, cvrNumber, pNumber, employerName, municipalityCode, region, conceptUriDas, approvalStatus, searchClassifications, classifications, countries, publicationDateTimeFrom, publicationDateTimeTo, unpublicationDateTimeFrom, unpublicationDateTimeTo, updateDateTimeFrom, updateDateTimeTo, partOfExternalIdentifier, pageNumber, pageSize, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateJobAd(Guid id, UpdateJobAdRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobAdAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobAd(Guid id, Action<UpdateJobAdRequestDtoWrapper>? action = null)
        {
            UpdateJobAdRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobAdInJobAdV2Facade();
            action?.Invoke(input);
            UpdateJobAdRequestDto body = input.Build();

            await UpdateJobAd(id, body);
        }

        public class UpdateJobAdRequestDtoWrapper
        {
             public JobAdSetDto JobAd { get; set; }

             public UpdateJobAdRequestDto Build()
             {
                 return new UpdateJobAdRequestDto(JobAd);
             }
        }

        protected override JobAdClient GetServiceClient(HttpClient httpClient) => new JobAdClient(httpClient);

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
