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
using Star.VisiteringOgStatus.ClientApi.V1.Enrollment;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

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
             public CurrentUnemploymentStatusTypeCodeList CurrentUnemploymentStatus { get; set; }
             public DateTime? EnrollmentEventDate { get; set; }

             public CreateEnrollmentRequestDto Build()
             {
                 return new CreateEnrollmentRequestDto(EnrollmentEventDate, ClientCategoryTypeIdentifier, CurrentUnemploymentStatus, EnrollmentIdentifier, EnrollmentDate);
             }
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

        public async Task RemoveJobnetFlag()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.RemoveJobnetFlagAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId));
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
             public CurrentUnemploymentStatusTypeCodeList? CurrentUnemploymentStatusType { get; set; }
             public ClientCategoryTypeCodeList? ClientCategoryType { get; set; }
             public UpdateEnrollmentTypeDto UpdateEnrollmentType { get; set; }
             public DateTime? EnrollmentEventDate { get; set; }
             public string CorrectionComment { get; set; }

             public UpdateEnrollmentRequestDto Build()
             {
                 return new UpdateEnrollmentRequestDto(UpdateEnrollmentType, CorrectionComment, EnrollmentEventDate, ClientCategoryType, CurrentUnemploymentStatusType);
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
