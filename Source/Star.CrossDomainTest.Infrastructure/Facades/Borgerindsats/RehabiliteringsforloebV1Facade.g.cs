#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.ClientApi.V1.Rehabiliteringsforloeb;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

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

        public async Task DeleteRehabiliteringsdokument(Guid rehabiliteringsforloebId, Guid dokumentId, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteRehabiliteringsdokumentAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, dokumentId, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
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

        protected override RehabiliteringsforloebClient GetServiceClient(HttpClient httpClient) => new RehabiliteringsforloebClient(httpClient);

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
