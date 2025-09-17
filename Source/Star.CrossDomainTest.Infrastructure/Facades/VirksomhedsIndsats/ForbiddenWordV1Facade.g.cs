#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.VirksomhedsIndsats.ClientApi.V1.ForbiddenWord;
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
    public partial class ForbiddenWordV1Facade : ServiceFacadeBase<ForbiddenWordClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public ForbiddenWordV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<CreateForbiddenWordResponseDto> CreateForbiddenWord(CreateForbiddenWordRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateForbiddenWordAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateForbiddenWordResponseDto> CreateForbiddenWord(Action<CreateForbiddenWordRequestDtoWrapper>? action = null)
        {
            CreateForbiddenWordRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateForbiddenWordInForbiddenWordV1Facade();
            action?.Invoke(input);
            CreateForbiddenWordRequestDto body = input.Build();

            return await CreateForbiddenWord(body);
        }

        public class CreateForbiddenWordRequestDtoWrapper
        {
             public ForbiddenWordSetDto ForbiddenWord { get; set; }
             public Guid? Id { get; set; }

             public CreateForbiddenWordRequestDto Build()
             {
                 return new CreateForbiddenWordRequestDto(ForbiddenWord, Id);
             }
        }

        public async Task DeleteForbiddenWord(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteForbiddenWordAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetForbiddenWordResponseDto> GetForbiddenWord(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetForbiddenWordAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetForbiddenWordsResponseDto> GetForbiddenWords()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetForbiddenWordsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateForbiddenWord(Guid id, UpdateForbiddenWordRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateForbiddenWordAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateForbiddenWord(Guid id, Action<UpdateForbiddenWordRequestDtoWrapper>? action = null)
        {
            UpdateForbiddenWordRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateForbiddenWordInForbiddenWordV1Facade();
            action?.Invoke(input);
            UpdateForbiddenWordRequestDto body = input.Build();

            await UpdateForbiddenWord(id, body);
        }

        public class UpdateForbiddenWordRequestDtoWrapper
        {
             public ForbiddenWordSetDto ForbiddenWord { get; set; }

             public UpdateForbiddenWordRequestDto Build()
             {
                 return new UpdateForbiddenWordRequestDto(ForbiddenWord);
             }
        }

        protected override ForbiddenWordClient GetServiceClient(HttpClient httpClient) => new ForbiddenWordClient(httpClient);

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
