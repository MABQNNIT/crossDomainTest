#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Match.CodeLists;
using Star.Match.CodeLists;
using Star.EksterneData.CodeLists;
using Star.EksterneData.CodeLists;
using Star.Match.CodeLists;
using Star.Match.CodeLists;
using Star.EksterneData.CodeLists;
using Star.Match.CodeLists;
using Star.Match.ClientApi.V1.Jobannonce;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobannonceV1Facade : ServiceFacadeBase<JobannonceClient>
    {
        private readonly IMatchDefaultDataProvider _defaultDataProvider;
        private readonly IMatchEndpointProvider _endpointProvider;

        public JobannonceV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IMatchDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IMatchEndpointProvider>();
        }

        public async Task<GetJobAdSearchResponseDto> GetJobAds(GetJobAdSearchRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.GetJobAdsAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<GetJobAdSearchResponseDto> GetJobAds(Action<GetJobAdSearchRequestDtoWrapper>? action = null)
        {
            GetJobAdSearchRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetJobAdsInJobannonceV1Facade();
            action?.Invoke(input);
            GetJobAdSearchRequestDto body = input.Build();

            return await GetJobAds(body);
        }

        public class GetJobAdSearchRequestDtoWrapper
        {
             public int PageNumber { get; set; }
             public int ResultsPerPage { get; set; }
             public string SearchString { get; set; }
             public Boolean RemoveFillerWords { get; set; }
             public SortTypeCodeList SortValue { get; set; }
             public ICollection<string> IdsToExclude { get; set; }
             public AnkiroSearchCodeList HotJob { get; set; }
             public int? WorkHourMin { get; set; }
             public int? WorkHourMax { get; set; }
             public ICollection<RegionTypeCodeList> RegionTypes { get; set; }
             public ICollection<string> CountryCodes { get; set; }
             public ICollection<PostalDistrictTypeCodeList> PostalCodes { get; set; }
             public ICollection<string> OccupationAreaIds { get; set; }
             public ICollection<string> OccupationGroupIds { get; set; }
             public ICollection<string> ConceptUrisDa { get; set; }
             public ICollection<Guid> AliasIdentifiers { get; set; }
             public AnkiroSearchCodeList EmploymentType { get; set; }
             public AnkiroSearchCodeList ParttimeJob { get; set; }
             public JobAnnouncementTypeCodeList? JobAnnouncementType { get; set; }
             public DistanceSearchDto DistanceSearch { get; set; }
             public AnkiroSearchProfileTypeCodeList SearchProfileType { get; set; }
             public AnkiroSearchCodeList WorkPlaceStatic { get; set; }

             public GetJobAdSearchRequestDto Build()
             {
                 return new GetJobAdSearchRequestDto(DistanceSearch, AliasIdentifiers, OccupationAreaIds, ConceptUrisDa, ParttimeJob, OccupationGroupIds, WorkPlaceStatic, RemoveFillerWords, WorkHourMax, HotJob, JobAnnouncementType, CountryCodes, WorkHourMin, PostalCodes, RegionTypes, ResultsPerPage, PageNumber, SearchProfileType, SearchString, SortValue, EmploymentType, IdsToExclude);
             }
        }

        public async Task<GetJobAdsCountResponseDto> GetJobAdsCount(int pageNumber, int resultsPerPage, string searchString, Boolean removeFillerWords, SortTypeCodeList sortValue, IEnumerable<string> idsToExclude, AnkiroSearchCodeList hotJob, int? workHourMin, int? workHourMax, IEnumerable<RegionTypeCodeList> regionTypes, IEnumerable<string> countryCodes, IEnumerable<PostalDistrictTypeCodeList> postalCodes, IEnumerable<string> occupationAreaIds, IEnumerable<string> occupationGroupIds, IEnumerable<string> conceptUrisDa, IEnumerable<Guid> aliasIdentifiers, AnkiroSearchCodeList employmentType, AnkiroSearchCodeList parttimeJob, JobAnnouncementTypeCodeList? jobAnnouncementType, double longitude, double latitude, double searchInGeoDistance, AnkiroSearchProfileTypeCodeList searchProfileType, AnkiroSearchCodeList workPlaceStatic)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdsCountAsync(pageNumber, resultsPerPage, searchString, removeFillerWords, sortValue, idsToExclude, hotJob, workHourMin, workHourMax, regionTypes, countryCodes, postalCodes, occupationAreaIds, occupationGroupIds, conceptUrisDa, aliasIdentifiers, employmentType, parttimeJob, jobAnnouncementType, longitude, latitude, searchInGeoDistance, searchProfileType, workPlaceStatic, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAdSearchResponseDto> GetJobAdsElastic(GetJobAdSearchRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.GetJobAdsElasticAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<GetJobAdSearchResponseDto> GetJobAdsElastic(Action<GetJobAdSearchRequestDtoWrapper>? action = null)
        {
            GetJobAdSearchRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetJobAdsElasticInJobannonceV1Facade();
            action?.Invoke(input);
            GetJobAdSearchRequestDto body = input.Build();

            return await GetJobAdsElastic(body);
        }

        public async Task<GetJobAdUrlDto> GetJobAdUrl(string jobAdExternalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdUrlAsync(jobAdExternalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetTypeaheadSuggestionsResponseDto> GetTypeaheadSuggestions(string searchText, int maxSuggestions, AnkiroSearchProfileTypeCodeList searchProfileType)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetTypeaheadSuggestionsAsync(searchText, maxSuggestions, searchProfileType, activeOrganisation, requestUserMetadata));
        }

        protected override JobannonceClient GetServiceClient(HttpClient httpClient) => new JobannonceClient(httpClient);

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
