#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Foundation.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.ClientApi.V1.Indkaldelse;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class IndkaldelseV1Facade : ServiceFacadeBase<IndkaldelseClient>
    {
        private readonly IKontaktforloebDefaultDataProvider _defaultDataProvider;
        private readonly IKontaktforloebEndpointProvider _endpointProvider;

        public IndkaldelseV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IKontaktforloebDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IKontaktforloebEndpointProvider>();
        }

        public async Task<Guid> CreateIndkaldelse(CreateIndkaldelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateIndkaldelseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateIndkaldelse(Action<CreateIndkaldelseRequestDtoWrapper>? action = null)
        {
            CreateIndkaldelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateIndkaldelseInIndkaldelseV1Facade();
            action?.Invoke(input);
            CreateIndkaldelseRequestDto body = input.Build();

            return await CreateIndkaldelse(body);
        }

        public class CreateIndkaldelseRequestDtoWrapper
        {
             public DateTime? Aflysningsfrist { get; set; }
             public DateTime MoedeStarttidspunkt { get; set; }
             public DateTime? MoedeSluttidspunkt { get; set; }
             public SamtaleTypeCodeList SamtaleType { get; set; }
             public MoedeGruppeTypeCodeList MoedeGruppeType { get; set; }
             public SamtaleformTypeCodeList SamtaleformType { get; set; }
             public Guid? GruppemoedeId { get; set; }
             public Boolean OmbookingMulig { get; set; }
             public DateTime? OmbookingFrist { get; set; }
             public Boolean AflysningMulig { get; set; }
             public string Moedetitel { get; set; }
             public string Moedebeskrivelse { get; set; }
             public Boolean VisSagsbehandlernavnForBorger { get; set; }
             public SagsbehandlerDto AfholdendeSagsbehandler { get; set; }
             public MoedeLokationDto MoedeLokation { get; set; }
             public KontaktinformationDto Kontaktinformation { get; set; }
             public Boolean? Selvbooket { get; set; }
             public int? Moedevarighed { get; set; }
             public ICollection<MyndighedsdeltagerDto> Myndighedsdeltagere { get; set; }
             public ClientSystemTypeCodeList? GruppemoedeEjersystem { get; set; }

             public CreateIndkaldelseRequestDto Build()
             {
                 return new CreateIndkaldelseRequestDto(AfholdendeSagsbehandler, AflysningMulig, Aflysningsfrist, GruppemoedeEjersystem, GruppemoedeId, Kontaktinformation, Moedebeskrivelse, MoedeGruppeType, MoedeLokation, MoedeSluttidspunkt, MoedeStarttidspunkt, Moedetitel, Moedevarighed, Myndighedsdeltagere, OmbookingFrist, OmbookingMulig, SamtaleformType, SamtaleType, Selvbooket, VisSagsbehandlernavnForBorger);
             }
        }

        public async Task<Guid> CreateIndkaldelse(Guid indkaldelseId, CreateIndkaldelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateIndkaldelseAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateIndkaldelse(Guid indkaldelseId, Action<CreateIndkaldelseRequestDtoWrapper>? action = null)
        {
            CreateIndkaldelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateIndkaldelseInIndkaldelseV1Facade();
            action?.Invoke(input);
            CreateIndkaldelseRequestDto body = input.Build();

            return await CreateIndkaldelse(indkaldelseId, body);
        }

        public async Task<Guid> CreateMyndighedsdeltager(Guid myndighedsdeltagerid, CreateMyndighedsdeltagerRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateMyndighedsdeltagerAsync(civilRegistrationIdentifier, myndighedsdeltagerid, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateMyndighedsdeltager(Guid myndighedsdeltagerid, Action<CreateMyndighedsdeltagerRequestDtoWrapper>? action = null)
        {
            CreateMyndighedsdeltagerRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateMyndighedsdeltagerInIndkaldelseV1Facade();
            action?.Invoke(input);
            CreateMyndighedsdeltagerRequestDto body = input.Build();

            return await CreateMyndighedsdeltager(myndighedsdeltagerid, body);
        }

        public class CreateMyndighedsdeltagerRequestDtoWrapper
        {
             public Guid IndkaldelseId { get; set; }
             public string Navn { get; set; }
             public string Kontaktdetaljer { get; set; }
             public string Telefonnummer { get; set; }
             public string Email { get; set; }
             public string EksterntId { get; set; }
             public DeltagerrolleTypeCodeList Deltagerrolle { get; set; }
             public MoedeafbudsaarsagTypeCodeList? Afbudsaarsag { get; set; }
             public string Afbudsuddybning { get; set; }
             public Boolean? MyndighedsrepraesentantenDeltager { get; set; }

             public CreateMyndighedsdeltagerRequestDto Build()
             {
                 return new CreateMyndighedsdeltagerRequestDto(Afbudsaarsag, Afbudsuddybning, Deltagerrolle, EksterntId, Email, IndkaldelseId, Kontaktdetaljer, MyndighedsrepraesentantenDeltager, Navn, Telefonnummer);
             }
        }

        public async Task DeleteIndkaldelse(Guid indkaldelseId, AflysningsaarsagTypeCodeList aflysningsaarsagType, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteIndkaldelseAsync(indkaldelseId, civilRegistrationIdentifier, aflysningsaarsagType, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteMyndighedsdeltager(Guid myndighedsdeltagerid, Guid indkaldelseid)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteMyndighedsdeltagerAsync(civilRegistrationIdentifier, myndighedsdeltagerid, indkaldelseid, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetDeltagelsesvalgResponseDto> GetDeltagelsesvalg()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetDeltagelsesvalgAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetDeltagelsesvalgshistorikResponseDto> GetDeltagelsesvalgshistorik()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetDeltagelsesvalgshistorikAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetIndkaldelseResponseDto> GetIndkaldelse(Guid indkaldelseId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetIndkaldelseAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetIndkaldelseResponseDto> GetIndkaldelser()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetIndkaldelserAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetIndkaldelseshistorikResponseDto> GetIndkaldelseshistorik(Guid indkaldelseId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetIndkaldelseshistorikAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetIndkaldelseshistorikResponseDto> GetIndkaldelseshistorik()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetIndkaldelseshistorikAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetIndkaldelseSoegningResponseDto> GetSoegning(GetIndkaldelseSoegningRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.GetSoegningAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<GetIndkaldelseSoegningResponseDto> GetSoegning(Action<GetIndkaldelseSoegningRequestDtoWrapper>? action = null)
        {
            GetIndkaldelseSoegningRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetSoegningInIndkaldelseV1Facade();
            action?.Invoke(input);
            GetIndkaldelseSoegningRequestDto body = input.Build();

            return await GetSoegning(body);
        }

        public class GetIndkaldelseSoegningRequestDtoWrapper
        {
             public Guid? GruppemoedeIdentifier { get; set; }
             public DateTime? TidligsteMoedestarttidspunkt { get; set; }
             public DateTime? SenesteMoedestarttidspunkt { get; set; }
             public SamtaleformTypeCodeList? SamtaleformType { get; set; }
             public SamtaleTypeCodeList? SamtaleType { get; set; }
             public MoedeGruppeTypeCodeList? MoedeGruppeType { get; set; }
             public string AfholdendeSagsbehandlerEksterntId { get; set; }
             public Boolean? InkluderAflysteIndkaldelser { get; set; }

             public GetIndkaldelseSoegningRequestDto Build()
             {
                 return new GetIndkaldelseSoegningRequestDto(AfholdendeSagsbehandlerEksterntId, GruppemoedeIdentifier, InkluderAflysteIndkaldelser, MoedeGruppeType, SamtaleformType, SamtaleType, SenesteMoedestarttidspunkt, TidligsteMoedestarttidspunkt);
             }
        }

        public async Task SaveDeltagelsesvalg(SaveDeltagelsesvalgRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SaveDeltagelsesvalgAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SaveDeltagelsesvalg(Action<SaveDeltagelsesvalgRequestDtoWrapper>? action = null)
        {
            SaveDeltagelsesvalgRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSaveDeltagelsesvalgInIndkaldelseV1Facade();
            action?.Invoke(input);
            SaveDeltagelsesvalgRequestDto body = input.Build();

            await SaveDeltagelsesvalg(body);
        }

        public class SaveDeltagelsesvalgRequestDtoWrapper
        {
             public DeltagelsesvalgTypeCodeList DeltagelsesvalgType { get; set; }
             public Boolean DeltagerIMoede { get; set; }

             public SaveDeltagelsesvalgRequestDto Build()
             {
                 return new SaveDeltagelsesvalgRequestDto(DeltagelsesvalgType, DeltagerIMoede);
             }
        }

        public async Task UpdateIndkaldelse(Guid indkaldelseId, UpdateIndkaldelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateIndkaldelseAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateIndkaldelse(Guid indkaldelseId, Action<UpdateIndkaldelseRequestDtoWrapper>? action = null)
        {
            UpdateIndkaldelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateIndkaldelseInIndkaldelseV1Facade();
            action?.Invoke(input);
            UpdateIndkaldelseRequestDto body = input.Build();

            await UpdateIndkaldelse(indkaldelseId, body);
        }

        public class UpdateIndkaldelseRequestDtoWrapper
        {
             public DateTime? Aflysningsfrist { get; set; }
             public DateTime MoedeStarttidspunkt { get; set; }
             public DateTime? MoedeSluttidspunkt { get; set; }
             public SamtaleTypeCodeList SamtaleType { get; set; }
             public MoedeGruppeTypeCodeList MoedeGruppeType { get; set; }
             public SamtaleformTypeCodeList SamtaleformType { get; set; }
             public Guid? GruppemoedeId { get; set; }
             public Boolean OmbookingMulig { get; set; }
             public DateTime? OmbookingFrist { get; set; }
             public Boolean AflysningMulig { get; set; }
             public string Moedetitel { get; set; }
             public string Moedebeskrivelse { get; set; }
             public Boolean VisSagsbehandlernavnForBorger { get; set; }
             public SagsbehandlerDto AfholdendeSagsbehandler { get; set; }
             public MoedeLokationDto MoedeLokation { get; set; }
             public KontaktinformationDto Kontaktinformation { get; set; }
             public Boolean? Selvbooket { get; set; }
             public int? Moedevarighed { get; set; }
             public ICollection<MyndighedsdeltagerDto> Myndighedsdeltagere { get; set; }

             public UpdateIndkaldelseRequestDto Build()
             {
                 return new UpdateIndkaldelseRequestDto(AfholdendeSagsbehandler, AflysningMulig, Aflysningsfrist, GruppemoedeId, Kontaktinformation, Moedebeskrivelse, MoedeGruppeType, MoedeLokation, MoedeSluttidspunkt, MoedeStarttidspunkt, Moedetitel, Moedevarighed, Myndighedsdeltagere, OmbookingFrist, OmbookingMulig, SamtaleformType, SamtaleType, Selvbooket, VisSagsbehandlernavnForBorger);
             }
        }

        public async Task UpdateMyndighedsdeltager(Guid myndighedsdeltagerid, UpdateMyndighedsdeltagerRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateMyndighedsdeltagerAsync(civilRegistrationIdentifier, myndighedsdeltagerid, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateMyndighedsdeltager(Guid myndighedsdeltagerid, Action<UpdateMyndighedsdeltagerRequestDtoWrapper>? action = null)
        {
            UpdateMyndighedsdeltagerRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateMyndighedsdeltagerInIndkaldelseV1Facade();
            action?.Invoke(input);
            UpdateMyndighedsdeltagerRequestDto body = input.Build();

            await UpdateMyndighedsdeltager(myndighedsdeltagerid, body);
        }

        public class UpdateMyndighedsdeltagerRequestDtoWrapper
        {
             public Guid IndkaldelseId { get; set; }
             public string Navn { get; set; }
             public string Kontaktdetaljer { get; set; }
             public string Telefonnummer { get; set; }
             public string Email { get; set; }
             public string EksterntId { get; set; }
             public DeltagerrolleTypeCodeList Deltagerrolle { get; set; }
             public MoedeafbudsaarsagTypeCodeList? Afbudsaarsag { get; set; }
             public string Afbudsuddybning { get; set; }
             public Boolean MyndighedsrepraesentantenDeltager { get; set; }

             public UpdateMyndighedsdeltagerRequestDto Build()
             {
                 return new UpdateMyndighedsdeltagerRequestDto(Afbudsaarsag, Afbudsuddybning, Deltagerrolle, EksterntId, Email, IndkaldelseId, Kontaktdetaljer, MyndighedsrepraesentantenDeltager, Navn, Telefonnummer);
             }
        }

        protected override IndkaldelseClient GetServiceClient(HttpClient httpClient) => new IndkaldelseClient(httpClient);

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
