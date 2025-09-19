#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.JobSearch.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.ClientApi.V1.Integrationslov;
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
    public partial class IntegrationslovV1Facade : ServiceFacadeBase<IntegrationslovClient>
    {
        private readonly IBorgerindsatsDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerindsatsEndpointProvider _endpointProvider;

        public IntegrationslovV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerindsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerindsatsEndpointProvider>();
        }

        public async Task AfslutKontrakt(Guid integrationslovsdataIdentifier, AfslutKontraktRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.AfslutKontraktAsync(civilRegistrationIdentifier, integrationslovsdataIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task AfslutKontrakt(Guid integrationslovsdataIdentifier, Action<AfslutKontraktRequestDtoWrapper>? action = null)
        {
            AfslutKontraktRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForAfslutKontraktInIntegrationslovV1Facade();
            action?.Invoke(input);
            AfslutKontraktRequestDto body = input.Build();

            await AfslutKontrakt(integrationslovsdataIdentifier, body);
        }

        public class AfslutKontraktRequestDtoWrapper
        {
             public DateTime KontraktSlutdato { get; set; }
             public string Kommentar { get; set; }

             public AfslutKontraktRequestDto Build()
             {
                 return new AfslutKontraktRequestDto(Kommentar, KontraktSlutdato);
             }
        }

        public async Task AfslutSenesteKontrakt(AfslutKontraktRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.AfslutSenesteKontraktAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task AfslutSenesteKontrakt(Action<AfslutKontraktRequestDtoWrapper>? action = null)
        {
            AfslutKontraktRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForAfslutSenesteKontraktInIntegrationslovV1Facade();
            action?.Invoke(input);
            AfslutKontraktRequestDto body = input.Build();

            await AfslutSenesteKontrakt(body);
        }

        public async Task<Guid> CreateIntegrationslovsdata(CreateIntegrationslovsdataRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateIntegrationslovsdataAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateIntegrationslovsdata(Action<CreateIntegrationslovsdataRequestDtoWrapper>? action = null)
        {
            CreateIntegrationslovsdataRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateIntegrationslovsdataInIntegrationslovV1Facade();
            action?.Invoke(input);
            CreateIntegrationslovsdataRequestDto body = input.Build();

            return await CreateIntegrationslovsdata(body);
        }

        public class CreateIntegrationslovsdataRequestDtoWrapper
        {
             public Guid? IntegrationslovsdataIdentifier { get; set; }
             public KontraktvarighedDto Kontraktvarighed { get; set; }
             public ICollection<SprogDto> Borgersprog { get; set; }
             public CreateUddannelseDto Uddannelse { get; set; }
             public CreateHelbredstilstandDto Helbredstilstand { get; set; }
             public CreateHelbredsvurderingDto Helbredsvurdering { get; set; }
             public CreateKontraktDto Kontrakt { get; set; }
             public string KoordinerendeForvaltning { get; set; }
             public string Kommentar { get; set; }

             public CreateIntegrationslovsdataRequestDto Build()
             {
                 return new CreateIntegrationslovsdataRequestDto(Borgersprog, Helbredstilstand, Helbredsvurdering, IntegrationslovsdataIdentifier, Kommentar, Kontrakt, Kontraktvarighed, KoordinerendeForvaltning, Uddannelse);
             }
        }

        public async Task<GetIntegrationslovsdataResponseDto> GetIntegrationslovsdata(Guid integrationslovsdataIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetIntegrationslovsdataAsync(civilRegistrationIdentifier, integrationslovsdataIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetIntegrationslovsdataResponseDto> GetSenesteIntegrationslovsdata()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSenesteIntegrationslovsdataAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override IntegrationslovClient GetServiceClient(HttpClient httpClient) => new IntegrationslovClient(httpClient);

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
