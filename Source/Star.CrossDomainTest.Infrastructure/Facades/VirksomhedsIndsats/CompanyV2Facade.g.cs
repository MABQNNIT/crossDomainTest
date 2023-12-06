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

        public async Task DeleteCompanyLogo(string cvrNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteCompanyLogoAsync(cvrNumber, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetCompanyResponseDto> GetCompany(string cvrNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCompanyAsync(cvrNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCompanyLockHistoryResponseDto> GetCompanyLockHistory(string cvrNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCompanyLockHistoryAsync(cvrNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCompanyLogoResponseDto> GetCompanyLogo(string cvrNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCompanyLogoAsync(cvrNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task LockCompany(string cvrNumber, LockCompanyRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.LockCompanyAsync(cvrNumber, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task LockCompany(string cvrNumber, Action<LockCompanyRequestDtoWrapper>? action = null)
        {
            LockCompanyRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForLockCompanyInCompanyV2Facade();
            action?.Invoke(input);
            LockCompanyRequestDto body = input.Build();

            await LockCompany(cvrNumber, body);
        }

        public class LockCompanyRequestDtoWrapper
        {
             public string Reason { get; set; }

             public LockCompanyRequestDto Build()
             {
                 return new LockCompanyRequestDto(Reason);
             }
        }

        public async Task<SearchCompaniesResponseDto> SearchCompanies(string name, Boolean? includeLocked, Boolean? includeDeleted)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SearchCompaniesAsync(name, includeLocked, includeDeleted, activeOrganisation, requestUserMetadata));
        }

        public async Task SetCompanyLogo(string cvrNumber, SetCompanyLogoRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SetCompanyLogoAsync(cvrNumber, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SetCompanyLogo(string cvrNumber, Action<SetCompanyLogoRequestDtoWrapper>? action = null)
        {
            SetCompanyLogoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSetCompanyLogoInCompanyV2Facade();
            action?.Invoke(input);
            SetCompanyLogoRequestDto body = input.Build();

            await SetCompanyLogo(cvrNumber, body);
        }

        public class SetCompanyLogoRequestDtoWrapper
        {
             public Byte[] Logo { get; set; }

             public SetCompanyLogoRequestDto Build()
             {
                 return new SetCompanyLogoRequestDto(Logo);
             }
        }

        public async Task UnlockCompany(string cvrNumber, UnlockCompanyRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UnlockCompanyAsync(cvrNumber, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UnlockCompany(string cvrNumber, Action<UnlockCompanyRequestDtoWrapper>? action = null)
        {
            UnlockCompanyRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUnlockCompanyInCompanyV2Facade();
            action?.Invoke(input);
            UnlockCompanyRequestDto body = input.Build();

            await UnlockCompany(cvrNumber, body);
        }

        public class UnlockCompanyRequestDtoWrapper
        {
             public string Reason { get; set; }

             public UnlockCompanyRequestDto Build()
             {
                 return new UnlockCompanyRequestDto(Reason);
             }
        }

        protected override CompanyClient GetServiceClient(HttpClient httpClient) => new CompanyClient(httpClient);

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
