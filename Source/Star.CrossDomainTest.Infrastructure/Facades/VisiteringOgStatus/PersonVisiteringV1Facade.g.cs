#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VisiteringOgStatus.ClientApi.Shared;
using Star.VisiteringOgStatus.ClientApi.V1.PersonVisitering;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class PersonVisiteringV1Facade : ServiceFacadeBase<PersonVisiteringClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public PersonVisiteringV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<Guid> CreateKontaktgruppe(Guid kontaktgruppeId, CreateKontaktgruppeRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateKontaktgruppeAsync(civilRegistrationIdentifier, kontaktgruppeId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateKontaktgruppe(Guid kontaktgruppeId, Action<CreateKontaktgruppeRequestDtoWrapper>? action = null)
        {
            CreateKontaktgruppeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateKontaktgruppeInPersonVisiteringV1Facade();
            action?.Invoke(input);
            CreateKontaktgruppeRequestDto body = input.Build();

            return await CreateKontaktgruppe(kontaktgruppeId, body);
        }

        public class CreateKontaktgruppeRequestDtoWrapper
        {
             public ContactGroupTypeCodeList ContactGroupTypeIdentifier { get; set; }
             public DateTime? ContactGroupEventTime { get; set; }
             public DateTime ContactGroupStartTime { get; set; }
             public DateTime? ContactGroupEndTime { get; set; }

             public CreateKontaktgruppeRequestDto Build()
             {
                 return new CreateKontaktgruppeRequestDto(ContactGroupEventTime, ContactGroupTypeIdentifier, ContactGroupEndTime, ContactGroupStartTime);
             }
        }

        public async Task<Guid> CreateKontaktgruppe(CreateKontaktgruppeRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateKontaktgruppeAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateKontaktgruppe(Action<CreateKontaktgruppeRequestDtoWrapper>? action = null)
        {
            CreateKontaktgruppeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateKontaktgruppeInPersonVisiteringV1Facade();
            action?.Invoke(input);
            CreateKontaktgruppeRequestDto body = input.Build();

            return await CreateKontaktgruppe(body);
        }

        public async Task<Guid> CreatePersonkategori(Guid personkategoriId, CreatePersonkategoriRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreatePersonkategoriAsync(civilRegistrationIdentifier, personkategoriId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreatePersonkategori(Guid personkategoriId, Action<CreatePersonkategoriRequestDtoWrapper>? action = null)
        {
            CreatePersonkategoriRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreatePersonkategoriInPersonVisiteringV1Facade();
            action?.Invoke(input);
            CreatePersonkategoriRequestDto body = input.Build();

            return await CreatePersonkategori(personkategoriId, body);
        }

        public class CreatePersonkategoriRequestDtoWrapper
        {
             public PersonCategoryTypeCodeList KategoriType { get; set; }
             public DateTime Haendelsestidspunkt { get; set; }

             public CreatePersonkategoriRequestDto Build()
             {
                 return new CreatePersonkategoriRequestDto(Haendelsestidspunkt, KategoriType);
             }
        }

        public async Task<Guid> CreatePersonkategori(CreatePersonkategoriRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreatePersonkategoriAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreatePersonkategori(Action<CreatePersonkategoriRequestDtoWrapper>? action = null)
        {
            CreatePersonkategoriRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreatePersonkategoriInPersonVisiteringV1Facade();
            action?.Invoke(input);
            CreatePersonkategoriRequestDto body = input.Build();

            return await CreatePersonkategori(body);
        }

        public async Task<GetKontaktgrupperResponseDto> GetKontaktgruppe(Guid kontaktgruppeId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetKontaktgruppeAsync(civilRegistrationIdentifier, kontaktgruppeId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetKontaktgruppeHistorikResponseDto> GetKontaktgruppeHistorik()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetKontaktgruppeHistorikAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetKontaktgrupperResponseDto> GetKontaktgrupper()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetKontaktgrupperAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPersonkategorierResponseDto> GetPersonkategori(Guid personkategoriId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonkategoriAsync(civilRegistrationIdentifier, personkategoriId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPersonkategorierResponseDto> GetPersonkategorier()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonkategorierAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPersonkategoriHistorikResponseDto> GetPersonkategoriHistorik()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonkategoriHistorikAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateKontaktgruppe(Guid kontaktgruppeId, UpdateKontaktgruppeRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateKontaktgruppeAsync(civilRegistrationIdentifier, kontaktgruppeId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateKontaktgruppe(Guid kontaktgruppeId, Action<UpdateKontaktgruppeRequestDtoWrapper>? action = null)
        {
            UpdateKontaktgruppeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateKontaktgruppeInPersonVisiteringV1Facade();
            action?.Invoke(input);
            UpdateKontaktgruppeRequestDto body = input.Build();

            await UpdateKontaktgruppe(kontaktgruppeId, body);
        }

        public class UpdateKontaktgruppeRequestDtoWrapper
        {
             public DateTime? ContactGroupEndTime { get; set; }
             public string CorrectionComment { get; set; }

             public UpdateKontaktgruppeRequestDto Build()
             {
                 return new UpdateKontaktgruppeRequestDto(CorrectionComment, ContactGroupEndTime);
             }
        }

        public async Task UpdatePersonkategori(Guid personkategoriId, UpdatePersonkategoriRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdatePersonkategoriAsync(civilRegistrationIdentifier, personkategoriId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdatePersonkategori(Guid personkategoriId, Action<UpdatePersonkategoriRequestDtoWrapper>? action = null)
        {
            UpdatePersonkategoriRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdatePersonkategoriInPersonVisiteringV1Facade();
            action?.Invoke(input);
            UpdatePersonkategoriRequestDto body = input.Build();

            await UpdatePersonkategori(personkategoriId, body);
        }

        public class UpdatePersonkategoriRequestDtoWrapper
        {
             public string Berigtigelseskommentar { get; set; }

             public UpdatePersonkategoriRequestDto Build()
             {
                 return new UpdatePersonkategoriRequestDto(Berigtigelseskommentar);
             }
        }

        protected override PersonVisiteringClient GetServiceClient(HttpClient httpClient) => new PersonVisiteringClient(httpClient);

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
