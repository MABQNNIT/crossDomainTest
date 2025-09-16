#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.EksterneData.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.ClientApi.V1.UnemploymentFundMembership;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class UnemploymentFundMembershipV1Facade : ServiceFacadeBase<UnemploymentFundMembershipClient>
    {
        private readonly IBorgerkommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerkommunikationEndpointProvider _endpointProvider;

        public UnemploymentFundMembershipV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerkommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerkommunikationEndpointProvider>();
        }

        public async Task CreateUnemploymentFundMembership(CreateUnemploymentFundMembershipRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateUnemploymentFundMembershipAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateUnemploymentFundMembership(Action<CreateUnemploymentFundMembershipRequestDtoWrapper>? action = null)
        {
            CreateUnemploymentFundMembershipRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateUnemploymentFundMembershipInUnemploymentFundMembershipV1Facade();
            action?.Invoke(input);
            CreateUnemploymentFundMembershipRequestDto body = input.Build();

            await CreateUnemploymentFundMembership(body);
        }

        public class CreateUnemploymentFundMembershipRequestDtoWrapper
        {
             public DateTime UnemploymentFundMembershipRegistrationDate { get; set; }
             public InsuranceCategoryTypeCodeList UnemploymentInsuranceCategoryType { get; set; }
             public int UnemploymentFundBranchCode { get; set; }
             public DateTime? UnemploymentBenefitRightsStartDate { get; set; }

             public CreateUnemploymentFundMembershipRequestDto Build()
             {
                 return new CreateUnemploymentFundMembershipRequestDto(UnemploymentFundBranchCode, UnemploymentBenefitRightsStartDate, UnemploymentInsuranceCategoryType, UnemploymentFundMembershipRegistrationDate);
             }
        }

        public async Task<GetUnemploymentFundAllMembersResponseDto> GetAllMembers(int unemploymentFundCode, int offset, int numberOfRows, int? unemploymentFundBranchCode)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAllMembersAsync(unemploymentFundCode, offset, numberOfRows, unemploymentFundBranchCode, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetUnemploymentFundMembershipHistoryResponseDto> GetHistoricalMemberships()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetHistoricalMembershipsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetUnemploymentFundResponseDto> GetUnemploymentFundMembership()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetUnemploymentFundMembershipAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task MembershipCancellation(UpdateMembershipCancellationDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.MembershipCancellationAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task MembershipCancellation(Action<UpdateMembershipCancellationDtoWrapper>? action = null)
        {
            UpdateMembershipCancellationDtoWrapper input = _defaultDataProvider.GetDefaultDataForMembershipCancellationInUnemploymentFundMembershipV1Facade();
            action?.Invoke(input);
            UpdateMembershipCancellationDto body = input.Build();

            await MembershipCancellation(body);
        }

        public class UpdateMembershipCancellationDtoWrapper
        {
             public DateTime UnemploymentFundMembershipCancellationDate { get; set; }
             public MemberCancellationReasonCodeList UnemploymentFundMembershipCancellationCodeType { get; set; }

             public UpdateMembershipCancellationDto Build()
             {
                 return new UpdateMembershipCancellationDto(UnemploymentFundMembershipCancellationDate, UnemploymentFundMembershipCancellationCodeType);
             }
        }

        public async Task RecallMembershipRegistration(RecallMembershipRegistrationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.RecallMembershipRegistrationAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task RecallMembershipRegistration(Action<RecallMembershipRegistrationRequestDtoWrapper>? action = null)
        {
            RecallMembershipRegistrationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForRecallMembershipRegistrationInUnemploymentFundMembershipV1Facade();
            action?.Invoke(input);
            RecallMembershipRegistrationRequestDto body = input.Build();

            await RecallMembershipRegistration(body);
        }

        public class RecallMembershipRegistrationRequestDtoWrapper
        {
             public DateTime UnemploymentFundMembershipRegistrationDate { get; set; }
             public DateTime? UnemploymentFundMembershipCancellationDate { get; set; }

             public RecallMembershipRegistrationRequestDto Build()
             {
                 return new RecallMembershipRegistrationRequestDto(UnemploymentFundMembershipCancellationDate, UnemploymentFundMembershipRegistrationDate);
             }
        }

        public async Task UpdateUnemploymentFundMembershipRegistration(UpdateMembershipRegistrationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateUnemploymentFundMembershipRegistrationAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateUnemploymentFundMembershipRegistration(Action<UpdateMembershipRegistrationRequestDtoWrapper>? action = null)
        {
            UpdateMembershipRegistrationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateUnemploymentFundMembershipRegistrationInUnemploymentFundMembershipV1Facade();
            action?.Invoke(input);
            UpdateMembershipRegistrationRequestDto body = input.Build();

            await UpdateUnemploymentFundMembershipRegistration(body);
        }

        public class UpdateMembershipRegistrationRequestDtoWrapper
        {
             public int DepartmentUnemploymentFundBranchCode { get; set; }
             public InsuranceCategoryTypeCodeList UnemploymentInsuranceCategoryType { get; set; }
             public DateTime? UnemploymentBenefitRightsStartDate { get; set; }

             public UpdateMembershipRegistrationRequestDto Build()
             {
                 return new UpdateMembershipRegistrationRequestDto(DepartmentUnemploymentFundBranchCode, UnemploymentBenefitRightsStartDate, UnemploymentInsuranceCategoryType);
             }
        }

        protected override UnemploymentFundMembershipClient GetServiceClient(HttpClient httpClient) => new UnemploymentFundMembershipClient(httpClient);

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
