#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V2.JobAdApproval;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobAdApprovalV2Facade : ServiceFacadeBase<JobAdApprovalClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobAdApprovalV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task ApproveJobAd(Guid jobAd, ApproveJobAdRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.ApproveJobAdAsync(jobAd, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task ApproveJobAd(Guid jobAd, Action<ApproveJobAdRequestDtoWrapper>? action = null)
        {
            ApproveJobAdRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForApproveJobAdInJobAdApprovalV2Facade();
            action?.Invoke(input);
            ApproveJobAdRequestDto body = input.Build();

            await ApproveJobAd(jobAd, body);
        }

        public class ApproveJobAdRequestDtoWrapper
        {
             public Guid Caseworker { get; set; }

             public ApproveJobAdRequestDto Build()
             {
                 return new ApproveJobAdRequestDto(Caseworker);
             }
        }

        public async Task<GetAccumulatedStatisticsResponseDto> GetAccumulatedStatistics(GetAccumulatedStatisticsRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAccumulatedStatisticsAsync(activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetAccumulatedStatisticsResponseDto> GetAccumulatedStatistics(Action<GetAccumulatedStatisticsRequestDtoWrapper>? action = null)
        {
            GetAccumulatedStatisticsRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetAccumulatedStatisticsInJobAdApprovalV2Facade();
            action?.Invoke(input);
            GetAccumulatedStatisticsRequestDto body = input.Build();

            return await GetAccumulatedStatistics(body);
        }

        public class GetAccumulatedStatisticsRequestDtoWrapper
        {
             public int DaysSince { get; set; }

             public GetAccumulatedStatisticsRequestDto Build()
             {
                 return new GetAccumulatedStatisticsRequestDto(DaysSince);
             }
        }

        public async Task<GetCaseworkerStatisticsResponseDto> GetCaseworkerStatistics(GetCaseworkerStatisticsRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCaseworkerStatisticsAsync(activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetCaseworkerStatisticsResponseDto> GetCaseworkerStatistics(Action<GetCaseworkerStatisticsRequestDtoWrapper>? action = null)
        {
            GetCaseworkerStatisticsRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetCaseworkerStatisticsInJobAdApprovalV2Facade();
            action?.Invoke(input);
            GetCaseworkerStatisticsRequestDto body = input.Build();

            return await GetCaseworkerStatistics(body);
        }

        public class GetCaseworkerStatisticsRequestDtoWrapper
        {
             public int DaysSince { get; set; }

             public GetCaseworkerStatisticsRequestDto Build()
             {
                 return new GetCaseworkerStatisticsRequestDto(DaysSince);
             }
        }

        public async Task<GetIndividualStatisticsResponseDto> GetIndividualStatistics(Guid caseworker, int daysSince)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetIndividualStatisticsAsync(caseworker, daysSince, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAdApprovalResponseDto> GetJobAdApproval(Guid jobAdId, GetJobAdApprovalRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdApprovalAsync(jobAdId, activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetJobAdApprovalResponseDto> GetJobAdApproval(Guid jobAdId, Action<GetJobAdApprovalRequestDtoWrapper>? action = null)
        {
            GetJobAdApprovalRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetJobAdApprovalInJobAdApprovalV2Facade();
            action?.Invoke(input);
            GetJobAdApprovalRequestDto body = input.Build();

            return await GetJobAdApproval(jobAdId, body);
        }

        public class GetJobAdApprovalRequestDtoWrapper
        {
             public Guid Caseworker { get; set; }
             public Boolean BeingEdited { get; set; }
             public Boolean TakeLock { get; set; }

             public GetJobAdApprovalRequestDto Build()
             {
                 return new GetJobAdApprovalRequestDto(BeingEdited, Caseworker, TakeLock);
             }
        }

        public async Task<GetJobAdDuplicatesResponseDto> GetJobAdDuplicates(Guid jobAdId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdDuplicatesAsync(jobAdId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAdsWaitingForApprovalCountResponseDto> GetJobAdsWaitingForApprovalCount()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdsWaitingForApprovalCountAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetNextJobAdApprovalResponseDto> GetNextJobAdApproval(GetNextJobAdApprovalRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetNextJobAdApprovalAsync(activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetNextJobAdApprovalResponseDto> GetNextJobAdApproval(Action<GetNextJobAdApprovalRequestDtoWrapper>? action = null)
        {
            GetNextJobAdApprovalRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetNextJobAdApprovalInJobAdApprovalV2Facade();
            action?.Invoke(input);
            GetNextJobAdApprovalRequestDto body = input.Build();

            return await GetNextJobAdApproval(body);
        }

        public class GetNextJobAdApprovalRequestDtoWrapper
        {
             public Guid Caseworker { get; set; }
             public Boolean TakeLock { get; set; }

             public GetNextJobAdApprovalRequestDto Build()
             {
                 return new GetNextJobAdApprovalRequestDto(Caseworker, TakeLock);
             }
        }

        public async Task<GetPreviousJobAdBodyResponseDto> GetPreviousJobAdBody(Guid jobAdId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPreviousJobAdBodyAsync(jobAdId, activeOrganisation, requestUserMetadata));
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
            ParkJobAdRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForParkJobAdInJobAdApprovalV2Facade();
            action?.Invoke(input);
            ParkJobAdRequestDto body = input.Build();

            await ParkJobAd(jobAdId, body);
        }

        public class ParkJobAdRequestDtoWrapper
        {
             public JobAdApprovalDto Jobannoncegodkendelse { get; set; }
             public Guid Caseworker { get; set; }
             public int MinutesToPark { get; set; }
             public string Comment { get; set; }

             public ParkJobAdRequestDto Build()
             {
                 return new ParkJobAdRequestDto(Jobannoncegodkendelse, Comment, MinutesToPark, Caseworker);
             }
        }

        public async Task ProcessJobAd(Guid jobAdId, ProcessJobAdRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.ProcessJobAdAsync(jobAdId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task ProcessJobAd(Guid jobAdId, Action<ProcessJobAdRequestDtoWrapper>? action = null)
        {
            ProcessJobAdRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForProcessJobAdInJobAdApprovalV2Facade();
            action?.Invoke(input);
            ProcessJobAdRequestDto body = input.Build();

            await ProcessJobAd(jobAdId, body);
        }

        public class ProcessJobAdRequestDtoWrapper
        {
             public JobAdApprovalDto Jobannoncegodkendelse { get; set; }
             public Guid Caseworker { get; set; }
             public string Comment { get; set; }
             public string EmailBody { get; set; }
             public Boolean ImmediateApprove { get; set; }

             public ProcessJobAdRequestDto Build()
             {
                 return new ProcessJobAdRequestDto(EmailBody, Jobannoncegodkendelse, Comment, Caseworker, ImmediateApprove);
             }
        }

        public async Task ReleaseJobAds(ReleaseJobAdsRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.ReleaseJobAdsAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task ReleaseJobAds(Action<ReleaseJobAdsRequestDtoWrapper>? action = null)
        {
            ReleaseJobAdsRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForReleaseJobAdsInJobAdApprovalV2Facade();
            action?.Invoke(input);
            ReleaseJobAdsRequestDto body = input.Build();

            await ReleaseJobAds(body);
        }

        public class ReleaseJobAdsRequestDtoWrapper
        {
             public Guid Caseworker { get; set; }

             public ReleaseJobAdsRequestDto Build()
             {
                 return new ReleaseJobAdsRequestDto(Caseworker);
             }
        }

        protected override JobAdApprovalClient GetServiceClient(HttpClient httpClient) => new JobAdApprovalClient(httpClient);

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
