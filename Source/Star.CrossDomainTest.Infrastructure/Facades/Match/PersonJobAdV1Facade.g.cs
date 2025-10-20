#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.EksterneData.CodeLists;
using Star.EksterneData.CodeLists;
using Star.EksterneData.CodeLists;
using Star.Match.CodeLists;
using Star.Match.CodeLists;
using Star.Match.ClientApi.V1.PersonJobAd;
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
    public partial class PersonJobAdV1Facade : ServiceFacadeBase<PersonJobAdClient>
    {
        private readonly IMatchDefaultDataProvider _defaultDataProvider;
        private readonly IMatchEndpointProvider _endpointProvider;

        public PersonJobAdV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IMatchDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IMatchEndpointProvider>();
        }

        public async Task CreateFavoriteJobAd(CreateFavoriteJobAdDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateFavoriteJobAdAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateFavoriteJobAd(Action<CreateFavoriteJobAdDtoWrapper>? action = null)
        {
            CreateFavoriteJobAdDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateFavoriteJobAdInPersonJobAdV1Facade();
            action?.Invoke(input);
            CreateFavoriteJobAdDto body = input.Build();

            await CreateFavoriteJobAd(body);
        }

        public class CreateFavoriteJobAdDtoWrapper
        {
             public string JobAdId { get; set; }

             public CreateFavoriteJobAdDto Build()
             {
                 return new CreateFavoriteJobAdDto(JobAdId);
             }
        }

        public async Task CreateViewedJobAd(CreateViewedJobAdDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateViewedJobAdAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateViewedJobAd(Action<CreateViewedJobAdDtoWrapper>? action = null)
        {
            CreateViewedJobAdDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateViewedJobAdInPersonJobAdV1Facade();
            action?.Invoke(input);
            CreateViewedJobAdDto body = input.Build();

            await CreateViewedJobAd(body);
        }

        public class CreateViewedJobAdDtoWrapper
        {
             public string JobAdIdentifier { get; set; }

             public CreateViewedJobAdDto Build()
             {
                 return new CreateViewedJobAdDto(JobAdIdentifier);
             }
        }

        public async Task DeleteFavoriteJobAd(DeleteFavoriteJobAdDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteFavoriteJobAdAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task DeleteFavoriteJobAd(Action<DeleteFavoriteJobAdDtoWrapper>? action = null)
        {
            DeleteFavoriteJobAdDtoWrapper input = _defaultDataProvider.GetDefaultDataForDeleteFavoriteJobAdInPersonJobAdV1Facade();
            action?.Invoke(input);
            DeleteFavoriteJobAdDto body = input.Build();

            await DeleteFavoriteJobAd(body);
        }

        public class DeleteFavoriteJobAdDtoWrapper
        {
             public string JobAdId { get; set; }

             public DeleteFavoriteJobAdDto Build()
             {
                 return new DeleteFavoriteJobAdDto(JobAdId);
             }
        }

        public async Task<GetFavoriteJobAdsResponseDto> GetFavoriteJobAds()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetFavoriteJobAdsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetViewedJobAdsResponseDto> GetViewedJobAds()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetViewedJobAdsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override PersonJobAdClient GetServiceClient(HttpClient httpClient) => new PersonJobAdClient(httpClient);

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
