#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V2.JobAdProcessing;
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
    public partial class JobAdProcessingV2Facade : ServiceFacadeBase<JobAdProcessingClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobAdProcessingV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<GetAccumulatedStatisticsResponseDto> GetAccumulatedStatistics(int daysSince)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAccumulatedStatisticsAsync(daysSince, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetAwaitingJobAdsResponseDto> GetAwaitingJobAds()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAwaitingJobAdsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCaseworkerStatisticsResponseDto> GetCaseworkerStatistics(int daysSince)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCaseworkerStatisticsAsync(daysSince, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetIndividualStatisticsResponseDto> GetIndividualStatistics(Guid caseworkerId, int daysSince)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetIndividualStatisticsAsync(caseworkerId, daysSince, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAdDuplicatesResponseDto> GetJobAdDuplicates(Guid jobAdId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdDuplicatesAsync(jobAdId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAdProcessingResponseDto> GetJobAdProcessing(Guid jobAdId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdProcessingAsync(jobAdId, activeOrganisation, requestUserMetadata));
        }

        public async Task ParkJobAd(Guid jobAdId, ParkJobAdRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.ParkJobAdAsync(jobAdId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task ParkJobAd(Guid jobAdId, Action<ParkJobAdRequestDtoWrapper>? action = null)
        {
            ParkJobAdRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForParkJobAdInJobAdProcessingV2Facade();
            action?.Invoke(input);
            ParkJobAdRequestDto body = input.Build();

            await ParkJobAd(jobAdId, body);
        }

        public class ParkJobAdRequestDtoWrapper
        {
             public CaseworkerDto Caseworker { get; set; }
             public int MinutesToPark { get; set; }
             public string Comment { get; set; }

             public ParkJobAdRequestDto Build()
             {
                 return new ParkJobAdRequestDto(Caseworker, Comment, MinutesToPark);
             }
        }

        public async Task StartProcessing(Guid jobAdId, StartProcessingRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.StartProcessingAsync(jobAdId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task StartProcessing(Guid jobAdId, Action<StartProcessingRequestDtoWrapper>? action = null)
        {
            StartProcessingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForStartProcessingInJobAdProcessingV2Facade();
            action?.Invoke(input);
            StartProcessingRequestDto body = input.Build();

            await StartProcessing(jobAdId, body);
        }

        public class StartProcessingRequestDtoWrapper
        {
             public CaseworkerDto Caseworker { get; set; }
             public Boolean TakeOverProcessing { get; set; }

             public StartProcessingRequestDto Build()
             {
                 return new StartProcessingRequestDto(Caseworker, TakeOverProcessing);
             }
        }

        public async Task UpdateJobAdApprovalStatus(Guid jobAdId, UpdateJobAdApprovalStatusRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobAdApprovalStatusAsync(jobAdId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobAdApprovalStatus(Guid jobAdId, Action<UpdateJobAdApprovalStatusRequestDtoWrapper>? action = null)
        {
            UpdateJobAdApprovalStatusRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobAdApprovalStatusInJobAdProcessingV2Facade();
            action?.Invoke(input);
            UpdateJobAdApprovalStatusRequestDto body = input.Build();

            await UpdateJobAdApprovalStatus(jobAdId, body);
        }

        public class UpdateJobAdApprovalStatusRequestDtoWrapper
        {
             public GodkendelsesstatusTypeCodeList ApprovalStatus { get; set; }
             public CaseworkerDto Caseworker { get; set; }
             public string Comment { get; set; }
             public string EmailBody { get; set; }

             public UpdateJobAdApprovalStatusRequestDto Build()
             {
                 return new UpdateJobAdApprovalStatusRequestDto(Caseworker, EmailBody, ApprovalStatus, Comment);
             }
        }

        protected override JobAdProcessingClient GetServiceClient(HttpClient httpClient) => new JobAdProcessingClient(httpClient);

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
