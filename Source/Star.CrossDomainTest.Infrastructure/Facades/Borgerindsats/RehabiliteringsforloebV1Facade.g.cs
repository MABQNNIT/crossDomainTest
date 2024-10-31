#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Borgerindsats.ClientApi.Shared;
using Star.Borgerindsats.ClientApi.V1.Rehabiliteringsforloeb;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class RehabiliteringsforloebV1Facade : ServiceFacadeBase<RehabiliteringsforloebClient>
    {
        private readonly IBorgerindsatsDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerindsatsEndpointProvider _endpointProvider;

        public RehabiliteringsforloebV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerindsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerindsatsEndpointProvider>();
        }

        public async Task<Guid> CreateRehabiliteringsdokument(Guid rehabiliteringsforloebId, CreateRehabiliteringsdokumentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateRehabiliteringsdokumentAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateRehabiliteringsdokument(Guid rehabiliteringsforloebId, Action<CreateRehabiliteringsdokumentRequestDtoWrapper>? action = null)
        {
            CreateRehabiliteringsdokumentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateRehabiliteringsdokumentInRehabiliteringsforloebV1Facade();
            action?.Invoke(input);
            CreateRehabiliteringsdokumentRequestDto body = input.Build();

            return await CreateRehabiliteringsdokument(rehabiliteringsforloebId, body);
        }

        public class CreateRehabiliteringsdokumentRequestDtoWrapper
        {
             public string Titel { get; set; }
             public RehabiliteringsdokumentTypeCodeList RehabiliteringsdokumentType { get; set; }
             public DokumentTypeCodeList DokumentExtensionType { get; set; }
             public Byte[] Dokumentdata { get; set; }

             public CreateRehabiliteringsdokumentRequestDto Build()
             {
                 return new CreateRehabiliteringsdokumentRequestDto(Dokumentdata, DokumentExtensionType, RehabiliteringsdokumentType, Titel);
             }
        }

        public async Task<Guid> CreateRehabiliteringsdokumentMedId(Guid rehabiliteringsforloebId, Guid dokumentId, CreateRehabiliteringsdokumentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateRehabiliteringsdokumentMedIdAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, dokumentId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateRehabiliteringsdokumentMedId(Guid rehabiliteringsforloebId, Guid dokumentId, Action<CreateRehabiliteringsdokumentRequestDtoWrapper>? action = null)
        {
            CreateRehabiliteringsdokumentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateRehabiliteringsdokumentMedIdInRehabiliteringsforloebV1Facade();
            action?.Invoke(input);
            CreateRehabiliteringsdokumentRequestDto body = input.Build();

            return await CreateRehabiliteringsdokumentMedId(rehabiliteringsforloebId, dokumentId, body);
        }

        public async Task<Guid> CreateRehabiliteringsforloeb()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateRehabiliteringsforloebAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<Guid> CreateRehabiliteringsforloebMedId(Guid rehabiliteringsforloebId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateRehabiliteringsforloebMedIdAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, activeOrganisation, requestUserMetadata, requestId));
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
            CreateDynamicTextDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateTextInRehabiliteringsforloebV1Facade();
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

        public async Task DeleteRehabiliteringsdokument(Guid rehabiliteringsforloebId, Guid dokumentId, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteRehabiliteringsdokumentAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, dokumentId, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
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

        public async Task<GetRehabiliteringsdokumentResponseDto> GetRehabiliteringsdokument(Guid rehabiliteringsforloebId, Guid dokumentId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetRehabiliteringsdokumentAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, dokumentId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetRehabiliteringsforloebResponseDto> GetRehabiliteringsforloeb(Guid rehabiliteringsforloebId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetRehabiliteringsforloebAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetRehabiliteringsforloebResponseDto> GetSenesteRehabiliteringsforloeb()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSenesteRehabiliteringsforloebAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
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

        public async Task UpdateRehabiliteringsdokument(Guid rehabiliteringsforloebId, Guid dokumentId, UpdateRehabiliteringsdokumentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateRehabiliteringsdokumentAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, dokumentId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateRehabiliteringsdokument(Guid rehabiliteringsforloebId, Guid dokumentId, Action<UpdateRehabiliteringsdokumentRequestDtoWrapper>? action = null)
        {
            UpdateRehabiliteringsdokumentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateRehabiliteringsdokumentInRehabiliteringsforloebV1Facade();
            action?.Invoke(input);
            UpdateRehabiliteringsdokumentRequestDto body = input.Build();

            await UpdateRehabiliteringsdokument(rehabiliteringsforloebId, dokumentId, body);
        }

        public class UpdateRehabiliteringsdokumentRequestDtoWrapper
        {
             public string Titel { get; set; }
             public RehabiliteringsdokumentTypeCodeList RehabiliteringsdokumentType { get; set; }
             public DokumentTypeCodeList DokumentExtensionType { get; set; }
             public Byte[] Dokumentdata { get; set; }
             public string Berigtigelseskommentar { get; set; }

             public UpdateRehabiliteringsdokumentRequestDto Build()
             {
                 return new UpdateRehabiliteringsdokumentRequestDto(Berigtigelseskommentar, Dokumentdata, DokumentExtensionType, RehabiliteringsdokumentType, Titel);
             }
        }

        public async Task UpdateRehabiliteringsforloeb(Guid rehabiliteringsforloebId, UpdateRehabiliteringsforloebRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateRehabiliteringsforloebAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateRehabiliteringsforloeb(Guid rehabiliteringsforloebId, Action<UpdateRehabiliteringsforloebRequestDtoWrapper>? action = null)
        {
            UpdateRehabiliteringsforloebRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateRehabiliteringsforloebInRehabiliteringsforloebV1Facade();
            action?.Invoke(input);
            UpdateRehabiliteringsforloebRequestDto body = input.Build();

            await UpdateRehabiliteringsforloeb(rehabiliteringsforloebId, body);
        }

        public class UpdateRehabiliteringsforloebRequestDtoWrapper
        {
             public RehabiliteringsforloebStatusCodeList RehabiliteringsforloebStatus { get; set; }
             public Guid? IndstillingId { get; set; }
             public string Berigtigelseskommentar { get; set; }

             public UpdateRehabiliteringsforloebRequestDto Build()
             {
                 return new UpdateRehabiliteringsforloebRequestDto(Berigtigelseskommentar, IndstillingId, RehabiliteringsforloebStatus);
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
            UpdateDynamicTextDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateTextInRehabiliteringsforloebV1Facade();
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

        protected override RehabiliteringsforloebClient GetServiceClient(HttpClient httpClient) => new RehabiliteringsforloebClient(httpClient);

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
