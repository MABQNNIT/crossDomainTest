#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V2.Company;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CompanyV2Facade : ServiceFacadeBase<CompanyClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public CompanyV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task DeleteLock(string cvrNumber, string reason)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteLockAsync(cvrNumber, reason, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteLogo(string cvrNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteLogoAsync(cvrNumber, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetCompanyResponseDto> GetCompany(string cvrNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCompanyAsync(cvrNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetLockHistoryResponseDto> GetLockHistory(string cvrNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetLockHistoryAsync(cvrNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetLogoResponseDto> GetLogo(string cvrNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetLogoAsync(cvrNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task<SearchCompaniesResponseDto> SearchCompanies(string name, string cvrNumber, IEnumerable<VirksomhedslaasTypeCodeList> includeLocks, Boolean? includeClosed, int? pageSize, int? pageNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SearchCompaniesAsync(name, cvrNumber, includeLocks, includeClosed, pageSize, pageNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task SetLock(string cvrNumber, SetLockRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SetLockAsync(cvrNumber, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SetLock(string cvrNumber, Action<SetLockRequestDtoWrapper>? action = null)
        {
            SetLockRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSetLockInCompanyV2Facade();
            action?.Invoke(input);
            SetLockRequestDto body = input.Build();

            await SetLock(cvrNumber, body);
        }

        public class SetLockRequestDtoWrapper
        {
             public VirksomhedslaasTypeCodeList Lock { get; set; }
             public string Reason { get; set; }

             public SetLockRequestDto Build()
             {
                 return new SetLockRequestDto(Reason, Lock);
             }
        }

        public async Task SetLogo(string cvrNumber, SetLogoRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SetLogoAsync(cvrNumber, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SetLogo(string cvrNumber, Action<SetLogoRequestDtoWrapper>? action = null)
        {
            SetLogoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSetLogoInCompanyV2Facade();
            action?.Invoke(input);
            SetLogoRequestDto body = input.Build();

            await SetLogo(cvrNumber, body);
        }

        public class SetLogoRequestDtoWrapper
        {
             public Byte[] Logo { get; set; }

             public SetLogoRequestDto Build()
             {
                 return new SetLogoRequestDto(Logo);
             }
        }

        protected override CompanyClient GetServiceClient(HttpClient httpClient) => new CompanyClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.Actor.Authority.OrganisationCode, (OrganisationTypeCodeList)securityContext.Actor.Authority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.GetOriginalActor().Authority.OrganisationCode, (OrganisationTypeCodeList)securityContext.GetOriginalActor().Authority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto((RequestUserTypeCodeList)securityContext.Actor.Caller.CallerType, securityContext.Actor.Caller.Email, securityContext.Actor.Caller.Identifier, securityContext.Actor.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
