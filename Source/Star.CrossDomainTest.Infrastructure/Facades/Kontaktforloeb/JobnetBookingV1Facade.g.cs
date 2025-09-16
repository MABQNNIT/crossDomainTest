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
using Star.Foundation.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.ClientApi.V1.JobnetBooking;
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
    public partial class JobnetBookingV1Facade : ServiceFacadeBase<JobnetBookingClient>
    {
        private readonly IKontaktforloebDefaultDataProvider _defaultDataProvider;
        private readonly IKontaktforloebEndpointProvider _endpointProvider;

        public JobnetBookingV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IKontaktforloebDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IKontaktforloebEndpointProvider>();
        }

        public async Task<Guid> CreateBooking(Guid moedetilbudId, CreateBookingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateBookingAsync(moedetilbudId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateBooking(Guid moedetilbudId, Action<CreateBookingRequestDtoWrapper>? action = null)
        {
            CreateBookingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateBookingInJobnetBookingV1Facade();
            action?.Invoke(input);
            CreateBookingRequestDto body = input.Build();

            return await CreateBooking(moedetilbudId, body);
        }

        public class CreateBookingRequestDtoWrapper
        {
             public DateTime MoedeStarttidspunkt { get; set; }
             public SamtaleformTypeCodeList? SamtaleformType { get; set; }
             public string SagsbehandlerEksterntId { get; set; }

             public CreateBookingRequestDto Build()
             {
                 return new CreateBookingRequestDto(MoedeStarttidspunkt, SagsbehandlerEksterntId, SamtaleformType);
             }
        }

        public async Task CreateFejlmelding(CreateFejlmeldingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateFejlmeldingAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateFejlmelding(Action<CreateFejlmeldingRequestDtoWrapper>? action = null)
        {
            CreateFejlmeldingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateFejlmeldingInJobnetBookingV1Facade();
            action?.Invoke(input);
            CreateFejlmeldingRequestDto body = input.Build();

            await CreateFejlmelding(body);
        }

        public class CreateFejlmeldingRequestDtoWrapper
        {
             public Guid? MoedetilbudId { get; set; }
             public Guid? IndkaldelseId { get; set; }
             public BorgerBookingFejlTypeCodeList Fejlkode { get; set; }
             public string Fejltekst { get; set; }
             public ClientSystemTypeCodeList FejlOphav { get; set; }
             public DateTime FejlTidspunkt { get; set; }

             public CreateFejlmeldingRequestDto Build()
             {
                 return new CreateFejlmeldingRequestDto(Fejlkode, FejlOphav, Fejltekst, FejlTidspunkt, IndkaldelseId, MoedetilbudId);
             }
        }

        public async Task<Guid> CreateOmbooking(Guid indkaldelseId, CreateOmbookingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateOmbookingAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateOmbooking(Guid indkaldelseId, Action<CreateOmbookingRequestDtoWrapper>? action = null)
        {
            CreateOmbookingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateOmbookingInJobnetBookingV1Facade();
            action?.Invoke(input);
            CreateOmbookingRequestDto body = input.Build();

            return await CreateOmbooking(indkaldelseId, body);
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

        public async Task DeleteBooking(Guid indkaldelseId, DeleteBookingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteBookingAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task DeleteBooking(Guid indkaldelseId, Action<DeleteBookingRequestDtoWrapper>? action = null)
        {
            DeleteBookingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForDeleteBookingInJobnetBookingV1Facade();
            action?.Invoke(input);
            DeleteBookingRequestDto body = input.Build();

            await DeleteBooking(indkaldelseId, body);
        }

        public class DeleteBookingRequestDtoWrapper
        {
             public AflysningsaarsagTypeCodeList AflysningsaarsagType { get; set; }

             public DeleteBookingRequestDto Build()
             {
                 return new DeleteBookingRequestDto(AflysningsaarsagType);
             }
        }

        public async Task<GetOmbookingMoedetiderResponseDto> GetOmbookingMoedetider(Guid indkaldelseId, GetOmbookingMoedetiderRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.GetOmbookingMoedetiderAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<GetOmbookingMoedetiderResponseDto> GetOmbookingMoedetider(Guid indkaldelseId, Action<GetOmbookingMoedetiderRequestDtoWrapper>? action = null)
        {
            GetOmbookingMoedetiderRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetOmbookingMoedetiderInJobnetBookingV1Facade();
            action?.Invoke(input);
            GetOmbookingMoedetiderRequestDto body = input.Build();

            return await GetOmbookingMoedetider(indkaldelseId, body);
        }

        public class GetOmbookingMoedetiderRequestDtoWrapper
        {
             public DateTime StartMoedetidsinterval { get; set; }
             public DateTime SlutMoedetidsinterval { get; set; }
             public SamtaleformTypeCodeList? SamtaleformType { get; set; }
             public string EksterntId { get; set; }
             public Guid MoedetilbudId { get; set; }

             public GetOmbookingMoedetiderRequestDto Build()
             {
                 return new GetOmbookingMoedetiderRequestDto(EksterntId, MoedetilbudId, SamtaleformType, SlutMoedetidsinterval, StartMoedetidsinterval);
             }
        }

        public async Task<GetOmbookingSagsbehandlereResponseDto> GetOmbookingSagsbehandlere(Guid indkaldelseId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetOmbookingSagsbehandlereAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSelvbookingMoedetiderResponseDto> GetSelvbookingMoedetider(Guid moedetilbudId, GetSelvbookingMoedetiderRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.GetSelvbookingMoedetiderAsync(moedetilbudId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<GetSelvbookingMoedetiderResponseDto> GetSelvbookingMoedetider(Guid moedetilbudId, Action<GetSelvbookingMoedetiderRequestDtoWrapper>? action = null)
        {
            GetSelvbookingMoedetiderRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetSelvbookingMoedetiderInJobnetBookingV1Facade();
            action?.Invoke(input);
            GetSelvbookingMoedetiderRequestDto body = input.Build();

            return await GetSelvbookingMoedetider(moedetilbudId, body);
        }

        public class GetSelvbookingMoedetiderRequestDtoWrapper
        {
             public DateTime StartMoedetidsinterval { get; set; }
             public DateTime SlutMoedetidsinterval { get; set; }
             public SamtaleformTypeCodeList? SamtaleformType { get; set; }
             public string EksterntId { get; set; }

             public GetSelvbookingMoedetiderRequestDto Build()
             {
                 return new GetSelvbookingMoedetiderRequestDto(EksterntId, SamtaleformType, SlutMoedetidsinterval, StartMoedetidsinterval);
             }
        }

        public async Task<GetSelvbookingMoedetilbudResponseDto> GetSelvbookingMoedetilbud()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSelvbookingMoedetilbudAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetStraksbookingMoedetiderResponseDto> GetStraksbookingMoedetider()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetStraksbookingMoedetiderAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task SaveIndkaldelsesaccept(Guid indkaldelseId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SaveIndkaldelsesacceptAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        protected override JobnetBookingClient GetServiceClient(HttpClient httpClient) => new JobnetBookingClient(httpClient);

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
