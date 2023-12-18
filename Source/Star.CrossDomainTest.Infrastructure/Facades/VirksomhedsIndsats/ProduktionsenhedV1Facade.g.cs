#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.Produktionsenhed;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class ProduktionsenhedV1Facade : ServiceFacadeBase<ProduktionsenhedClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public ProduktionsenhedV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task DeleteLogo(string pNummer)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteLogoAsync(pNummer, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetLogoResponseDto> GetLogo(string pNummer)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetLogoAsync(pNummer, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetProduktionsenhedResponseDto> GetProduktionsenhed(string pNummer)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetProduktionsenhedAsync(pNummer, activeOrganisation, requestUserMetadata));
        }

        public async Task SetLogo(string pNummer, SetLogoRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SetLogoAsync(pNummer, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SetLogo(string pNummer, Action<SetLogoRequestDtoWrapper>? action = null)
        {
            SetLogoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSetLogoInProduktionsenhedV1Facade();
            action?.Invoke(input);
            SetLogoRequestDto body = input.Build();

            await SetLogo(pNummer, body);
        }

        public class SetLogoRequestDtoWrapper
        {
             public Byte[] Logo { get; set; }

             public SetLogoRequestDto Build()
             {
                 return new SetLogoRequestDto(Logo);
             }
        }

        public async Task<SoegProduktionsenhederResponseDto> SoegProduktionsenheder(string navn, string cvrNummer, Boolean? inkluderSlettede)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SoegProduktionsenhederAsync(navn, cvrNummer, inkluderSlettede, activeOrganisation, requestUserMetadata));
        }

        protected override ProduktionsenhedClient GetServiceClient(HttpClient httpClient) => new ProduktionsenhedClient(httpClient);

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
