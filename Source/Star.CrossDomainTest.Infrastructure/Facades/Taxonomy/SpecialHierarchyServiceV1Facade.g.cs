#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Taxonomy.CodeLists;
using Star.Taxonomy.CodeLists;
using Star.Taxonomy.Esco.Services.ClientApi.V1.SpecialHierarchyService;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class SpecialHierarchyServiceV1Facade : ServiceFacadeBase<SpecialHierarchyServiceClient>
    {
        private readonly ITaxonomyDefaultDataProvider _defaultDataProvider;
        private readonly ITaxonomyEndpointProvider _endpointProvider;

        public SpecialHierarchyServiceV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<ITaxonomyDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<ITaxonomyEndpointProvider>();
        }

        public async Task<GetSpecialEscoStarHierarkiResponseDto> GetSpecialEscoStarHierarchy(int hierarkiType)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSpecialEscoStarHierarchyAsync(hierarkiType, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSpecialEscoStarHierarkiResponseDto> GetSpecialEscoStarHierarkiWithElementId(int hierarkiType, string hierarkielementId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSpecialEscoStarHierarkiWithElementIdAsync(hierarkiType, hierarkielementId, activeOrganisation, requestUserMetadata));
        }

        protected override SpecialHierarchyServiceClient GetServiceClient(HttpClient httpClient) => new SpecialHierarchyServiceClient(httpClient);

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
