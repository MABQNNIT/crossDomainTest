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
using Star.Taxonomy.Esco.Services.ClientApi.V1.EscoStar;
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
    public partial class EscoStarV1Facade : ServiceFacadeBase<EscoStarClient>
    {
        private readonly ITaxonomyDefaultDataProvider _defaultDataProvider;
        private readonly ITaxonomyEndpointProvider _endpointProvider;

        public EscoStarV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<ITaxonomyDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<ITaxonomyEndpointProvider>();
        }

        public async Task<CreateAliasResponseDto> CreateAlias(CreateAliasRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateAliasAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateAliasResponseDto> CreateAlias(Action<CreateAliasRequestDtoWrapper>? action = null)
        {
            CreateAliasRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAliasInEscoStarV1Facade();
            action?.Invoke(input);
            CreateAliasRequestDto body = input.Build();

            return await CreateAlias(body);
        }

        public class CreateAliasRequestDtoWrapper
        {
             public CreateAliasDto Alias { get; set; }

             public CreateAliasRequestDto Build()
             {
                 return new CreateAliasRequestDto(Alias);
             }
        }

        public async Task<CreateOccupationResponseDto> CreateOccupation(CreateOccupationRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateOccupationAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateOccupationResponseDto> CreateOccupation(Action<CreateOccupationRequestDtoWrapper>? action = null)
        {
            CreateOccupationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateOccupationInEscoStarV1Facade();
            action?.Invoke(input);
            CreateOccupationRequestDto body = input.Build();

            return await CreateOccupation(body);
        }

        public class CreateOccupationRequestDtoWrapper
        {
             public CreateOccupationDto Occupation { get; set; }

             public CreateOccupationRequestDto Build()
             {
                 return new CreateOccupationRequestDto(Occupation);
             }
        }

        public async Task<GetDiscoAms08ConceptUriMappingResponseDto> GetDiscoAms08ConceptUriMapping(int discoAms08Id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetDiscoAms08ConceptUriMappingAsync(discoAms08Id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetDiscoAms08ConceptUriMappingsResponseDto> GetDiscoAms08ConceptUriMappings()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetDiscoAms08ConceptUriMappingsAsync(activeOrganisation, requestUserMetadata));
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

        public async Task<GetSpecialEscoStarHierarkiResponseDto> GetSpecialEscoStarHierarki(int hierarkiType)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSpecialEscoStarHierarkiAsync(hierarkiType, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSpecialEscoStarHierarkiResponseDto> GetSpecialEscoStarHierarkiWithElementId(int hierarkiType, string hierarkielementId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSpecialEscoStarHierarkiWithElementIdAsync(hierarkiType, hierarkielementId, activeOrganisation, requestUserMetadata));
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
            UpdateAliasRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAliasInEscoStarV1Facade();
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

        public async Task UpdateOccupation(UpdateOccupationRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateOccupationAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateOccupation(Action<UpdateOccupationRequestDtoWrapper>? action = null)
        {
            UpdateOccupationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateOccupationInEscoStarV1Facade();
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
