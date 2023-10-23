#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.Company;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CompanyV1Facade : ServiceFacadeBase<CompanyClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public CompanyV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task CreateCompany(string cvr)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateCompanyAsync(cvr, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task CreateLogo(string cvr, CreateCompanyLogoRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateLogoAsync(cvr, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateLogo(string cvr, Action<CreateCompanyLogoRequestDtoWrapper>? action = null)
        {
            CreateCompanyLogoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateLogoInCompanyV1Facade();
            action?.Invoke(input);
            CreateCompanyLogoRequestDto body = input.Build();

            await CreateLogo(cvr, body);
        }

        public class CreateCompanyLogoRequestDtoWrapper
        {
             public CompanyLogoDto Logo { get; set; }

             public CreateCompanyLogoRequestDto Build()
             {
                 return new CreateCompanyLogoRequestDto(Logo);
             }
        }

        public async Task DeleteCompany(string cvr)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteCompanyAsync(cvr, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteLogo(string cvr)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteLogoAsync(cvr, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteLogoById(int id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteLogoByIdAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetCompanyResponseDto> GetCompany(string cvr, Boolean? includeContacts, Boolean? includeProductionUnits)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCompanyAsync(cvr, includeContacts, includeProductionUnits, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCompanyLockHistoryResponseDto> GetCompanyLockHistory(string cvr)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCompanyLockHistoryAsync(cvr, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCompanyStateResponseDto> GetCompanyState(string cvr)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCompanyStateAsync(cvr, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCompanyLogoResponseDto> GetLogo(string cvr)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetLogoAsync(cvr, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCompanyLogoByIdResponseDto> GetLogoById(int id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetLogoByIdAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task LockCompany(string cvr, LockCompanyRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.LockCompanyAsync(cvr, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task LockCompany(string cvr, Action<LockCompanyRequestDtoWrapper>? action = null)
        {
            LockCompanyRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForLockCompanyInCompanyV1Facade();
            action?.Invoke(input);
            LockCompanyRequestDto body = input.Build();

            await LockCompany(cvr, body);
        }

        public class LockCompanyRequestDtoWrapper
        {
             public string CaseworkerRid { get; set; }
             public Guid? CaseworkerUuid { get; set; }
             public string Reason { get; set; }

             public LockCompanyRequestDto Build()
             {
                 return new LockCompanyRequestDto(CaseworkerRid, CaseworkerUuid, Reason);
             }
        }

        public async Task<SearchCompaniesResponseDto> SearchCompanies(string cvr, string companyName, Boolean? includeLockedCompanies)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SearchCompaniesAsync(cvr, companyName, includeLockedCompanies, activeOrganisation, requestUserMetadata));
        }

        public async Task UnlockCompany(string cvr, UnlockCompanyRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UnlockCompanyAsync(cvr, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UnlockCompany(string cvr, Action<UnlockCompanyRequestDtoWrapper>? action = null)
        {
            UnlockCompanyRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUnlockCompanyInCompanyV1Facade();
            action?.Invoke(input);
            UnlockCompanyRequestDto body = input.Build();

            await UnlockCompany(cvr, body);
        }

        public class UnlockCompanyRequestDtoWrapper
        {
             public string CaseworkerRid { get; set; }
             public Guid? CaseworkerUuid { get; set; }
             public string Reason { get; set; }

             public UnlockCompanyRequestDto Build()
             {
                 return new UnlockCompanyRequestDto(CaseworkerRid, CaseworkerUuid, Reason);
             }
        }

        public async Task UpdateCaseworker(UpdateCaseworkerRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCaseworkerAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCaseworker(Action<UpdateCaseworkerRequestDtoWrapper>? action = null)
        {
            UpdateCaseworkerRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCaseworkerInCompanyV1Facade();
            action?.Invoke(input);
            UpdateCaseworkerRequestDto body = input.Build();

            await UpdateCaseworker(body);
        }

        public class UpdateCaseworkerRequestDtoWrapper
        {
             public CaseworkerDto Caseworker { get; set; }

             public UpdateCaseworkerRequestDto Build()
             {
                 return new UpdateCaseworkerRequestDto(Caseworker);
             }
        }

        public async Task UpdateCompany(string cvr, UpdateCompanyRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCompanyAsync(cvr, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCompany(string cvr, Action<UpdateCompanyRequestDtoWrapper>? action = null)
        {
            UpdateCompanyRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCompanyInCompanyV1Facade();
            action?.Invoke(input);
            UpdateCompanyRequestDto body = input.Build();

            await UpdateCompany(cvr, body);
        }

        public class UpdateCompanyRequestDtoWrapper
        {
             public CompanyDetailsUpdateDto CompanyDetails { get; set; }

             public UpdateCompanyRequestDto Build()
             {
                 return new UpdateCompanyRequestDto(CompanyDetails);
             }
        }

        public async Task UpdateLogo(string cvr, UpdateCompanyLogoRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateLogoAsync(cvr, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateLogo(string cvr, Action<UpdateCompanyLogoRequestDtoWrapper>? action = null)
        {
            UpdateCompanyLogoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateLogoInCompanyV1Facade();
            action?.Invoke(input);
            UpdateCompanyLogoRequestDto body = input.Build();

            await UpdateLogo(cvr, body);
        }

        public class UpdateCompanyLogoRequestDtoWrapper
        {
             public CompanyLogoDto Logo { get; set; }

             public UpdateCompanyLogoRequestDto Build()
             {
                 return new UpdateCompanyLogoRequestDto(Logo);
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
