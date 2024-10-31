#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Borgerindsats.ClientApi.Shared;
using Star.Borgerindsats.ClientApi.V1.Asylovergivelse;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AsylovergivelseV1Facade : ServiceFacadeBase<AsylovergivelseClient>
    {
        private readonly IBorgerindsatsDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerindsatsEndpointProvider _endpointProvider;

        public AsylovergivelseV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerindsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerindsatsEndpointProvider>();
        }

        public async Task CreateAsylovergivelse(CreateAsylovergivelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateAsylovergivelseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateAsylovergivelse(Action<CreateAsylovergivelseRequestDtoWrapper>? action = null)
        {
            CreateAsylovergivelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAsylovergivelseInAsylovergivelseV1Facade();
            action?.Invoke(input);
            CreateAsylovergivelseRequestDto body = input.Build();

            await CreateAsylovergivelse(body);
        }

        public class CreateAsylovergivelseRequestDtoWrapper
        {
             public DateTime Overgivelsesdato { get; set; }
             public DateTime? TidligCvOvergivelsesdato { get; set; }
             public DateTime? TidligKontraktOvergivelsesdato { get; set; }
             public string Overgivelseskommunekode { get; set; }

             public CreateAsylovergivelseRequestDto Build()
             {
                 return new CreateAsylovergivelseRequestDto(Overgivelsesdato, Overgivelseskommunekode, TidligCvOvergivelsesdato, TidligKontraktOvergivelsesdato);
             }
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
            CreateDynamicTextDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateTextInAsylovergivelseV1Facade();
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

        public async Task<ActionResult> DeleteText(Guid externalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.DeleteTextAsync(externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<ICollection<GetDynamicTextGroupDto>> GetAllGroups()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAllGroupsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetAsylovergivelseResponseDto> GetAsylovergivelse()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAsylovergivelseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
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

        public async Task UpdateAsylovergivelse(UpdateAsylovergivelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAsylovergivelseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAsylovergivelse(Action<UpdateAsylovergivelseRequestDtoWrapper>? action = null)
        {
            UpdateAsylovergivelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAsylovergivelseInAsylovergivelseV1Facade();
            action?.Invoke(input);
            UpdateAsylovergivelseRequestDto body = input.Build();

            await UpdateAsylovergivelse(body);
        }

        public class UpdateAsylovergivelseRequestDtoWrapper
        {
             public DateTime Overgivelsesdato { get; set; }
             public DateTime? TidligCvOvergivelsesdato { get; set; }
             public DateTime? TidligKontraktOvergivelsesdato { get; set; }
             public string Overgivelseskommunekode { get; set; }
             public string Kommentar { get; set; }

             public UpdateAsylovergivelseRequestDto Build()
             {
                 return new UpdateAsylovergivelseRequestDto(Kommentar, Overgivelsesdato, Overgivelseskommunekode, TidligCvOvergivelsesdato, TidligKontraktOvergivelsesdato);
             }
        }

        public async Task<ActionResult> UpdateText(string externalIdentifier, UpdateDynamicTextDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.UpdateTextAsync(externalIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<ActionResult> UpdateText(string externalIdentifier, Action<UpdateDynamicTextDtoWrapper>? action = null)
        {
            UpdateDynamicTextDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateTextInAsylovergivelseV1Facade();
            action?.Invoke(input);
            UpdateDynamicTextDto body = input.Build();

            return await UpdateText(externalIdentifier, body);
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

        protected override AsylovergivelseClient GetServiceClient(HttpClient httpClient) => new AsylovergivelseClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.ImpersonatedAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.ImpersonatedAuthority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.CallingAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.CallingAuthority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto((RequestUserTypeCodeList)securityContext.Caller.CallerType, securityContext.Caller.Email, securityContext.Caller.Identifier, securityContext.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
