#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Match.ClientApi.Shared;
using Star.Match.ClientApi.V1.Jobannonce;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;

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
             public int Offset { get; set; }
             public int Count { get; set; }
             public string SearchString { get; set; }
             public SortTypeCodeList SortValue { get; set; }
             public ICollection<string> IdsToExclude { get; set; }
             public AnkiroSearchCodeList HotJob { get; set; }
             public int? WorkHourMin { get; set; }
             public int? WorkHourMax { get; set; }
             public ICollection<RegionTypeCodeList> Regions { get; set; }
             public ICollection<int> Countries { get; set; }
             public ICollection<PostalDistrictTypeCodeList> PostalCodes { get; set; }
             public ICollection<string> OccupationAreas { get; set; }
             public ICollection<string> OccupationGroups { get; set; }
             public ICollection<string> Occupations { get; set; }
             public ICollection<string> AliasIdentifiers { get; set; }
             public AnkiroSearchCodeList EmploymentType { get; set; }
             public AnkiroSearchCodeList WorkHours { get; set; }
             public ICollection<JobTypeCodeList> JobAnnouncementType { get; set; }
             public AnkiroSearchCodeList Handicap { get; set; }
             public DistanceSearchDto DistanceSearch { get; set; }
             public AnkiroSearchProfileTypeCodeList SearchProfile { get; set; }
             public Boolean SearchWithSimilarOccupations { get; set; }
             public Boolean WorkPlaceNotStatic { get; set; }

             public GetJobAdSearchRequestDto Build()
             {
                 return new GetJobAdSearchRequestDto(DistanceSearch, AliasIdentifiers, OccupationAreas, Occupations, WorkHours, OccupationGroups, Handicap, WorkHourMax, HotJob, WorkPlaceNotStatic, JobAnnouncementType, Countries, WorkHourMin, PostalCodes, Regions, Count, Offset, SearchProfile, SearchString, SearchWithSimilarOccupations, SortValue, EmploymentType, IdsToExclude);
             }
        }

        public async Task<GetJobAdUrlDto> GetJobAdUrl(string jobAdExternalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdUrlAsync(jobAdExternalIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override JobannonceClient GetServiceClient(HttpClient httpClient) => new JobannonceClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.Actor.Authority.OrganisationCode, (OrganisationTypeCodeList)securityContext.Actor.Authority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.GetOriginalActor().Authority.OrganisationCode, (OrganisationTypeCodeList)securityContext.GetOriginalActor().Authority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto((RequestUserTypeCodeList)securityContext.Actor.Caller.CallerType, securityContext.Actor.Caller.Email, securityContext.Actor.Caller.Identifier, securityContext.Actor.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
