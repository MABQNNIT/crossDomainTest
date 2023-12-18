#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.Virksomhed;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class VirksomhedV1Facade : ServiceFacadeBase<VirksomhedClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public VirksomhedV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task DeleteLogo(string cvrNummer)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteLogoAsync(cvrNummer, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteLaas(string cvrNummer, string aarsag)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteLaasAsync(cvrNummer, aarsag, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetLogoResponseDto> GetLogo(string cvrNummer)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetLogoAsync(cvrNummer, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetLaasehistorikResponseDto> GetLaasehistorik(string cvrNummer)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetLaasehistorikAsync(cvrNummer, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetVirksomhedResponseDto> GetVirksomhed(string cvrNummer)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetVirksomhedAsync(cvrNummer, activeOrganisation, requestUserMetadata));
        }

        public async Task SetLogo(string cvrNummer, SetLogoRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SetLogoAsync(cvrNummer, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SetLogo(string cvrNummer, Action<SetLogoRequestDtoWrapper>? action = null)
        {
            SetLogoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSetLogoInVirksomhedV1Facade();
            action?.Invoke(input);
            SetLogoRequestDto body = input.Build();

            await SetLogo(cvrNummer, body);
        }

        public class SetLogoRequestDtoWrapper
        {
             public Byte[] Logo { get; set; }

             public SetLogoRequestDto Build()
             {
                 return new SetLogoRequestDto(Logo);
             }
        }

        public async Task SetLaas(string cvrNummer, SetLaasRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SetLaasAsync(cvrNummer, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SetLaas(string cvrNummer, Action<SetLaasRequestDtoWrapper>? action = null)
        {
            SetLaasRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSetLaasInVirksomhedV1Facade();
            action?.Invoke(input);
            SetLaasRequestDto body = input.Build();

            await SetLaas(cvrNummer, body);
        }

        public class SetLaasRequestDtoWrapper
        {
             public VirksomhedslaasTypeCodeList Laas { get; set; }
             public string Aarsag { get; set; }

             public SetLaasRequestDto Build()
             {
                 return new SetLaasRequestDto(Laas, Aarsag);
             }
        }

        public async Task<SoegVirksomhederResponseDto> SoegVirksomheder(string name, IEnumerable<VirksomhedslaasTypeCodeList> laase, Boolean? inkluderSlettede)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SoegVirksomhederAsync(name, laase, inkluderSlettede, activeOrganisation, requestUserMetadata));
        }

        protected override VirksomhedClient GetServiceClient(HttpClient httpClient) => new VirksomhedClient(httpClient);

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
