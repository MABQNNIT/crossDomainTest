#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.Kontaktforloeb.ClientApi.V1.BorgerBooking;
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
    public partial class BorgerBookingV1Facade : ServiceFacadeBase<BorgerBookingClient>
    {
        private readonly IKontaktforloebDefaultDataProvider _defaultDataProvider;
        private readonly IKontaktforloebEndpointProvider _endpointProvider;

        public BorgerBookingV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IKontaktforloebDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IKontaktforloebEndpointProvider>();
        }

        public async Task CreateBooking(Guid indkaldelseId, string jobcenterkode, CreateBookingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateBookingAsync(indkaldelseId, civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateBooking(Guid indkaldelseId, string jobcenterkode, Action<CreateBookingRequestDtoWrapper>? action = null)
        {
            CreateBookingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateBookingInBorgerBookingV1Facade();
            action?.Invoke(input);
            CreateBookingRequestDto body = input.Build();

            await CreateBooking(indkaldelseId, jobcenterkode, body);
        }

        public class CreateBookingRequestDtoWrapper
        {
             public Guid MoedetilbudId { get; set; }
             public DateTime MoedeStarttidspunkt { get; set; }
             public ClientSystemTypeCodeList? GruppemoedeEjersystem { get; set; }
             public SamtaleformTypeCodeList? SamtaleformType { get; set; }
             public string SagsbehandlerEksterntId { get; set; }
             public Boolean ErStraksbooking { get; set; }

             public CreateBookingRequestDto Build()
             {
                 return new CreateBookingRequestDto(ErStraksbooking, GruppemoedeEjersystem, MoedeStarttidspunkt, MoedetilbudId, SagsbehandlerEksterntId, SamtaleformType);
             }
        }

        public async Task CreateFejlmelding(string jobcenterkode, CreateFejlmeldingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateFejlmeldingAsync(civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateFejlmelding(string jobcenterkode, Action<CreateFejlmeldingRequestDtoWrapper>? action = null)
        {
            CreateFejlmeldingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateFejlmeldingInBorgerBookingV1Facade();
            action?.Invoke(input);
            CreateFejlmeldingRequestDto body = input.Build();

            await CreateFejlmelding(jobcenterkode, body);
        }

        public class CreateFejlmeldingRequestDtoWrapper
        {
             public Guid? MoedetilbudId { get; set; }
             public Guid? IndkaldelseId { get; set; }
             public int Fejlkode { get; set; }
             public string Fejltekst { get; set; }
             public ClientSystemTypeCodeList FejlOphav { get; set; }
             public DateTime FejlTidspunkt { get; set; }

             public CreateFejlmeldingRequestDto Build()
             {
                 return new CreateFejlmeldingRequestDto(Fejlkode, FejlOphav, Fejltekst, FejlTidspunkt, IndkaldelseId, MoedetilbudId);
             }
        }

        public async Task CreateMoedetidReservation(Guid indkaldelseId, string jobcenterkode)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateMoedetidReservationAsync(indkaldelseId, civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task CreateOmbooking(Guid indkaldelseId, string jobcenterkode, CreateOmbookingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateOmbookingAsync(indkaldelseId, civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateOmbooking(Guid indkaldelseId, string jobcenterkode, Action<CreateOmbookingRequestDtoWrapper>? action = null)
        {
            CreateOmbookingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateOmbookingInBorgerBookingV1Facade();
            action?.Invoke(input);
            CreateOmbookingRequestDto body = input.Build();

            await CreateOmbooking(indkaldelseId, jobcenterkode, body);
        }

        public class CreateOmbookingRequestDtoWrapper
        {
             public DateTime MoedeStarttidspunkt { get; set; }
             public SamtaleformTypeCodeList? SamtaleformType { get; set; }
             public string SagsbehandlerEksterntId { get; set; }

             public CreateOmbookingRequestDto Build()
             {
                 return new CreateOmbookingRequestDto(MoedeStarttidspunkt, SagsbehandlerEksterntId, SamtaleformType);
             }
        }

        public async Task DeleteIndkaldelse(Guid indkaldelseId, string jobcenterkode, DeleteIndkaldelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteIndkaldelseAsync(indkaldelseId, civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task DeleteIndkaldelse(Guid indkaldelseId, string jobcenterkode, Action<DeleteIndkaldelseRequestDtoWrapper>? action = null)
        {
            DeleteIndkaldelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForDeleteIndkaldelseInBorgerBookingV1Facade();
            action?.Invoke(input);
            DeleteIndkaldelseRequestDto body = input.Build();

            await DeleteIndkaldelse(indkaldelseId, jobcenterkode, body);
        }

        public class DeleteIndkaldelseRequestDtoWrapper
        {
             public AflysningsaarsagTypeCodeList Aflysningsaarsag { get; set; }

             public DeleteIndkaldelseRequestDto Build()
             {
                 return new DeleteIndkaldelseRequestDto(Aflysningsaarsag);
             }
        }

        public async Task<GetBookingdetaljerResponseDto> GetBookingdetaljer(Guid moedetilbudId, string jobcenterkode, GetBookingdetaljerRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetBookingdetaljerAsync(moedetilbudId, civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetBookingdetaljerResponseDto> GetBookingdetaljer(Guid moedetilbudId, string jobcenterkode, Action<GetBookingdetaljerRequestDtoWrapper>? action = null)
        {
            GetBookingdetaljerRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetBookingdetaljerInBorgerBookingV1Facade();
            action?.Invoke(input);
            GetBookingdetaljerRequestDto body = input.Build();

            return await GetBookingdetaljer(moedetilbudId, jobcenterkode, body);
        }

        public class GetBookingdetaljerRequestDtoWrapper
        {
             public DateTime MoedeStarttidspunkt { get; set; }
             public SamtaleformTypeCodeList? SamtaleformType { get; set; }
             public string SagsbehandlerEksterntId { get; set; }
             public Boolean ErStraksbooking { get; set; }

             public GetBookingdetaljerRequestDto Build()
             {
                 return new GetBookingdetaljerRequestDto(ErStraksbooking, MoedeStarttidspunkt, SagsbehandlerEksterntId, SamtaleformType);
             }
        }

        public async Task<GetBookingdetaljerResponseDto> GetBookingdetaljerForOmbooking(Guid indkaldelseId, string jobcenterkode, GetBookingdetaljerForOmbookingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetBookingdetaljerForOmbookingAsync(indkaldelseId, civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetBookingdetaljerResponseDto> GetBookingdetaljerForOmbooking(Guid indkaldelseId, string jobcenterkode, Action<GetBookingdetaljerForOmbookingRequestDtoWrapper>? action = null)
        {
            GetBookingdetaljerForOmbookingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetBookingdetaljerForOmbookingInBorgerBookingV1Facade();
            action?.Invoke(input);
            GetBookingdetaljerForOmbookingRequestDto body = input.Build();

            return await GetBookingdetaljerForOmbooking(indkaldelseId, jobcenterkode, body);
        }

        public class GetBookingdetaljerForOmbookingRequestDtoWrapper
        {
             public DateTime MoedeStarttidspunkt { get; set; }
             public SamtaleformTypeCodeList? SamtaleformType { get; set; }
             public string SagsbehandlerEksterntId { get; set; }
             public Boolean ErStraksbooking { get; set; }

             public GetBookingdetaljerForOmbookingRequestDto Build()
             {
                 return new GetBookingdetaljerForOmbookingRequestDto(ErStraksbooking, MoedeStarttidspunkt, SagsbehandlerEksterntId, SamtaleformType);
             }
        }

        public async Task<GetOmbookingMoedetiderResponseDto> GetOmbookingMoedetider(Guid indkaldelseId, string jobcenterkode, GetOmbookingMoedetiderRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetOmbookingMoedetiderAsync(indkaldelseId, civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetOmbookingMoedetiderResponseDto> GetOmbookingMoedetider(Guid indkaldelseId, string jobcenterkode, Action<GetOmbookingMoedetiderRequestDtoWrapper>? action = null)
        {
            GetOmbookingMoedetiderRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetOmbookingMoedetiderInBorgerBookingV1Facade();
            action?.Invoke(input);
            GetOmbookingMoedetiderRequestDto body = input.Build();

            return await GetOmbookingMoedetider(indkaldelseId, jobcenterkode, body);
        }

        public class GetOmbookingMoedetiderRequestDtoWrapper
        {
             public DateTime StartMoedetidsinterval { get; set; }
             public DateTime SlutMoedetidsinterval { get; set; }
             public SamtaleformTypeCodeList? SamtaleformType { get; set; }
             public string EksterntId { get; set; }
             public ICollection<FristDto> Frister { get; set; }
             public Guid MoedetilbudId { get; set; }

             public GetOmbookingMoedetiderRequestDto Build()
             {
                 return new GetOmbookingMoedetiderRequestDto(EksterntId, Frister, MoedetilbudId, SamtaleformType, SlutMoedetidsinterval, StartMoedetidsinterval);
             }
        }

        public async Task<GetOmbookingSagsbehandlereResponseDto> GetOmbookingSagsbehandlere(Guid indkaldelseId, string jobcenterkode)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetOmbookingSagsbehandlereAsync(indkaldelseId, civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSelvbookingMoedetiderResponseDto> GetSelvbookingMoedetider(Guid moedetilbudId, string jobcenterkode, GetSelvbookingMoedetiderRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSelvbookingMoedetiderAsync(moedetilbudId, civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetSelvbookingMoedetiderResponseDto> GetSelvbookingMoedetider(Guid moedetilbudId, string jobcenterkode, Action<GetSelvbookingMoedetiderRequestDtoWrapper>? action = null)
        {
            GetSelvbookingMoedetiderRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetSelvbookingMoedetiderInBorgerBookingV1Facade();
            action?.Invoke(input);
            GetSelvbookingMoedetiderRequestDto body = input.Build();

            return await GetSelvbookingMoedetider(moedetilbudId, jobcenterkode, body);
        }

        public class GetSelvbookingMoedetiderRequestDtoWrapper
        {
             public DateTime StartMoedetidsinterval { get; set; }
             public DateTime SlutMoedetidsinterval { get; set; }
             public SamtaleformTypeCodeList? SamtaleformType { get; set; }
             public string EksterntId { get; set; }
             public ICollection<FristDto> Frister { get; set; }

             public GetSelvbookingMoedetiderRequestDto Build()
             {
                 return new GetSelvbookingMoedetiderRequestDto(EksterntId, Frister, SamtaleformType, SlutMoedetidsinterval, StartMoedetidsinterval);
             }
        }

        public async Task<GetSelvbookingMoedetilbudResponseDto> GetSelvbookingMoedetilbud(string jobcenterkode, GetSelvbookingMoedetilbudRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSelvbookingMoedetilbudAsync(civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetSelvbookingMoedetilbudResponseDto> GetSelvbookingMoedetilbud(string jobcenterkode, Action<GetSelvbookingMoedetilbudRequestDtoWrapper>? action = null)
        {
            GetSelvbookingMoedetilbudRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetSelvbookingMoedetilbudInBorgerBookingV1Facade();
            action?.Invoke(input);
            GetSelvbookingMoedetilbudRequestDto body = input.Build();

            return await GetSelvbookingMoedetilbud(jobcenterkode, body);
        }

        public class GetSelvbookingMoedetilbudRequestDtoWrapper
        {
             public string Jobcenterkode { get; set; }
             public ContactGroupTypeCodeList Kontaktgruppe { get; set; }
             public PersonkategoriDto PersonkategoriStruktur { get; set; }
             public ICollection<PersongruppeprojektDto> Persongruppeprojekter { get; set; }
             public ICollection<IndkaldelseDto> Indkaldelser { get; set; }
             public ICollection<FristDto> Frister { get; set; }

             public GetSelvbookingMoedetilbudRequestDto Build()
             {
                 return new GetSelvbookingMoedetilbudRequestDto(Frister, Indkaldelser, Jobcenterkode, Kontaktgruppe, Persongruppeprojekter, PersonkategoriStruktur);
             }
        }

        public async Task<GetStraksbookingMoedetiderResponseDto> GetStraksbookingMoedetider(string jobcenterkode, GetStraksbookingMoedetiderRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetStraksbookingMoedetiderAsync(civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetStraksbookingMoedetiderResponseDto> GetStraksbookingMoedetider(string jobcenterkode, Action<GetStraksbookingMoedetiderRequestDtoWrapper>? action = null)
        {
            GetStraksbookingMoedetiderRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetStraksbookingMoedetiderInBorgerBookingV1Facade();
            action?.Invoke(input);
            GetStraksbookingMoedetiderRequestDto body = input.Build();

            return await GetStraksbookingMoedetider(jobcenterkode, body);
        }

        public class GetStraksbookingMoedetiderRequestDtoWrapper
        {
             public string Jobcenterkode { get; set; }
             public ContactGroupTypeCodeList Kontaktgruppe { get; set; }
             public PersonkategoriDto PersonkategoriStruktur { get; set; }
             public ICollection<PersongruppeprojektDto> Persongruppeprojekter { get; set; }
             public int Moedetidsantal { get; set; }
             public DateTime MoedetiderStartdato { get; set; }
             public DateTime MoedetiderSlutdato { get; set; }
             public SamtaleTypeCodeList SamtaleType { get; set; }

             public GetStraksbookingMoedetiderRequestDto Build()
             {
                 return new GetStraksbookingMoedetiderRequestDto(Jobcenterkode, Kontaktgruppe, MoedetiderSlutdato, MoedetiderStartdato, Moedetidsantal, Persongruppeprojekter, PersonkategoriStruktur, SamtaleType);
             }
        }

        public async Task SaveIndkaldelsesaccept(Guid indkaldelseId, string jobcenterkode)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SaveIndkaldelsesacceptAsync(indkaldelseId, civilRegistrationIdentifier, jobcenterkode, activeOrganisation, requestUserMetadata, requestId));
        }

        protected override BorgerBookingClient GetServiceClient(HttpClient httpClient) => new BorgerBookingClient(httpClient);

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
