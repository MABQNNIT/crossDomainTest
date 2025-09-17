#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Taxonomy.CodeLists;
using Star.Taxonomy.CodeLists;
using Star.Taxonomy.CodeLists;
using Star.Taxonomy.CodeLists;
using Star.Taxonomy.CodeLists;
using Star.Taxonomy.CodeLists;
using Star.Taxonomy.CodeLists;
using Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar;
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
    public partial class EscoStarV2Facade : ServiceFacadeBase<EscoStarClient>
    {
        private readonly ITaxonomyDefaultDataProvider _defaultDataProvider;
        private readonly ITaxonomyEndpointProvider _endpointProvider;

        public EscoStarV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<ITaxonomyDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<ITaxonomyEndpointProvider>();
        }

        public async Task CreateHierarchyRelation(CreateHierarchyElementRelationRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateHierarchyRelationAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateHierarchyRelation(Action<CreateHierarchyElementRelationRequestDtoWrapper>? action = null)
        {
            CreateHierarchyElementRelationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateHierarchyRelationInEscoStarV2Facade();
            action?.Invoke(input);
            CreateHierarchyElementRelationRequestDto body = input.Build();

            await CreateHierarchyRelation(body);
        }

        public class CreateHierarchyElementRelationRequestDtoWrapper
        {
             public CreateHierarchyElementRelationDto HierarchyRelation { get; set; }

             public CreateHierarchyElementRelationRequestDto Build()
             {
                 return new CreateHierarchyElementRelationRequestDto(HierarchyRelation);
             }
        }

        public async Task<GetOccupationResponseDto> GetOccupation(string conceptUri)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetOccupationAsync(conceptUri, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetOccupationsResponseDto> GetOccupations()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetOccupationsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateAlias(UpdateAliasRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAliasAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAlias(Action<UpdateAliasRequestDtoWrapper>? action = null)
        {
            UpdateAliasRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAliasInEscoStarV2Facade();
            action?.Invoke(input);
            UpdateAliasRequestDto body = input.Build();

            await UpdateAlias(body);
        }

        public class UpdateAliasRequestDtoWrapper
        {
             public UpdateAliasDto Alias { get; set; }

             public UpdateAliasRequestDto Build()
             {
                 return new UpdateAliasRequestDto(Alias);
             }
        }

        public async Task UpdateHierarchyRelation(UpdateHierarchyElementRelationRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateHierarchyRelationAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateHierarchyRelation(Action<UpdateHierarchyElementRelationRequestDtoWrapper>? action = null)
        {
            UpdateHierarchyElementRelationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateHierarchyRelationInEscoStarV2Facade();
            action?.Invoke(input);
            UpdateHierarchyElementRelationRequestDto body = input.Build();

            await UpdateHierarchyRelation(body);
        }

        public class UpdateHierarchyElementRelationRequestDtoWrapper
        {
             public UpdateHierarchyElementRelationDto HierarchyRelation { get; set; }

             public UpdateHierarchyElementRelationRequestDto Build()
             {
                 return new UpdateHierarchyElementRelationRequestDto(HierarchyRelation);
             }
        }

        public async Task UpdateOccupation(UpdateOccupationRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateOccupationAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateOccupation(Action<UpdateOccupationRequestDtoWrapper>? action = null)
        {
            UpdateOccupationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateOccupationInEscoStarV2Facade();
            action?.Invoke(input);
            UpdateOccupationRequestDto body = input.Build();

            await UpdateOccupation(body);
        }

        public class UpdateOccupationRequestDtoWrapper
        {
             public UpdateOccupationDto Occupation { get; set; }

             public UpdateOccupationRequestDto Build()
             {
                 return new UpdateOccupationRequestDto(Occupation);
             }
        }

        protected override EscoStarClient GetServiceClient(HttpClient httpClient) => new EscoStarClient(httpClient);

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
