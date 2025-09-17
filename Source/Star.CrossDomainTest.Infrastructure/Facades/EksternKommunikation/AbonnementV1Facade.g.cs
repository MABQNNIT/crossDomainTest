#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.EksternKommunikation.CodeLists;
using Star.Foundation.CodeLists;
using Star.EksternKommunikation.ClientApi.V1.Abonnement;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AbonnementV1Facade : ServiceFacadeBase<AbonnementClient>
    {
        private readonly IEksternKommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IEksternKommunikationEndpointProvider _endpointProvider;

        public AbonnementV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksternKommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksternKommunikationEndpointProvider>();
        }

        public async Task<Guid> CreateAbonnerendeSystem(CreateAbonnerendeSystemRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateAbonnerendeSystemAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateAbonnerendeSystem(Action<CreateAbonnerendeSystemRequestDtoWrapper>? action = null)
        {
            CreateAbonnerendeSystemRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAbonnerendeSystemInAbonnementV1Facade();
            action?.Invoke(input);
            CreateAbonnerendeSystemRequestDto body = input.Build();

            return await CreateAbonnerendeSystem(body);
        }

        public class CreateAbonnerendeSystemRequestDtoWrapper
        {
             public string Navn { get; set; }
             public string BaseUrl { get; set; }
             public string Emailadresse { get; set; }
             public ClientSystemTypeCodeList EjersystemType { get; set; }

             public CreateAbonnerendeSystemRequestDto Build()
             {
                 return new CreateAbonnerendeSystemRequestDto(BaseUrl, EjersystemType, Emailadresse, Navn);
             }
        }

        public async Task DeleteAbonnerendeSystem(Guid systemIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteAbonnerendeSystemAsync(systemIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetAbonnementResponseDto> GetAbonnementer(Guid? subscriberSystemIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAbonnementerAsync(subscriberSystemIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<AbonnerendeSystemDto> GetAbonnerendeSystem(Guid systemIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAbonnerendeSystemAsync(systemIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetAbonnerendeSystemResponseDto> GetAbonnerendeSystemer()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAbonnerendeSystemerAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task SyncAbonnementer(SyncAbonnementRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SyncAbonnementerAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SyncAbonnementer(Action<SyncAbonnementRequestDtoWrapper>? action = null)
        {
            SyncAbonnementRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSyncAbonnementerInAbonnementV1Facade();
            action?.Invoke(input);
            SyncAbonnementRequestDto body = input.Build();

            await SyncAbonnementer(body);
        }

        public class SyncAbonnementRequestDtoWrapper
        {
             public Guid SystemIdentifier { get; set; }
             public ICollection<SyncAbonnementDto> Abonnementer { get; set; }

             public SyncAbonnementRequestDto Build()
             {
                 return new SyncAbonnementRequestDto(Abonnementer, SystemIdentifier);
             }
        }

        public async Task UpdateAbonnerendeSystem(Guid systemIdentifier, UpdateAbonnerendeSystemRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAbonnerendeSystemAsync(systemIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAbonnerendeSystem(Guid systemIdentifier, Action<UpdateAbonnerendeSystemRequestDtoWrapper>? action = null)
        {
            UpdateAbonnerendeSystemRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAbonnerendeSystemInAbonnementV1Facade();
            action?.Invoke(input);
            UpdateAbonnerendeSystemRequestDto body = input.Build();

            await UpdateAbonnerendeSystem(systemIdentifier, body);
        }

        public class UpdateAbonnerendeSystemRequestDtoWrapper
        {
             public string Navn { get; set; }
             public string BaseUrl { get; set; }
             public string Emailadresse { get; set; }

             public UpdateAbonnerendeSystemRequestDto Build()
             {
                 return new UpdateAbonnerendeSystemRequestDto(BaseUrl, Emailadresse, Navn);
             }
        }

        protected override AbonnementClient GetServiceClient(HttpClient httpClient) => new AbonnementClient(httpClient);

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
