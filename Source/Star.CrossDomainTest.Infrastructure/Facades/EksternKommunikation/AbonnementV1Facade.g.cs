#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.Abonnement;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AbonnementV1Facade : ServiceFacadeBase<AbonnementClient>
    {
        private readonly IEksternKommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IEksternKommunikationEndpointProvider _endpointProvider;

        public AbonnementV1Facade(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksternKommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksternKommunikationEndpointProvider>();
        }

        public async Task<Guid> CreateAbonnement(CreateAbonnementRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateAbonnementAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateAbonnement(Action<CreateAbonnementRequestDtoWrapper>? action = null)
        {
            CreateAbonnementRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAbonnementInAbonnementV1Facade();
            action?.Invoke(input);
            CreateAbonnementRequestDto body = input.Build();

            return await CreateAbonnement(body);
        }

        public class CreateAbonnementRequestDtoWrapper
        {
             public string WebhookUrl { get; set; }
             public DateTime StartDato { get; set; }
             public DateTime? SlutDato { get; set; }
             public int BeskedTypeId { get; set; }

             public CreateAbonnementRequestDto Build()
             {
                 return new CreateAbonnementRequestDto(BeskedTypeId, SlutDato, StartDato, WebhookUrl);
             }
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

             public CreateAbonnerendeSystemRequestDto Build()
             {
                 return new CreateAbonnerendeSystemRequestDto(BaseUrl, Navn);
             }
        }

        public async Task<GetAbonnementResponseDto> GetAbonnementer()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAbonnementerAsync(activeOrganisation, requestUserMetadata));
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

        public async Task UpdateAbonnement(Guid abonnementIdentifier, UpdateAbonnementRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAbonnementAsync(abonnementIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAbonnement(Guid abonnementIdentifier, Action<UpdateAbonnementRequestDtoWrapper>? action = null)
        {
            UpdateAbonnementRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAbonnementInAbonnementV1Facade();
            action?.Invoke(input);
            UpdateAbonnementRequestDto body = input.Build();

            await UpdateAbonnement(abonnementIdentifier, body);
        }

        public class UpdateAbonnementRequestDtoWrapper
        {
             public string WebhookUrl { get; set; }
             public DateTime StartDato { get; set; }
             public DateTime? SlutDato { get; set; }

             public UpdateAbonnementRequestDto Build()
             {
                 return new UpdateAbonnementRequestDto(SlutDato, StartDato, WebhookUrl);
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

             public UpdateAbonnerendeSystemRequestDto Build()
             {
                 return new UpdateAbonnerendeSystemRequestDto(BaseUrl, Navn);
             }
        }

        protected override AbonnementClient GetServiceClient(HttpClient httpClient) => new AbonnementClient(httpClient);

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
