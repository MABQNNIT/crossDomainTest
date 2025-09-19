#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.ClientApi.V1.Underretning;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class UnderretningV1Facade : ServiceFacadeBase<UnderretningClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public UnderretningV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<Guid> CreateForespoergselPaaYderligereOplysning(CreateForespoergselPaaYderligereOplysningRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateForespoergselPaaYderligereOplysningAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateForespoergselPaaYderligereOplysning(Action<CreateForespoergselPaaYderligereOplysningRequestDtoWrapper>? action = null)
        {
            CreateForespoergselPaaYderligereOplysningRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateForespoergselPaaYderligereOplysningInUnderretningV1Facade();
            action?.Invoke(input);
            CreateForespoergselPaaYderligereOplysningRequestDto body = input.Build();

            return await CreateForespoergselPaaYderligereOplysning(body);
        }

        public class CreateForespoergselPaaYderligereOplysningRequestDtoWrapper
        {
             public Guid? UnderretningIdentifier { get; set; }
             public Guid? UnderretningSvarIdentifier { get; set; }
             public string Forespoergselstekst { get; set; }

             public CreateForespoergselPaaYderligereOplysningRequestDto Build()
             {
                 return new CreateForespoergselPaaYderligereOplysningRequestDto(Forespoergselstekst, UnderretningIdentifier, UnderretningSvarIdentifier);
             }
        }

        public async Task<Guid> CreateSvarPaaYderligereOplysning(CreateSvarPaaYderligereOplysningRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateSvarPaaYderligereOplysningAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateSvarPaaYderligereOplysning(Action<CreateSvarPaaYderligereOplysningRequestDtoWrapper>? action = null)
        {
            CreateSvarPaaYderligereOplysningRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateSvarPaaYderligereOplysningInUnderretningV1Facade();
            action?.Invoke(input);
            CreateSvarPaaYderligereOplysningRequestDto body = input.Build();

            return await CreateSvarPaaYderligereOplysning(body);
        }

        public class CreateSvarPaaYderligereOplysningRequestDtoWrapper
        {
             public Guid? UnderretningIdentifier { get; set; }
             public Guid? UnderretningSvarIdentifier { get; set; }
             public string Besvarelsestekst { get; set; }

             public CreateSvarPaaYderligereOplysningRequestDto Build()
             {
                 return new CreateSvarPaaYderligereOplysningRequestDto(Besvarelsestekst, UnderretningIdentifier, UnderretningSvarIdentifier);
             }
        }

        public async Task<CreateUnderretningResponseDto> CreateUnderretning(CreateUnderretningRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateUnderretningAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateUnderretningResponseDto> CreateUnderretning(Action<CreateUnderretningRequestDtoWrapper>? action = null)
        {
            CreateUnderretningRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateUnderretningInUnderretningV1Facade();
            action?.Invoke(input);
            CreateUnderretningRequestDto body = input.Build();

            return await CreateUnderretning(body);
        }

        public class CreateUnderretningRequestDtoWrapper
        {
             public Guid? UnderretningIdentifier { get; set; }
             public NUPHTypeCodeList UnderretningType { get; set; }
             public DateTime Haendelsesstartdato { get; set; }
             public DateTime? Haendelsesslutdato { get; set; }
             public string Kommentar { get; set; }
             public KobletTilDto KobletTil { get; set; }

             public CreateUnderretningRequestDto Build()
             {
                 return new CreateUnderretningRequestDto(Haendelsesslutdato, Haendelsesstartdato, KobletTil, Kommentar, UnderretningIdentifier, UnderretningType);
             }
        }

        public async Task<Guid> CreateUnderretningDokument(Guid underretningIdentifier, DokumentInputDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateUnderretningDokumentAsync(civilRegistrationIdentifier, underretningIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateUnderretningDokument(Guid underretningIdentifier, Action<DokumentInputDtoWrapper>? action = null)
        {
            DokumentInputDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateUnderretningDokumentInUnderretningV1Facade();
            action?.Invoke(input);
            DokumentInputDto body = input.Build();

            return await CreateUnderretningDokument(underretningIdentifier, body);
        }

        public class DokumentInputDtoWrapper
        {
             public string Titel { get; set; }
             public Byte[] Dokumentdata { get; set; }

             public DokumentInputDto Build()
             {
                 return new DokumentInputDto(Dokumentdata, Titel);
             }
        }

        public async Task<Guid> CreateUnderretningSvar(Guid underretningIdentifier, CreateUnderretningSvarRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateUnderretningSvarAsync(civilRegistrationIdentifier, underretningIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateUnderretningSvar(Guid underretningIdentifier, Action<CreateUnderretningSvarRequestDtoWrapper>? action = null)
        {
            CreateUnderretningSvarRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateUnderretningSvarInUnderretningV1Facade();
            action?.Invoke(input);
            CreateUnderretningSvarRequestDto body = input.Build();

            return await CreateUnderretningSvar(underretningIdentifier, body);
        }

        public class CreateUnderretningSvarRequestDtoWrapper
        {
             public Guid? UnderretningSvarIdentifier { get; set; }
             public SvarPaaNUPHTypeCodeList UnderretningSvarType { get; set; }
             public SvarPaaNUPHAarsagTypeCodeList? UnderretningSvarAarsagType { get; set; }
             public string Kommentar { get; set; }
             public Guid? FravaerIdentifier { get; set; }
             public ICollection<Guid> Sanktioner { get; set; }

             public CreateUnderretningSvarRequestDto Build()
             {
                 return new CreateUnderretningSvarRequestDto(FravaerIdentifier, Kommentar, Sanktioner, UnderretningSvarAarsagType, UnderretningSvarIdentifier, UnderretningSvarType);
             }
        }

        public async Task<Guid> CreateUnderretningSvarDokument(Guid underretningIdentifier, Guid underretningSvarIdentifier, DokumentInputDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateUnderretningSvarDokumentAsync(civilRegistrationIdentifier, underretningIdentifier, underretningSvarIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateUnderretningSvarDokument(Guid underretningIdentifier, Guid underretningSvarIdentifier, Action<DokumentInputDtoWrapper>? action = null)
        {
            DokumentInputDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateUnderretningSvarDokumentInUnderretningV1Facade();
            action?.Invoke(input);
            DokumentInputDto body = input.Build();

            return await CreateUnderretningSvarDokument(underretningIdentifier, underretningSvarIdentifier, body);
        }

        public async Task DeleteUnderretning(Guid underretningIdentifier, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteUnderretningAsync(civilRegistrationIdentifier, underretningIdentifier, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteUnderretningDokument(Guid underretningIdentifier, Guid dokumentIdentifier, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteUnderretningDokumentAsync(civilRegistrationIdentifier, underretningIdentifier, dokumentIdentifier, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteUnderretningSvar(Guid underretningIdentifier, Guid underretningSvarIdentifier, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteUnderretningSvarAsync(civilRegistrationIdentifier, underretningIdentifier, underretningSvarIdentifier, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteUnderretningSvarDokument(Guid underretningIdentifier, Guid underretningSvarIdentifier, Guid dokumentIdentifier, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteUnderretningSvarDokumentAsync(civilRegistrationIdentifier, underretningIdentifier, underretningSvarIdentifier, dokumentIdentifier, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<DokumentDto> GetDokument(Guid dokumentIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetDokumentAsync(civilRegistrationIdentifier, dokumentIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetUnderretningResponseDto> GetUnderretninger(Guid? underretningIdentifier, Guid? underretningSvarIdentifier, IEnumerable<NUPHBehandlingsstatusTypeCodeList> behandlingsstatusser, DateTime? startdato, DateTime? slutdato)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetUnderretningerAsync(civilRegistrationIdentifier, underretningIdentifier, underretningSvarIdentifier, behandlingsstatusser, startdato, slutdato, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateAnsvarligAkasse(Guid underretningIdentifier, int akassekode)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAnsvarligAkasseAsync(civilRegistrationIdentifier, underretningIdentifier, akassekode, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task UpdateUnderretning(Guid underretningIdentifier, UpdateUnderretningRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateUnderretningAsync(civilRegistrationIdentifier, underretningIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateUnderretning(Guid underretningIdentifier, Action<UpdateUnderretningRequestDtoWrapper>? action = null)
        {
            UpdateUnderretningRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateUnderretningInUnderretningV1Facade();
            action?.Invoke(input);
            UpdateUnderretningRequestDto body = input.Build();

            await UpdateUnderretning(underretningIdentifier, body);
        }

        public class UpdateUnderretningRequestDtoWrapper
        {
             public DateTime Haendelsesstartdato { get; set; }
             public DateTime? Haendelsesslutdato { get; set; }
             public string Kommentar { get; set; }
             public KobletTilDto KobletTil { get; set; }

             public UpdateUnderretningRequestDto Build()
             {
                 return new UpdateUnderretningRequestDto(Haendelsesslutdato, Haendelsesstartdato, KobletTil, Kommentar);
             }
        }

        public async Task UpdateUnderretningSvar(Guid underretningIdentifier, Guid underretningSvarIdentifier, UpdateUnderretningSvarRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateUnderretningSvarAsync(civilRegistrationIdentifier, underretningIdentifier, underretningSvarIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateUnderretningSvar(Guid underretningIdentifier, Guid underretningSvarIdentifier, Action<UpdateUnderretningSvarRequestDtoWrapper>? action = null)
        {
            UpdateUnderretningSvarRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateUnderretningSvarInUnderretningV1Facade();
            action?.Invoke(input);
            UpdateUnderretningSvarRequestDto body = input.Build();

            await UpdateUnderretningSvar(underretningIdentifier, underretningSvarIdentifier, body);
        }

        public class UpdateUnderretningSvarRequestDtoWrapper
        {
             public string Kommentar { get; set; }
             public Guid? FravaerIdentifier { get; set; }
             public ICollection<Guid> Sanktioner { get; set; }

             public UpdateUnderretningSvarRequestDto Build()
             {
                 return new UpdateUnderretningSvarRequestDto(FravaerIdentifier, Kommentar, Sanktioner);
             }
        }

        protected override UnderretningClient GetServiceClient(HttpClient httpClient) => new UnderretningClient(httpClient);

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
