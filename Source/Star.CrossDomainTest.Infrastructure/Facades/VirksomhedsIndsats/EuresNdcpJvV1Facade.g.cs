#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.EuresNdcpJv;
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
    public partial class EuresNdcpJvV1Facade : ServiceFacadeBase<EuresNdcpJvClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public EuresNdcpJvV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<TimestampResponseDto> AddJob(InsertRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.AddJobAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<TimestampResponseDto> AddJob(Action<InsertRequestDtoWrapper>? action = null)
        {
            InsertRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForAddJobInEuresNdcpJvV1Facade();
            action?.Invoke(input);
            InsertRequestDto body = input.Build();

            return await AddJob(body);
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

        public async Task<ResourceResponseDto> GetJob(string id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<ICollection<MetadataResponseDto>> GetJobs()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<TimestampResponseDto> UpdateJob(string id, UpdateRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.UpdateJobAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<TimestampResponseDto> UpdateJob(string id, Action<UpdateRequestDtoWrapper>? action = null)
        {
            UpdateRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobInEuresNdcpJvV1Facade();
            action?.Invoke(input);
            UpdateRequestDto body = input.Build();

            return await UpdateJob(id, body);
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

        protected override EuresNdcpJvClient GetServiceClient(HttpClient httpClient) => new EuresNdcpJvClient(httpClient);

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
