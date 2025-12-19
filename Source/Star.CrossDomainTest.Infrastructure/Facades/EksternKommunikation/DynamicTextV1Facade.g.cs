#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.EksternKommunikation.ClientApi.V1.DynamicText;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class DynamicTextV1Facade : ServiceFacadeBase<DynamicTextClient>
    {
        private readonly IEksternKommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IEksternKommunikationEndpointProvider _endpointProvider;

        public DynamicTextV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksternKommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksternKommunikationEndpointProvider>();
        }

        public async Task<Guid> CreateText(CreateDynamicTextDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateTextAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateText(Action<CreateDynamicTextDtoWrapper>? action = null)
        {
            CreateDynamicTextDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateTextInDynamicTextV1Facade();
            action?.Invoke(input);
            CreateDynamicTextDto body = input.Build();

            return await CreateText(body);
        }

        public class CreateDynamicTextDtoWrapper
        {
             public string Text { get; set; }
             public string DisplayText { get; set; }
             public Guid? GroupExternalIdentifier { get; set; }

             public CreateDynamicTextDto Build()
             {
                 return new CreateDynamicTextDto(DisplayText, GroupExternalIdentifier, Text);
             }
        }

        public async Task DeleteText(Guid externalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteTextAsync(externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<ICollection<GetDynamicTextGroupDto>> GetAllGroups()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAllGroupsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<ICollection<string>> GetReplacementKeys()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetReplacementKeysAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetDynamicTextDto> GetText(Guid externalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetTextAsync(externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<ICollection<GetDynamicTextDto>> GetTexts(Guid? externalGroupIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetTextsAsync(externalGroupIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateText(string externalIdentifier, UpdateDynamicTextDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateTextAsync(externalIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateText(string externalIdentifier, Action<UpdateDynamicTextDtoWrapper>? action = null)
        {
            UpdateDynamicTextDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateTextInDynamicTextV1Facade();
            action?.Invoke(input);
            UpdateDynamicTextDto body = input.Build();

            await UpdateText(externalIdentifier, body);
        }

        public class UpdateDynamicTextDtoWrapper
        {
             public Guid ExternalIdentifier { get; set; }
             public string Text { get; set; }
             public string DisplayText { get; set; }
             public Guid? GroupExternalIdentifier { get; set; }

             public UpdateDynamicTextDto Build()
             {
                 return new UpdateDynamicTextDto(DisplayText, ExternalIdentifier, GroupExternalIdentifier, Text);
             }
        }

        protected override DynamicTextClient GetServiceClient(HttpClient httpClient) => new DynamicTextClient(httpClient);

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
