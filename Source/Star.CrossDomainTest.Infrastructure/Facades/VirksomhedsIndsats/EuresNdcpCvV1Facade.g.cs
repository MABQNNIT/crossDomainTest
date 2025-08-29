#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.EuresNdcpCv;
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
    public partial class EuresNdcpCvV1Facade : ServiceFacadeBase<EuresNdcpCvClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public EuresNdcpCvV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<TimestampResponseDto> AddCv(InsertRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.AddCvAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<TimestampResponseDto> AddCv(Action<InsertRequestDtoWrapper>? action = null)
        {
            InsertRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForAddCvInEuresNdcpCvV1Facade();
            action?.Invoke(input);
            InsertRequestDto body = input.Build();

            return await AddCv(body);
        }

        public class InsertRequestDtoWrapper
        {
             public string Id { get; set; }
             public string Document { get; set; }

             public InsertRequestDto Build()
             {
                 return new InsertRequestDto(Document, Id);
             }
        }

        public async Task<ResourceResponseDto> GetCv(string id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<ICollection<MetadataResponseDto>> GetCvs()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<TimestampResponseDto> UpdateCv(string id, UpdateRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.UpdateCvAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<TimestampResponseDto> UpdateCv(string id, Action<UpdateRequestDtoWrapper>? action = null)
        {
            UpdateRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCvInEuresNdcpCvV1Facade();
            action?.Invoke(input);
            UpdateRequestDto body = input.Build();

            return await UpdateCv(id, body);
        }

        public class UpdateRequestDtoWrapper
        {
             public EuresStatus Status { get; set; }
             public string Document { get; set; }

             public UpdateRequestDto Build()
             {
                 return new UpdateRequestDto(Document, Status);
             }
        }

        protected override EuresNdcpCvClient GetServiceClient(HttpClient httpClient) => new EuresNdcpCvClient(httpClient);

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
