#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.JobAdBatch;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobAdBatchV1Facade : ServiceFacadeBase<JobAdBatchClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobAdBatchV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<ActionResult> ArchiveJobAdStatus(int jobAdId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.ArchiveJobAdStatusAsync(jobAdId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<ActionResult> ArchiveToJobAdDeleted(int jobAdId, Boolean isDeleteAutomatic)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.ArchiveToJobAdDeletedAsync(jobAdId, isDeleteAutomatic, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task CleanUpArchive(int daysToKeepJobAds)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CleanUpArchiveAsync(daysToKeepJobAds, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task CleanupJobAd(int jobAdId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CleanupJobAdAsync(jobAdId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteActiveBatchJob(string batchJobName)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteActiveBatchJobAsync(batchJobName, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteQueuedAnkiroEventsForJobAd(int jobAdId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteQueuedAnkiroEventsForJobAdAsync(jobAdId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetJobAdIdsToUpdateStatusFromBatchResponseDto> GetJobAdIdsToUpdateStatusFromBatch()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdIdsToUpdateStatusFromBatchAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAdsReadyToArchiveResponseDto> GetJobAdsReadyToArchive(int daysToKeepJobAds)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdsReadyToArchiveAsync(daysToKeepJobAds, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetQueuedAnkiroEventsResponseDto> GetQueuedAnkiroEvents()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetQueuedAnkiroEventsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task RegisterActiveBatchJob(string batchJobName, int? staleThresholdSeconds)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.RegisterActiveBatchJobAsync(batchJobName, staleThresholdSeconds, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task UpdateJobAdStatusFromBatch()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobAdStatusFromBatchAsync(activeOrganisation, requestUserMetadata, requestId));
        }

        protected override JobAdBatchClient GetServiceClient(HttpClient httpClient) => new JobAdBatchClient(httpClient);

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
