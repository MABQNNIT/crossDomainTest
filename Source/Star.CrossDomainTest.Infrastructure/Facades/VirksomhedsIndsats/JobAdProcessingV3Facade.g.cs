#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.VirksomhedsIndsats.ClientApi.V3.JobAdProcessing;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobAdProcessingV3Facade : ServiceFacadeBase<JobAdProcessingClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobAdProcessingV3Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<GetAggregatedStatisticsResponseDto> GetAggregatedStatistics(DateTime fromDate)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAggregatedStatisticsAsync(fromDate, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetAwaitingJobAdsResponseDto> GetAwaitingJobAds(Guid caseworkerId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAwaitingJobAdsAsync(caseworkerId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetIndividualStatisticsResponseDto> GetIndividualStatistics(Guid caseworkerId, DateTime fromDate)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetIndividualStatisticsAsync(caseworkerId, fromDate, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAdProcessingResponseDto> GetJobAdProcessing(Guid jobAdId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdProcessingAsync(jobAdId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetOriginalBodyResponseDto> GetOriginalBody(Guid jobAdId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetOriginalBodyAsync(jobAdId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPerCaseworkerStatisticsResponseDto> GetPerCaseworkerStatistics(DateTime fromDate)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPerCaseworkerStatisticsAsync(fromDate, activeOrganisation, requestUserMetadata));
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
            ParkJobAdRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForParkJobAdInJobAdProcessingV3Facade();
            action?.Invoke(input);
            ParkJobAdRequestDto body = input.Build();

            await ParkJobAd(jobAdId, body);
        }

        public class ParkJobAdRequestDtoWrapper
        {
             public Guid CaseworkerId { get; set; }
             public int MinutesToPark { get; set; }
             public string Comment { get; set; }

             public ParkJobAdRequestDto Build()
             {
                 return new ParkJobAdRequestDto(CaseworkerId, Comment, MinutesToPark);
             }
        }

        public async Task<SearchJobAdProcessingsResponseDto> SearchJobAdProcessings(Boolean? parked, Boolean? awaitingProcessing, Guid? caseworkerId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SearchJobAdProcessingsAsync(parked, awaitingProcessing, caseworkerId, activeOrganisation, requestUserMetadata));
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
            StartProcessingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForStartProcessingInJobAdProcessingV3Facade();
            action?.Invoke(input);
            StartProcessingRequestDto body = input.Build();

            await StartProcessing(jobAdId, body);
        }

        public class StartProcessingRequestDtoWrapper
        {
             public Guid CaseworkerId { get; set; }
             public Boolean TakeOverProcessing { get; set; }

             public StartProcessingRequestDto Build()
             {
                 return new StartProcessingRequestDto(CaseworkerId, TakeOverProcessing);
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
            UpdateJobAdApprovalStatusRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobAdApprovalStatusInJobAdProcessingV3Facade();
            action?.Invoke(input);
            UpdateJobAdApprovalStatusRequestDto body = input.Build();

            await UpdateJobAdApprovalStatus(jobAdId, body);
        }

        public class UpdateJobAdApprovalStatusRequestDtoWrapper
        {
             public GodkendelsesstatusTypeCodeList ApprovalStatus { get; set; }
             public Guid CaseworkerId { get; set; }
             public string Comment { get; set; }
             public string EmailBody { get; set; }

             public UpdateJobAdApprovalStatusRequestDto Build()
             {
                 return new UpdateJobAdApprovalStatusRequestDto(CaseworkerId, EmailBody, ApprovalStatus, Comment);
             }
        }

        protected override JobAdProcessingClient GetServiceClient(HttpClient httpClient) => new JobAdProcessingClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.Actor.Authority.OrganisationCode, securityContext.Actor.Authority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.GetOriginalActor().Authority.OrganisationCode, securityContext.GetOriginalActor().Authority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto(securityContext.Actor.Caller.CallerType, securityContext.Actor.Caller.Email, securityContext.Actor.Caller.Identifier, securityContext.Actor.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
