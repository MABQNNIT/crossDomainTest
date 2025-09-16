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
using Star.VisiteringOgStatus.ClientApi.V1.Absence;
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
    public partial class AbsenceV1Facade : ServiceFacadeBase<AbsenceClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public AbsenceV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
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

        public class CreateAbsenceRequestDtoWrapper
        {
             public Guid? AbsenceIdentifier { get; set; }
             public AbsenceTypeCodeList AbsenceTypeId { get; set; }
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }
             public string AbsenceComment { get; set; }
             public DateTime NotificationDate { get; set; }
             public AbsenceCauseTypeCodeList? AbsenceCauseTypeId { get; set; }

             public CreateAbsenceRequestDto Build()
             {
                 return new CreateAbsenceRequestDto(NotificationDate, AbsenceIdentifier, AbsenceCauseTypeId, AbsenceComment, AbsenceTypeId, EndDate, StartDate);
             }
        }

        public async Task DeleteAbsence(Guid fravaerIdentifier, string correctionComment)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteAbsenceAsync(civilRegistrationIdentifier, fravaerIdentifier, correctionComment, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetAbsenceResponseDto> GetAbsence()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAbsenceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<AbsenceDto> GetAbsence(Guid fravaerIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAbsenceAsync(civilRegistrationIdentifier, fravaerIdentifier, activeOrganisation, requestUserMetadata));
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
             public AbsenceTypeCodeList AbsenceTypeId { get; set; }
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }
             public string AbsenceComment { get; set; }
             public DateTime NotificationDate { get; set; }
             public AbsenceCauseTypeCodeList? AbsenceCauseTypeId { get; set; }
             public string CorrectionComment { get; set; }

             public UpdateAbsenceRequestDto Build()
             {
                 return new UpdateAbsenceRequestDto(NotificationDate, CorrectionComment, AbsenceCauseTypeId, AbsenceComment, AbsenceTypeId, EndDate, StartDate);
             }
        }

        protected override AbsenceClient GetServiceClient(HttpClient httpClient) => new AbsenceClient(httpClient);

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
