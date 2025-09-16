#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.ClientApi.V2.FagprofessionelKontakt;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class FagprofessionelKontaktV2Facade : ServiceFacadeBase<FagprofessionelKontaktClient>
    {
        private readonly IBorgerkommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerkommunikationEndpointProvider _endpointProvider;

        public FagprofessionelKontaktV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerkommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerkommunikationEndpointProvider>();
        }

        public async Task<CreateFagprofessionelKontaktResponseDto> CreateFagprofessionelKontakt(CreateFagprofessionelKontaktRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateFagprofessionelKontaktAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateFagprofessionelKontaktResponseDto> CreateFagprofessionelKontakt(Action<CreateFagprofessionelKontaktRequestDtoWrapper>? action = null)
        {
            CreateFagprofessionelKontaktRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateFagprofessionelKontaktInFagprofessionelKontaktV2Facade();
            action?.Invoke(input);
            CreateFagprofessionelKontaktRequestDto body = input.Build();

            return await CreateFagprofessionelKontakt(body);
        }

        public class CreateFagprofessionelKontaktRequestDtoWrapper
        {
             public string FagprofessionelKontaktNavn { get; set; }
             public FagprofessionelKontaktTypeCodeList FagprofessionelKontaktType { get; set; }
             public string EksternKontaktReference { get; set; }
             public string Telefonnummer { get; set; }
             public string Mobilnummer { get; set; }
             public string Emailadresse { get; set; }
             public AnsvarligMyndighedDto AnsvarligMyndighedDto { get; set; }
             public Guid? FagprofessionelKontaktId { get; set; }

             public CreateFagprofessionelKontaktRequestDto Build()
             {
                 return new CreateFagprofessionelKontaktRequestDto(AnsvarligMyndighedDto, EksternKontaktReference, Emailadresse, FagprofessionelKontaktId, FagprofessionelKontaktNavn, FagprofessionelKontaktType, Mobilnummer, Telefonnummer);
             }
        }

        public async Task<CreateFagprofessionelKontaktForBorgerResponseDto> CreateFagprofessionelKontaktForBorger(CreateFagprofessionelKontaktForBorgerRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateFagprofessionelKontaktForBorgerAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateFagprofessionelKontaktForBorgerResponseDto> CreateFagprofessionelKontaktForBorger(Action<CreateFagprofessionelKontaktForBorgerRequestDtoWrapper>? action = null)
        {
            CreateFagprofessionelKontaktForBorgerRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateFagprofessionelKontaktForBorgerInFagprofessionelKontaktV2Facade();
            action?.Invoke(input);
            CreateFagprofessionelKontaktForBorgerRequestDto body = input.Build();

            return await CreateFagprofessionelKontaktForBorger(body);
        }

        public class CreateFagprofessionelKontaktForBorgerRequestDtoWrapper
        {
             public Guid FagprofessionelKontaktId { get; set; }
             public FagprofessionelKontaktRolleTypeCodeList FagprofessionelKontaktRolleType { get; set; }
             public DateTime StartDato { get; set; }
             public DateTime? SlutDato { get; set; }
             public string KommentarTilBorger { get; set; }
             public string KommentarTilSagsbehandler { get; set; }
             public Boolean KontaktSkalVisesForBorger { get; set; }

             public CreateFagprofessionelKontaktForBorgerRequestDto Build()
             {
                 return new CreateFagprofessionelKontaktForBorgerRequestDto(FagprofessionelKontaktId, FagprofessionelKontaktRolleType, KommentarTilBorger, KommentarTilSagsbehandler, KontaktSkalVisesForBorger, SlutDato, StartDato);
             }
        }

        public async Task CreateFagprofessionelleKontakter(OpdateringFagprofessionelleKontakterRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateFagprofessionelleKontakterAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateFagprofessionelleKontakter(Action<OpdateringFagprofessionelleKontakterRequestDtoWrapper>? action = null)
        {
            OpdateringFagprofessionelleKontakterRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateFagprofessionelleKontakterInFagprofessionelKontaktV2Facade();
            action?.Invoke(input);
            OpdateringFagprofessionelleKontakterRequestDto body = input.Build();

            await CreateFagprofessionelleKontakter(body);
        }

        public class OpdateringFagprofessionelleKontakterRequestDtoWrapper
        {
             public ICollection<MassePersonFagprofessionelKontaktDto> FagprofessionelKontaktRelationer { get; set; }
             public MasseFagprofessionelKontaktDto FagprofessionelKontakt { get; set; }

             public OpdateringFagprofessionelleKontakterRequestDto Build()
             {
                 return new OpdateringFagprofessionelleKontakterRequestDto(FagprofessionelKontakt, FagprofessionelKontaktRelationer);
             }
        }

        public async Task DeleteFagprofessionelKontakt(DeleteFagprofessionelKontaktRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteFagprofessionelKontaktAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task DeleteFagprofessionelKontakt(Action<DeleteFagprofessionelKontaktRequestDtoWrapper>? action = null)
        {
            DeleteFagprofessionelKontaktRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForDeleteFagprofessionelKontaktInFagprofessionelKontaktV2Facade();
            action?.Invoke(input);
            DeleteFagprofessionelKontaktRequestDto body = input.Build();

            await DeleteFagprofessionelKontakt(body);
        }

        public class DeleteFagprofessionelKontaktRequestDtoWrapper
        {
             public Guid FagprofessionelKontaktId { get; set; }
             public AnsvarligMyndighedDto AnsvarligMyndighed { get; set; }

             public DeleteFagprofessionelKontaktRequestDto Build()
             {
                 return new DeleteFagprofessionelKontaktRequestDto(AnsvarligMyndighed, FagprofessionelKontaktId);
             }
        }

        public async Task<GetFagprofessionelKontaktForAnsvarligMyndighedResponseDto> GetFagprofessionelKontaktForOrganisation(OrganisationTypeCodeList organisationType, string organisationCode)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetFagprofessionelKontaktForOrganisationAsync(organisationType, organisationCode, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetFagprofessionelKontaktForBorgerResponseDto> GetProfessionalContactForCitizen(Guid fagprofessionelKontaktRelationId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetProfessionalContactForCitizenAsync(fagprofessionelKontaktRelationId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetFagprofessionelKontaktForBorgerResponseDto> GetProfessionalContactsForCitizen()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetProfessionalContactsForCitizenAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateFagprofessionelKontakt(UpdateFagprofessionelKontaktRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateFagprofessionelKontaktAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateFagprofessionelKontakt(Action<UpdateFagprofessionelKontaktRequestDtoWrapper>? action = null)
        {
            UpdateFagprofessionelKontaktRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateFagprofessionelKontaktInFagprofessionelKontaktV2Facade();
            action?.Invoke(input);
            UpdateFagprofessionelKontaktRequestDto body = input.Build();

            await UpdateFagprofessionelKontakt(body);
        }

        public class UpdateFagprofessionelKontaktRequestDtoWrapper
        {
             public string FagprofessionelKontaktNavn { get; set; }
             public FagprofessionelKontaktTypeCodeList FagprofessionelKontaktType { get; set; }
             public string EksternKontaktReference { get; set; }
             public string Telefonnummer { get; set; }
             public string Mobilnummer { get; set; }
             public string Emailadresse { get; set; }
             public AnsvarligMyndighedDto AnsvarligMyndighedDto { get; set; }
             public Guid FagprofessionelKontaktId { get; set; }

             public UpdateFagprofessionelKontaktRequestDto Build()
             {
                 return new UpdateFagprofessionelKontaktRequestDto(AnsvarligMyndighedDto, EksternKontaktReference, Emailadresse, FagprofessionelKontaktId, FagprofessionelKontaktNavn, FagprofessionelKontaktType, Mobilnummer, Telefonnummer);
             }
        }

        public async Task UpdateFagprofessionelKontaktForBorger(UpdateFagprofessionelKontaktForBorgerRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateFagprofessionelKontaktForBorgerAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateFagprofessionelKontaktForBorger(Action<UpdateFagprofessionelKontaktForBorgerRequestDtoWrapper>? action = null)
        {
            UpdateFagprofessionelKontaktForBorgerRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateFagprofessionelKontaktForBorgerInFagprofessionelKontaktV2Facade();
            action?.Invoke(input);
            UpdateFagprofessionelKontaktForBorgerRequestDto body = input.Build();

            await UpdateFagprofessionelKontaktForBorger(body);
        }

        public class UpdateFagprofessionelKontaktForBorgerRequestDtoWrapper
        {
             public Guid FagprofessionelKontaktId { get; set; }
             public FagprofessionelKontaktRolleTypeCodeList FagprofessionelKontaktRolleType { get; set; }
             public DateTime StartDato { get; set; }
             public DateTime? SlutDato { get; set; }
             public string KommentarTilBorger { get; set; }
             public string KommentarTilSagsbehandler { get; set; }
             public Boolean KontaktSkalVisesForBorger { get; set; }
             public Guid FagprofessionelKontaktRelationId { get; set; }

             public UpdateFagprofessionelKontaktForBorgerRequestDto Build()
             {
                 return new UpdateFagprofessionelKontaktForBorgerRequestDto(FagprofessionelKontaktId, FagprofessionelKontaktRelationId, FagprofessionelKontaktRolleType, KommentarTilBorger, KommentarTilSagsbehandler, KontaktSkalVisesForBorger, SlutDato, StartDato);
             }
        }

        public async Task UpdateFagprofessionelleKontakter(OpdateringFagprofessionelleKontakterRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateFagprofessionelleKontakterAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateFagprofessionelleKontakter(Action<OpdateringFagprofessionelleKontakterRequestDtoWrapper>? action = null)
        {
            OpdateringFagprofessionelleKontakterRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateFagprofessionelleKontakterInFagprofessionelKontaktV2Facade();
            action?.Invoke(input);
            OpdateringFagprofessionelleKontakterRequestDto body = input.Build();

            await UpdateFagprofessionelleKontakter(body);
        }

        protected override FagprofessionelKontaktClient GetServiceClient(HttpClient httpClient) => new FagprofessionelKontaktClient(httpClient);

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
