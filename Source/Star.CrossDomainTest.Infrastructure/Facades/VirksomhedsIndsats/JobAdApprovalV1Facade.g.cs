#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.JobAdApproval;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobAdApprovalV1Facade : ServiceFacadeBase<JobAdApprovalClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobAdApprovalV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<ApproveJobPostingAndGetNextResponseDto> ApproveJobPostingAndGetNext(ApproveJobPostingAndGetNextRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.ApproveJobPostingAndGetNextAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<ApproveJobPostingAndGetNextResponseDto> ApproveJobPostingAndGetNext(Action<ApproveJobPostingAndGetNextRequestDtoWrapper>? action = null)
        {
            ApproveJobPostingAndGetNextRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForApproveJobPostingAndGetNextInJobAdApprovalV1Facade();
            action?.Invoke(input);
            ApproveJobPostingAndGetNextRequestDto body = input.Build();

            return await ApproveJobPostingAndGetNext(body);
        }

        public class ApproveJobPostingAndGetNextRequestDtoWrapper
        {
             public JobAdApprovalDto JobAdApproval { get; set; }
             public string Caseworker { get; set; }

             public ApproveJobPostingAndGetNextRequestDto Build()
             {
                 return new ApproveJobPostingAndGetNextRequestDto(Caseworker, JobAdApproval);
             }
        }

        public async Task CloseJobPosting(int jobAdId, CloseJobPostingRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CloseJobPostingAsync(jobAdId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CloseJobPosting(int jobAdId, Action<CloseJobPostingRequestDtoWrapper>? action = null)
        {
            CloseJobPostingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCloseJobPostingInJobAdApprovalV1Facade();
            action?.Invoke(input);
            CloseJobPostingRequestDto body = input.Build();

            await CloseJobPosting(jobAdId, body);
        }

        public class CloseJobPostingRequestDtoWrapper
        {
             public int JobAdId { get; set; }
             public string Caseworker { get; set; }
             public string Comment { get; set; }
             public string MailMessage { get; set; }
             public Boolean DoSendMail { get; set; }

             public CloseJobPostingRequestDto Build()
             {
                 return new CloseJobPostingRequestDto(Caseworker, Comment, DoSendMail, JobAdId, MailMessage);
             }
        }

        public async Task<FindJobAdsResponseDto> FindJobAds(string phrase, int? jobAdId, string hiringOrgCvRnumber, string hiringOrgName, string caseworker, Boolean? parked, int? status, int? pageSize, int? pageNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.FindJobAdsAsync(phrase, jobAdId, hiringOrgCvRnumber, hiringOrgName, caseworker, parked, status, pageSize, pageNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task<FurtherProcessJobPostingAndGetNextResponseDto> FurtherProcessJobPostingAndGetNext(FurtherProcessJobPostingAndGetNextRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.FurtherProcessJobPostingAndGetNextAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<FurtherProcessJobPostingAndGetNextResponseDto> FurtherProcessJobPostingAndGetNext(Action<FurtherProcessJobPostingAndGetNextRequestDtoWrapper>? action = null)
        {
            FurtherProcessJobPostingAndGetNextRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForFurtherProcessJobPostingAndGetNextInJobAdApprovalV1Facade();
            action?.Invoke(input);
            FurtherProcessJobPostingAndGetNextRequestDto body = input.Build();

            return await FurtherProcessJobPostingAndGetNext(body);
        }

        public class FurtherProcessJobPostingAndGetNextRequestDtoWrapper
        {
             public JobAdApprovalDto JobAdApproval { get; set; }
             public string Caseworker { get; set; }
             public string Comment { get; set; }
             public string MailMessage { get; set; }
             public Boolean? ImmediateApprove { get; set; }

             public FurtherProcessJobPostingAndGetNextRequestDto Build()
             {
                 return new FurtherProcessJobPostingAndGetNextRequestDto(Caseworker, Comment, ImmediateApprove, JobAdApproval, MailMessage);
             }
        }

        public async Task<GetAccumulatedStatisticsResponseDto> GetAccumulatedStatistics(int interval)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAccumulatedStatisticsAsync(interval, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAdByIdResponseDto> GetJobAdById(int jobAdId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdByIdAsync(jobAdId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAdDuplicatesResponseDto> GetJobAdDuplicates(int jobAdId, int discoAmsId, string companyName, string companyPNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdDuplicatesAsync(jobAdId, discoAmsId, companyName, companyPNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAdStateHistoryResponseDto> GetJobAdStateHistory(int jobAdId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdStateHistoryAsync(jobAdId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobPostingResponseDto> GetJobPosting(int jobAdId, string caseworker, Boolean beingEdited, Boolean takeLock)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobPostingAsync(jobAdId, caseworker, beingEdited, takeLock, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetNextJobPostingResponseDto> GetNextJobPosting(string caseworker, Boolean takeLock)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetNextJobPostingAsync(caseworker, takeLock, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetNumberOfWaitingJobAdsForApprovalResponseDto> GetNumberOJobAdsfWaitingForApproval()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetNumberOJobAdsfWaitingForApprovalAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetOwnOrIndividualStatisticsResponseDto> GetOwnOrIndividualStatistics(string username, int interval)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetOwnOrIndividualStatisticsAsync(username, interval, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPerCaseworkerStatisticsResponseDto> GetPerCaseworkerStatistics(int interval)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPerCaseworkerStatisticsAsync(interval, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPreviousJobAdDescriptionResponseDto> GetPreviousJobAdDescription(int jobAdId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPreviousJobAdDescriptionAsync(jobAdId, activeOrganisation, requestUserMetadata));
        }

        public async Task<ParkJobPostingAndGetNextResponseDto> ParkJobPostingAndGetNext(ParkJobPostingAndGetNextRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.ParkJobPostingAndGetNextAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<ParkJobPostingAndGetNextResponseDto> ParkJobPostingAndGetNext(Action<ParkJobPostingAndGetNextRequestDtoWrapper>? action = null)
        {
            ParkJobPostingAndGetNextRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForParkJobPostingAndGetNextInJobAdApprovalV1Facade();
            action?.Invoke(input);
            ParkJobPostingAndGetNextRequestDto body = input.Build();

            return await ParkJobPostingAndGetNext(body);
        }

        public class ParkJobPostingAndGetNextRequestDtoWrapper
        {
             public JobAdApprovalDto JobAdApproval { get; set; }
             public string Caseworker { get; set; }
             public double MinutesToPark { get; set; }
             public string Comment { get; set; }

             public ParkJobPostingAndGetNextRequestDto Build()
             {
                 return new ParkJobPostingAndGetNextRequestDto(Caseworker, Comment, JobAdApproval, MinutesToPark);
             }
        }

        public async Task ReleaseJobPosting(ReleaseJobPostingRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.ReleaseJobPostingAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task ReleaseJobPosting(Action<ReleaseJobPostingRequestDtoWrapper>? action = null)
        {
            ReleaseJobPostingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForReleaseJobPostingInJobAdApprovalV1Facade();
            action?.Invoke(input);
            ReleaseJobPostingRequestDto body = input.Build();

            await ReleaseJobPosting(body);
        }

        public class ReleaseJobPostingRequestDtoWrapper
        {
             public string Caseworker { get; set; }

             public ReleaseJobPostingRequestDto Build()
             {
                 return new ReleaseJobPostingRequestDto(Caseworker);
             }
        }

        public async Task ReopenJobPosting(int jobAdId, ReopenJobPostingRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.ReopenJobPostingAsync(jobAdId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task ReopenJobPosting(int jobAdId, Action<ReopenJobPostingRequestDtoWrapper>? action = null)
        {
            ReopenJobPostingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForReopenJobPostingInJobAdApprovalV1Facade();
            action?.Invoke(input);
            ReopenJobPostingRequestDto body = input.Build();

            await ReopenJobPosting(jobAdId, body);
        }

        public class ReopenJobPostingRequestDtoWrapper
        {
             public string Caseworker { get; set; }

             public ReopenJobPostingRequestDto Build()
             {
                 return new ReopenJobPostingRequestDto(Caseworker);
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
