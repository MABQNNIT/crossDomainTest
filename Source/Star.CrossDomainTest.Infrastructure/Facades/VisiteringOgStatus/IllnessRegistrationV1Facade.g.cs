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
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.ClientApi.V1.IllnessRegistration;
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
    public partial class IllnessRegistrationV1Facade : ServiceFacadeBase<IllnessRegistrationClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public IllnessRegistrationV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<Guid> CreateAdditionalInformation(Guid fravaerIdentifier, CreateAdditionalInformationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateAdditionalInformationAsync(civilRegistrationIdentifier, fravaerIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateAdditionalInformation(Guid fravaerIdentifier, Action<CreateAdditionalInformationRequestDtoWrapper>? action = null)
        {
            CreateAdditionalInformationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAdditionalInformationInIllnessRegistrationV1Facade();
            action?.Invoke(input);
            CreateAdditionalInformationRequestDto body = input.Build();

            return await CreateAdditionalInformation(fravaerIdentifier, body);
        }

        public class CreateAdditionalInformationRequestDtoWrapper
        {
             public Guid AdditionalInformationIdentifier { get; set; }
             public AdditionalInformationOnAbsenceTypeCodeList AdditionalInformationType { get; set; }
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }

             public CreateAdditionalInformationRequestDto Build()
             {
                 return new CreateAdditionalInformationRequestDto(EndDate, StartDate, AdditionalInformationIdentifier, AdditionalInformationType);
             }
        }

        public async Task<CreateIllnessRegistrationResponseDto> CreateIllnessRegistration(CreateIllnessRegistrationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateIllnessRegistrationAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateIllnessRegistrationResponseDto> CreateIllnessRegistration(Action<CreateIllnessRegistrationRequestDtoWrapper>? action = null)
        {
            CreateIllnessRegistrationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateIllnessRegistrationInIllnessRegistrationV1Facade();
            action?.Invoke(input);
            CreateIllnessRegistrationRequestDto body = input.Build();

            return await CreateIllnessRegistration(body);
        }

        public class CreateIllnessRegistrationRequestDtoWrapper
        {
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }
             public AbsenceTypeCodeList AbsenceType { get; set; }
             public string AbsenceComment { get; set; }
             public AbsenceCauseTypeCodeList? AbsenceCauseType { get; set; }
             public DateTime NotificationDate { get; set; }
             public CurrentUnemploymentStatusTypeCodeList? CurrentUnemploymentStatusType { get; set; }
             public EmployerDto Employer { get; set; }
             public Guid? AbsenceIdentifier { get; set; }
             public UpdateEnrollmentTypeDto UpdateEnrollmentType { get; set; }

             public CreateIllnessRegistrationRequestDto Build()
             {
                 return new CreateIllnessRegistrationRequestDto(UpdateEnrollmentType, NotificationDate, Employer, AbsenceIdentifier, AbsenceCauseType, AbsenceComment, AbsenceType, CurrentUnemploymentStatusType, EndDate, StartDate);
             }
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
            CreateRecoveryRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateRecoveryInIllnessRegistrationV1Facade();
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

        public async Task DeleteAdditionalInformation(Guid fravaerIdentifier, DeleteAdditionalInformationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteAdditionalInformationAsync(civilRegistrationIdentifier, fravaerIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task DeleteAdditionalInformation(Guid fravaerIdentifier, Action<DeleteAdditionalInformationRequestDtoWrapper>? action = null)
        {
            DeleteAdditionalInformationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForDeleteAdditionalInformationInIllnessRegistrationV1Facade();
            action?.Invoke(input);
            DeleteAdditionalInformationRequestDto body = input.Build();

            await DeleteAdditionalInformation(fravaerIdentifier, body);
        }

        public class DeleteAdditionalInformationRequestDtoWrapper
        {
             public Guid AdditionalInformationIdentifier { get; set; }
             public string CorrectionComment { get; set; }

             public DeleteAdditionalInformationRequestDto Build()
             {
                 return new DeleteAdditionalInformationRequestDto(CorrectionComment, AdditionalInformationIdentifier);
             }
        }

        public async Task DeleteIllnessRegistration(Guid fravaerIdentifier, string correctionComment)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteIllnessRegistrationAsync(civilRegistrationIdentifier, fravaerIdentifier, correctionComment, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task UpdateAdditionalInformation(Guid fravaerIdentifier, UpdateAdditionalInformationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAdditionalInformationAsync(civilRegistrationIdentifier, fravaerIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAdditionalInformation(Guid fravaerIdentifier, Action<UpdateAdditionalInformationRequestDtoWrapper>? action = null)
        {
            UpdateAdditionalInformationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAdditionalInformationInIllnessRegistrationV1Facade();
            action?.Invoke(input);
            UpdateAdditionalInformationRequestDto body = input.Build();

            await UpdateAdditionalInformation(fravaerIdentifier, body);
        }

        public class UpdateAdditionalInformationRequestDtoWrapper
        {
             public Guid AdditionalInformationIdentifier { get; set; }
             public AdditionalInformationOnAbsenceTypeCodeList AdditionalInformationType { get; set; }
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }
             public string CorrectionComment { get; set; }

             public UpdateAdditionalInformationRequestDto Build()
             {
                 return new UpdateAdditionalInformationRequestDto(CorrectionComment, EndDate, StartDate, AdditionalInformationIdentifier, AdditionalInformationType);
             }
        }

        public async Task UpdateIllnessRegistration(Guid fravaerIdentifier, UpdateIllnessRegistrationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateIllnessRegistrationAsync(civilRegistrationIdentifier, fravaerIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateIllnessRegistration(Guid fravaerIdentifier, Action<UpdateIllnessRegistrationRequestDtoWrapper>? action = null)
        {
            UpdateIllnessRegistrationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateIllnessRegistrationInIllnessRegistrationV1Facade();
            action?.Invoke(input);
            UpdateIllnessRegistrationRequestDto body = input.Build();

            await UpdateIllnessRegistration(fravaerIdentifier, body);
        }

        public class UpdateIllnessRegistrationRequestDtoWrapper
        {
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }
             public AbsenceTypeCodeList AbsenceType { get; set; }
             public string AbsenceComment { get; set; }
             public AbsenceCauseTypeCodeList? AbsenceCauseType { get; set; }
             public DateTime NotificationDate { get; set; }
             public CurrentUnemploymentStatusTypeCodeList? CurrentUnemploymentStatusType { get; set; }
             public EmployerDto Employer { get; set; }
             public UpdateEnrollmentTypeDto UpdateEnrollmentType { get; set; }

             public UpdateIllnessRegistrationRequestDto Build()
             {
                 return new UpdateIllnessRegistrationRequestDto(UpdateEnrollmentType, NotificationDate, Employer, AbsenceCauseType, AbsenceComment, AbsenceType, CurrentUnemploymentStatusType, EndDate, StartDate);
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
