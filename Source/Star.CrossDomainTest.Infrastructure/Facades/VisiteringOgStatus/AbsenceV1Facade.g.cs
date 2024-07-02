#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VisiteringOgStatus.ClientApi.Shared;
using Star.VisiteringOgStatus.ClientApi.V1.Absence;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AbsenceV1Facade : ServiceFacadeBase<AbsenceClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public AbsenceV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<Guid> CreateAbsence(Guid fravaerIdentifier, CreateAbsenceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateAbsenceAsync(civilRegistrationIdentifier, fravaerIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateAbsence(Guid fravaerIdentifier, Action<CreateAbsenceRequestDtoWrapper>? action = null)
        {
            CreateAbsenceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAbsenceInAbsenceV1Facade();
            action?.Invoke(input);
            CreateAbsenceRequestDto body = input.Build();

            return await CreateAbsence(fravaerIdentifier, body);
        }

        public class CreateAbsenceRequestDtoWrapper
        {
             public AbsenceTypeCodeList AbsenceTypeidentifier { get; set; }
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }
             public string AbsenceComment { get; set; }
             public DateTime NotificationDate { get; set; }
             public AbsenceCauseTypeCodeList? AbsenceCauseTypeidentifier { get; set; }

             public CreateAbsenceRequestDto Build()
             {
                 return new CreateAbsenceRequestDto(NotificationDate, AbsenceCauseTypeidentifier, AbsenceComment, AbsenceTypeidentifier, EndDate, StartDate);
             }
        }

        public async Task<Guid> CreateAbsence(CreateAbsenceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateAbsenceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateAbsence(Action<CreateAbsenceRequestDtoWrapper>? action = null)
        {
            CreateAbsenceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAbsenceInAbsenceV1Facade();
            action?.Invoke(input);
            CreateAbsenceRequestDto body = input.Build();

            return await CreateAbsence(body);
        }

        public async Task DeleteAbsence(Guid fravaerIdentifier, string correctionComment)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteAbsenceAsync(civilRegistrationIdentifier, fravaerIdentifier, correctionComment, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<AbsenceDto> GetAbsence(Guid fravaerIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAbsenceAsync(civilRegistrationIdentifier, fravaerIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetAbsenceResponseDto> GetAbsence()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAbsenceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetAbsenceHistoryResponseDto> GetAbsenceHistory()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAbsenceHistoryAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateAbsence(Guid fravaerIdentifier, UpdateAbsenceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAbsenceAsync(civilRegistrationIdentifier, fravaerIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAbsence(Guid fravaerIdentifier, Action<UpdateAbsenceRequestDtoWrapper>? action = null)
        {
            UpdateAbsenceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAbsenceInAbsenceV1Facade();
            action?.Invoke(input);
            UpdateAbsenceRequestDto body = input.Build();

            await UpdateAbsence(fravaerIdentifier, body);
        }

        public class UpdateAbsenceRequestDtoWrapper
        {
             public AbsenceTypeCodeList AbsenceTypeIdentifier { get; set; }
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }
             public string AbsenceComment { get; set; }
             public DateTime NotificationDate { get; set; }
             public AbsenceCauseTypeCodeList? AbsenceCauseTypeIdentifier { get; set; }
             public string CorrectionComment { get; set; }

             public UpdateAbsenceRequestDto Build()
             {
                 return new UpdateAbsenceRequestDto(NotificationDate, CorrectionComment, AbsenceCauseTypeIdentifier, AbsenceComment, AbsenceTypeIdentifier, EndDate, StartDate);
             }
        }

        protected override AbsenceClient GetServiceClient(HttpClient httpClient) => new AbsenceClient(httpClient);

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
