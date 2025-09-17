#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Komposit.ClientApi.V2.IllnessRegistration;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class IllnessRegistrationV2Facade : ServiceFacadeBase<IllnessRegistrationClient>
    {
        private readonly IKompositDefaultDataProvider _defaultDataProvider;
        private readonly IKompositEndpointProvider _endpointProvider;

        public IllnessRegistrationV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IKompositDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IKompositEndpointProvider>();
        }

        public async Task<CreateRecoveryResponseDto> CreateRecovery(Guid fravaerIdentifier, CreateRecoveryRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateRecoveryAsync(civilRegistrationIdentifier, fravaerIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateRecoveryResponseDto> CreateRecovery(Guid fravaerIdentifier, Action<CreateRecoveryRequestDtoWrapper>? action = null)
        {
            CreateRecoveryRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateRecoveryInIllnessRegistrationV2Facade();
            action?.Invoke(input);
            CreateRecoveryRequestDto body = input.Build();

            return await CreateRecovery(fravaerIdentifier, body);
        }

        public class CreateRecoveryRequestDtoWrapper
        {
             public IllnessRegistrationBaseDto IllnessRegistration { get; set; }
             public EnrollmentDto Enrollment { get; set; }
             public ContactGroupDto ContactGroup { get; set; }

             public CreateRecoveryRequestDto Build()
             {
                 return new CreateRecoveryRequestDto(ContactGroup, IllnessRegistration, Enrollment);
             }
        }

        public async Task<ReportIllnessRecoveryAndBookResponseDto> ReportIllnessRecoveryAndBook(CreateRecoveryAndBookRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.ReportIllnessRecoveryAndBookAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<ReportIllnessRecoveryAndBookResponseDto> ReportIllnessRecoveryAndBook(Action<CreateRecoveryAndBookRequestDtoWrapper>? action = null)
        {
            CreateRecoveryAndBookRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForReportIllnessRecoveryAndBookInIllnessRegistrationV2Facade();
            action?.Invoke(input);
            CreateRecoveryAndBookRequestDto body = input.Build();

            return await ReportIllnessRecoveryAndBook(body);
        }

        public class CreateRecoveryAndBookRequestDtoWrapper
        {
             public Guid IllnessIdentifier { get; set; }
             public SamtaleformTypeCodeList? InterviewContactType { get; set; }
             public DateTime BookingStartTime { get; set; }
             public Guid InterviewOptionIdentifier { get; set; }
             public string CaseWorkerIdentifier { get; set; }

             public CreateRecoveryAndBookRequestDto Build()
             {
                 return new CreateRecoveryAndBookRequestDto(IllnessIdentifier, BookingStartTime, InterviewOptionIdentifier, CaseWorkerIdentifier, InterviewContactType);
             }
        }

        protected override IllnessRegistrationClient GetServiceClient(HttpClient httpClient) => new IllnessRegistrationClient(httpClient);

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
