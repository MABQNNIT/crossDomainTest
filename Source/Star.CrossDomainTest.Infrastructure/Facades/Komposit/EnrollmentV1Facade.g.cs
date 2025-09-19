#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Komposit.ClientApi.V1.Enrollment;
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
    public partial class EnrollmentV1Facade : ServiceFacadeBase<EnrollmentClient>
    {
        private readonly IKompositDefaultDataProvider _defaultDataProvider;
        private readonly IKompositEndpointProvider _endpointProvider;

        public EnrollmentV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IKompositDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IKompositEndpointProvider>();
        }

        public async Task<CreateEnrollmentResponseDto> CreateEnrollment(CreateEnrollmentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateEnrollmentAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateEnrollmentResponseDto> CreateEnrollment(Action<CreateEnrollmentRequestDtoWrapper>? action = null)
        {
            CreateEnrollmentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateEnrollmentInEnrollmentV1Facade();
            action?.Invoke(input);
            CreateEnrollmentRequestDto body = input.Build();

            return await CreateEnrollment(body);
        }

        public class CreateEnrollmentRequestDtoWrapper
        {
             public Guid? EnrollmentIdentifier { get; set; }
             public ClientCategoryTypeCodeList ClientCategoryTypeIdentifier { get; set; }
             public DateTime EnrollmentDate { get; set; }
             public CurrentUnemploymentStatusTypeCodeList CurrentUnemploymentStatusTypeIdentifier { get; set; }
             public DateTime? BusinessEventDate { get; set; }
             public ICollection<JobTargetDto> JobTargets { get; set; }

             public CreateEnrollmentRequestDto Build()
             {
                 return new CreateEnrollmentRequestDto(BusinessEventDate, JobTargets, ClientCategoryTypeIdentifier, CurrentUnemploymentStatusTypeIdentifier, EnrollmentIdentifier, EnrollmentDate);
             }
        }

        public async Task<CreateEnrollmentResponseDto> EnrollAndBook(EnrollAndBookRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.EnrollAndBookAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateEnrollmentResponseDto> EnrollAndBook(Action<EnrollAndBookRequestDtoWrapper>? action = null)
        {
            EnrollAndBookRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForEnrollAndBookInEnrollmentV1Facade();
            action?.Invoke(input);
            EnrollAndBookRequestDto body = input.Build();

            return await EnrollAndBook(body);
        }

        public class EnrollAndBookRequestDtoWrapper
        {
             public Guid? EnrollmentIdentifier { get; set; }
             public ClientCategoryTypeCodeList ClientCategoryTypeIdentifier { get; set; }
             public DateTime EnrollmentDate { get; set; }
             public CurrentUnemploymentStatusTypeCodeList CurrentUnemploymentStatusTypeIdentifier { get; set; }
             public DateTime? BusinessEventDate { get; set; }
             public ICollection<JobTargetDto> JobTargets { get; set; }
             public DateTime BookingStartTime { get; set; }
             public Guid InterviewOptionIdentifier { get; set; }
             public string CaseWorkerIdentifier { get; set; }
             public SamtaleformTypeCodeList InterviewFormTypeId { get; set; }

             public EnrollAndBookRequestDto Build()
             {
                 return new EnrollAndBookRequestDto(BusinessEventDate, JobTargets, ClientCategoryTypeIdentifier, CurrentUnemploymentStatusTypeIdentifier, BookingStartTime, InterviewOptionIdentifier, CaseWorkerIdentifier, InterviewFormTypeId, EnrollmentIdentifier, EnrollmentDate);
             }
        }

        protected override EnrollmentClient GetServiceClient(HttpClient httpClient) => new EnrollmentClient(httpClient);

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
