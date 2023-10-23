#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.CompanyProductionUnit;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CompanyProductionUnitV1Facade : ServiceFacadeBase<CompanyProductionUnitClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public CompanyProductionUnitV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task CreateLogo(string pNumber, CreateProductionUnitLogoRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateLogoAsync(pNumber, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateLogo(string pNumber, Action<CreateProductionUnitLogoRequestDtoWrapper>? action = null)
        {
            CreateProductionUnitLogoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateLogoInCompanyProductionUnitV1Facade();
            action?.Invoke(input);
            CreateProductionUnitLogoRequestDto body = input.Build();

            await CreateLogo(pNumber, body);
        }

        public class CreateProductionUnitLogoRequestDtoWrapper
        {
             public ProductionUnitLogoDto Logo { get; set; }

             public CreateProductionUnitLogoRequestDto Build()
             {
                 return new CreateProductionUnitLogoRequestDto(Logo);
             }
        }

        public async Task CreateProductionUnit(string pNumber, CreateProductionUnitRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateProductionUnitAsync(pNumber, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateProductionUnit(string pNumber, Action<CreateProductionUnitRequestDtoWrapper>? action = null)
        {
            CreateProductionUnitRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateProductionUnitInCompanyProductionUnitV1Facade();
            action?.Invoke(input);
            CreateProductionUnitRequestDto body = input.Build();

            await CreateProductionUnit(pNumber, body);
        }

        public class CreateProductionUnitRequestDtoWrapper
        {
             public string CvrNumber { get; set; }
             public CreateProductionUnitDto ProductionUnit { get; set; }

             public CreateProductionUnitRequestDto Build()
             {
                 return new CreateProductionUnitRequestDto(CvrNumber, ProductionUnit);
             }
        }

        public async Task DeleteLogo(string pNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteLogoAsync(pNumber, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteLogoById(int id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteLogoByIdAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteProductionUnit(string pNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteProductionUnitAsync(pNumber, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetProductionUnitLogoResponseDto> GetLogo(string pNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetLogoAsync(pNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetProductionUnitLogoByIdResponseDto> GetLogoById(int id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetLogoByIdAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetProductionUnitResponseDto> GetProductionUnit(string pNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetProductionUnitAsync(pNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task<SearchProductionUnitsResponseDto> SearchProductionUnits(string pNumber, string name, Boolean? includeLockedCompanies)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SearchProductionUnitsAsync(pNumber, name, includeLockedCompanies, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateLogo(string pNumber, UpdateProductionUnitLogoRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateLogoAsync(pNumber, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateLogo(string pNumber, Action<UpdateProductionUnitLogoRequestDtoWrapper>? action = null)
        {
            UpdateProductionUnitLogoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateLogoInCompanyProductionUnitV1Facade();
            action?.Invoke(input);
            UpdateProductionUnitLogoRequestDto body = input.Build();

            await UpdateLogo(pNumber, body);
        }

        public class UpdateProductionUnitLogoRequestDtoWrapper
        {
             public ProductionUnitLogoDto Logo { get; set; }

             public UpdateProductionUnitLogoRequestDto Build()
             {
                 return new UpdateProductionUnitLogoRequestDto(Logo);
             }
        }

        public async Task UpdateProductionUnit(string pNumber, UpdateProductionUnitRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateProductionUnitAsync(pNumber, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateProductionUnit(string pNumber, Action<UpdateProductionUnitRequestDtoWrapper>? action = null)
        {
            UpdateProductionUnitRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateProductionUnitInCompanyProductionUnitV1Facade();
            action?.Invoke(input);
            UpdateProductionUnitRequestDto body = input.Build();

            await UpdateProductionUnit(pNumber, body);
        }

        public class UpdateProductionUnitRequestDtoWrapper
        {
             public string CvrNumber { get; set; }
             public UpdateProductionUnitDto ProductionUnit { get; set; }

             public UpdateProductionUnitRequestDto Build()
             {
                 return new UpdateProductionUnitRequestDto(CvrNumber, ProductionUnit);
             }
        }

        protected override CompanyProductionUnitClient GetServiceClient(HttpClient httpClient) => new CompanyProductionUnitClient(httpClient);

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
