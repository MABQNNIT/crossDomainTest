#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VisiteringOgStatus.ClientApi.Shared;
using Star.VisiteringOgStatus.ClientApi.V1.Enrollment;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EnrollmentV1Facade : ServiceFacadeBase<EnrollmentClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public EnrollmentV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<CreateEnrollmentResponseDto> CreateEnrollment(Guid tilmeldingIdentifier, CreateEnrollmentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateEnrollmentAsync(civilRegistrationIdentifier, tilmeldingIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateEnrollmentResponseDto> CreateEnrollment(Guid tilmeldingIdentifier, Action<CreateEnrollmentRequestDtoWrapper>? action = null)
        {
            CreateEnrollmentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateEnrollmentInEnrollmentV1Facade();
            action?.Invoke(input);
            CreateEnrollmentRequestDto body = input.Build();

            return await CreateEnrollment(tilmeldingIdentifier, body);
        }

        public class CreateEnrollmentRequestDtoWrapper
        {
             public ClientCategoryTypeCodeList ClientCategoryTypeIdentifier { get; set; }
             public DateTime EnrollmentDate { get; set; }
             public CurrentUnemploymentStatusTypeCodeList CurrentUnemploymentStatus { get; set; }
             public DateTime? EnrollmentEventDate { get; set; }

             public CreateEnrollmentRequestDto Build()
             {
                 return new CreateEnrollmentRequestDto(EnrollmentEventDate, ClientCategoryTypeIdentifier, CurrentUnemploymentStatus, EnrollmentDate);
             }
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

        public async Task<GetEnrollmentsResponseDto> GetEnrollment(Guid tilmeldingIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEnrollmentAsync(civilRegistrationIdentifier, tilmeldingIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetEnrollmentHistoryResponseDto> GetEnrollmentHistory()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEnrollmentHistoryAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetEnrollmentsResponseDto> GetEnrollments()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEnrollmentsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<CancelUnemploymentEnrollmentResponseDto> UpdateEnrollment(Guid tilmeldingIdentifier, UpdateEnrollmentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.UpdateEnrollmentAsync(civilRegistrationIdentifier, tilmeldingIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CancelUnemploymentEnrollmentResponseDto> UpdateEnrollment(Guid tilmeldingIdentifier, Action<UpdateEnrollmentRequestDtoWrapper>? action = null)
        {
            UpdateEnrollmentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateEnrollmentInEnrollmentV1Facade();
            action?.Invoke(input);
            UpdateEnrollmentRequestDto body = input.Build();

            return await UpdateEnrollment(tilmeldingIdentifier, body);
        }

        public class UpdateEnrollmentRequestDtoWrapper
        {
             public CurrentUnemploymentStatusTypeCodeList? CurrentUnemploymentStatus { get; set; }
             public UpdateEnrollmentTypeDto UpdateEnrollmentType { get; set; }
             public DateTime? EnrollmentEventDate { get; set; }
             public string CorrectionComment { get; set; }

             public UpdateEnrollmentRequestDto Build()
             {
                 return new UpdateEnrollmentRequestDto(UpdateEnrollmentType, CorrectionComment, EnrollmentEventDate, CurrentUnemploymentStatus);
             }
        }

        protected override EnrollmentClient GetServiceClient(HttpClient httpClient) => new EnrollmentClient(httpClient);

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
