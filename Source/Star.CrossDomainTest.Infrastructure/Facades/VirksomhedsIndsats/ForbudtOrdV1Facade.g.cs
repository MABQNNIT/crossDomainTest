#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.ForbudtOrd;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class ForbudtOrdV1Facade : ServiceFacadeBase<ForbudtOrdClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public ForbudtOrdV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task CreateForbudtOrd(CreateForbudtOrdRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateForbudtOrdAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateForbudtOrd(Action<CreateForbudtOrdRequestDtoWrapper>? action = null)
        {
            CreateForbudtOrdRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateForbudtOrdInForbudtOrdV1Facade();
            action?.Invoke(input);
            CreateForbudtOrdRequestDto body = input.Build();

            await CreateForbudtOrd(body);
        }

        public class CreateForbudtOrdRequestDtoWrapper
        {
             public string Ord { get; set; }

             public CreateForbudtOrdRequestDto Build()
             {
                 return new CreateForbudtOrdRequestDto(Ord);
             }
        }

        public async Task DeleteForbudtOrd(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteForbudtOrdAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetForbudteOrdResponseDto> GetForbudteOrd()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetForbudteOrdAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetForbudtOrdResponseDto> GetForbudtOrd(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetForbudtOrdAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateForbudtOrd(Guid id, UpdateForbudtOrdRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateForbudtOrdAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateForbudtOrd(Guid id, Action<UpdateForbudtOrdRequestDtoWrapper>? action = null)
        {
            UpdateForbudtOrdRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateForbudtOrdInForbudtOrdV1Facade();
            action?.Invoke(input);
            UpdateForbudtOrdRequestDto body = input.Build();

            await UpdateForbudtOrd(id, body);
        }

        public class UpdateForbudtOrdRequestDtoWrapper
        {
             public string Ord { get; set; }

             public UpdateForbudtOrdRequestDto Build()
             {
                 return new UpdateForbudtOrdRequestDto(Ord);
             }
        }

        protected override ForbudtOrdClient GetServiceClient(HttpClient httpClient) => new ForbudtOrdClient(httpClient);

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
