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
using Star.VisiteringOgStatus.ClientApi.V1.Screening;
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
    public partial class ScreeningV1Facade : ServiceFacadeBase<ScreeningClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public ScreeningV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<GetFirstGroupOfQuestionsResponseDto> GetFirstGroupOfQuestions()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetFirstGroupOfQuestionsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetScreeningRegistrationResponseDto> GetScreeningRegistration(string jobCenterCode)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetScreeningRegistrationAsync(jobCenterCode, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetScreeningRegistrationsResponseDto> GetScreeningRegistrations()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetScreeningRegistrationsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetScreeningResultResponseDto> GetScreeningResult(Guid screeningResultIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetScreeningResultAsync(civilRegistrationIdentifier, screeningResultIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetScreeningResultResponseDto> GetScreeningResult()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetScreeningResultAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<Byte[]> GetScreeningResultAsPdf(Guid screeningResultIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetScreeningResultAsPdfAsync(civilRegistrationIdentifier, screeningResultIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<Byte[]> GetScreeningResultAsPdf()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetScreeningResultAsPdfAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetScreeningResultsResponseDto> GetScreeningResults()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetScreeningResultsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetScreeningSelfServiceOptionsResponseDto> GetScreeningSelfServiceOptions()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetScreeningSelfServiceOptionsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetNextGroupOfQuestionsResponseDto> SaveAnswersAndGetNextGroupOfQuestions(GetNextGroupOfQuestionsRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.SaveAnswersAndGetNextGroupOfQuestionsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<GetNextGroupOfQuestionsResponseDto> SaveAnswersAndGetNextGroupOfQuestions(Action<GetNextGroupOfQuestionsRequestDtoWrapper>? action = null)
        {
            GetNextGroupOfQuestionsRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSaveAnswersAndGetNextGroupOfQuestionsInScreeningV1Facade();
            action?.Invoke(input);
            GetNextGroupOfQuestionsRequestDto body = input.Build();

            return await SaveAnswersAndGetNextGroupOfQuestions(body);
        }

        public class GetNextGroupOfQuestionsRequestDtoWrapper
        {
             public ICollection<AnswerDto> Answers { get; set; }

             public GetNextGroupOfQuestionsRequestDto Build()
             {
                 return new GetNextGroupOfQuestionsRequestDto(Answers);
             }
        }

        public async Task SaveScreeningRegistrations(SaveScreeningRegistrationsRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SaveScreeningRegistrationsAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SaveScreeningRegistrations(Action<SaveScreeningRegistrationsRequestDtoWrapper>? action = null)
        {
            SaveScreeningRegistrationsRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSaveScreeningRegistrationsInScreeningV1Facade();
            action?.Invoke(input);
            SaveScreeningRegistrationsRequestDto body = input.Build();

            await SaveScreeningRegistrations(body);
        }

        public class SaveScreeningRegistrationsRequestDtoWrapper
        {
             public string JobCenterCode { get; set; }
             public ICollection<ScreeningRegistrationDto> ScreeningRegistrations { get; set; }

             public SaveScreeningRegistrationsRequestDto Build()
             {
                 return new SaveScreeningRegistrationsRequestDto(JobCenterCode, ScreeningRegistrations);
             }
        }

        public async Task<Guid> SubmitAndPerformScreening()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.SubmitAndPerformScreeningAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        protected override ScreeningClient GetServiceClient(HttpClient httpClient) => new ScreeningClient(httpClient);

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
