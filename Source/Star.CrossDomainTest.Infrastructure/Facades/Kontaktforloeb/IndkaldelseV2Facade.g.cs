#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Foundation.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.ClientApi.V2.Indkaldelse;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class IndkaldelseV2Facade : ServiceFacadeBase<IndkaldelseClient>
    {
        private readonly IKontaktforloebDefaultDataProvider _defaultDataProvider;
        private readonly IKontaktforloebEndpointProvider _endpointProvider;

        public IndkaldelseV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IKontaktforloebDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IKontaktforloebEndpointProvider>();
        }

        public async Task<Guid> CreateAuthorityParticipant(Guid myndighedsdeltagerid, CreateAuthorityParticipantRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateAuthorityParticipantAsync(civilRegistrationIdentifier, myndighedsdeltagerid, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateAuthorityParticipant(Guid myndighedsdeltagerid, Action<CreateAuthorityParticipantRequestDtoWrapper>? action = null)
        {
            CreateAuthorityParticipantRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAuthorityParticipantInIndkaldelseV2Facade();
            action?.Invoke(input);
            CreateAuthorityParticipantRequestDto body = input.Build();

            return await CreateAuthorityParticipant(myndighedsdeltagerid, body);
        }

        public class CreateAuthorityParticipantRequestDtoWrapper
        {
             public Guid BookingIdentifier { get; set; }
             public string Name { get; set; }
             public string ContactDetails { get; set; }
             public string PhoneNumber { get; set; }
             public string EmailAddress { get; set; }
             public string ExternalId { get; set; }
             public DeltagerrolleTypeCodeList ParticipationRole { get; set; }
             public MoedeafbudsaarsagTypeCodeList? CancellationCause { get; set; }
             public string CancellationComment { get; set; }
             public Boolean? AuthorityParticipantParticipate { get; set; }

             public CreateAuthorityParticipantRequestDto Build()
             {
                 return new CreateAuthorityParticipantRequestDto(CancellationCause, CancellationComment, ParticipationRole, ExternalId, EmailAddress, BookingIdentifier, ContactDetails, AuthorityParticipantParticipate, Name, PhoneNumber);
             }
        }

        public async Task<Guid> CreateBooking(CreateBookingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateBookingAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateBooking(Action<CreateBookingRequestDtoWrapper>? action = null)
        {
            CreateBookingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateBookingInIndkaldelseV2Facade();
            action?.Invoke(input);
            CreateBookingRequestDto body = input.Build();

            return await CreateBooking(body);
        }

        public class CreateBookingRequestDtoWrapper
        {
             public DateTime? CancellationDeadline { get; set; }
             public DateTime MeetingStartDateTime { get; set; }
             public DateTime? MeetingEndDateTime { get; set; }
             public SamtaleTypeCodeList MeetingType { get; set; }
             public MoedeGruppeTypeCodeList MeetingGroupType { get; set; }
             public SamtaleformTypeCodeList MeetingFormType { get; set; }
             public Guid? GroupMeetingId { get; set; }
             public Boolean RebookingPossible { get; set; }
             public DateTime? RebookingDeadline { get; set; }
             public Boolean CancellationPossible { get; set; }
             public string MeetingTitle { get; set; }
             public string MeetingDescription { get; set; }
             public Boolean ShowCaseWorkerNameToCitizen { get; set; }
             public CaseWorkerDto AttendingCaseWorker { get; set; }
             public MeetingLocationDto MeetingLocation { get; set; }
             public ContactInformationDto ContactInformation { get; set; }
             public Boolean? SelfBooked { get; set; }
             public int? MeetingDuration { get; set; }
             public ICollection<AuthorityParticipantDto> AuthorityParticipant { get; set; }
             public ClientSystemTypeCodeList? GroupMeetingOwnerSystem { get; set; }

             public CreateBookingRequestDto Build()
             {
                 return new CreateBookingRequestDto(AttendingCaseWorker, CancellationPossible, CancellationDeadline, GroupMeetingOwnerSystem, GroupMeetingId, ContactInformation, MeetingDescription, MeetingGroupType, MeetingLocation, MeetingEndDateTime, MeetingStartDateTime, MeetingTitle, MeetingDuration, AuthorityParticipant, RebookingDeadline, RebookingPossible, MeetingFormType, MeetingType, SelfBooked, ShowCaseWorkerNameToCitizen);
             }
        }

        public async Task<Guid> CreateBooking(Guid indkaldelseId, CreateBookingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateBookingAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateBooking(Guid indkaldelseId, Action<CreateBookingRequestDtoWrapper>? action = null)
        {
            CreateBookingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateBookingInIndkaldelseV2Facade();
            action?.Invoke(input);
            CreateBookingRequestDto body = input.Build();

            return await CreateBooking(indkaldelseId, body);
        }

        public async Task DeleteAuthorityParticipant(Guid myndighedsdeltagerid, Guid indkaldelseid)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteAuthorityParticipantAsync(civilRegistrationIdentifier, myndighedsdeltagerid, indkaldelseid, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteBooking(Guid indkaldelseId, AflysningsaarsagTypeCodeList aflysningsaarsagType, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteBookingAsync(indkaldelseId, civilRegistrationIdentifier, aflysningsaarsagType, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetBookingResponseDto> GetBooking(Guid indkaldelseId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetBookingAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetBookingHistoryResponseDto> GetBookingHistory()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetBookingHistoryAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetBookingResponseDto> GetBookings()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetBookingsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetBookingSearchResponseDto> GetBookingSearch(GetBookingSearchRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.GetBookingSearchAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<GetBookingSearchResponseDto> GetBookingSearch(Action<GetBookingSearchRequestDtoWrapper>? action = null)
        {
            GetBookingSearchRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetBookingSearchInIndkaldelseV2Facade();
            action?.Invoke(input);
            GetBookingSearchRequestDto body = input.Build();

            return await GetBookingSearch(body);
        }

        public class GetBookingSearchRequestDtoWrapper
        {
             public DateTime? EarliestMeetingStarDateTime { get; set; }
             public DateTime? LatestMeetingStarDateTime { get; set; }
             public SamtaleformTypeCodeList? MeetingFormType { get; set; }
             public SamtaleTypeCodeList? MeetingType { get; set; }
             public MoedeGruppeTypeCodeList? GroupMeetingType { get; set; }
             public string AttendingCaseWorkerExternalId { get; set; }
             public Boolean? IncludeCancelledBookings { get; set; }

             public GetBookingSearchRequestDto Build()
             {
                 return new GetBookingSearchRequestDto(AttendingCaseWorkerExternalId, IncludeCancelledBookings, GroupMeetingType, MeetingFormType, MeetingType, LatestMeetingStarDateTime, EarliestMeetingStarDateTime);
             }
        }

        public async Task<GetParticipationChoiceResponseDto> GetParticipationChoice()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetParticipationChoiceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetParticipationChoiceHistoryResponseDto> GetParticipationChoiceHistory()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetParticipationChoiceHistoryAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetBookingHistoryResponseDto> GetSpecificBookingHistory(Guid indkaldelseId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSpecificBookingHistoryAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSpecificParticipationChoiceResponseDto> GetSpecificParticipationChoice(Guid deltagelsesvalgId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSpecificParticipationChoiceAsync(deltagelsesvalgId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSpecificParticipationChoiceHistoryResponseDto> GetSpecificParticipationChoiceHistory(Guid deltagelsesvalgId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSpecificParticipationChoiceHistoryAsync(civilRegistrationIdentifier, deltagelsesvalgId, activeOrganisation, requestUserMetadata));
        }

        public async Task SaveParticipationChoice(SaveParticipationChoiceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SaveParticipationChoiceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SaveParticipationChoice(Action<SaveParticipationChoiceRequestDtoWrapper>? action = null)
        {
            SaveParticipationChoiceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSaveParticipationChoiceInIndkaldelseV2Facade();
            action?.Invoke(input);
            SaveParticipationChoiceRequestDto body = input.Build();

            await SaveParticipationChoice(body);
        }

        public class SaveParticipationChoiceRequestDtoWrapper
        {
             public DeltagelsesvalgTypeCodeList ParticipationChoiceType { get; set; }
             public Boolean ParticipateInMeeting { get; set; }

             public SaveParticipationChoiceRequestDto Build()
             {
                 return new SaveParticipationChoiceRequestDto(ParticipationChoiceType, ParticipateInMeeting);
             }
        }

        public async Task UpdateAuthorityParticipant(Guid myndighedsdeltagerid, UpdateAuthorityParticipantRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAuthorityParticipantAsync(civilRegistrationIdentifier, myndighedsdeltagerid, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAuthorityParticipant(Guid myndighedsdeltagerid, Action<UpdateAuthorityParticipantRequestDtoWrapper>? action = null)
        {
            UpdateAuthorityParticipantRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAuthorityParticipantInIndkaldelseV2Facade();
            action?.Invoke(input);
            UpdateAuthorityParticipantRequestDto body = input.Build();

            await UpdateAuthorityParticipant(myndighedsdeltagerid, body);
        }

        public class UpdateAuthorityParticipantRequestDtoWrapper
        {
             public Guid BookingIdentifier { get; set; }
             public string Name { get; set; }
             public string ContactDetails { get; set; }
             public string PhoneNumber { get; set; }
             public string EmailAddress { get; set; }
             public string ExternalId { get; set; }
             public DeltagerrolleTypeCodeList ParticipationRole { get; set; }
             public MoedeafbudsaarsagTypeCodeList? CancellationCause { get; set; }
             public string CancellationComment { get; set; }
             public Boolean AuthorityParticipantParticipate { get; set; }

             public UpdateAuthorityParticipantRequestDto Build()
             {
                 return new UpdateAuthorityParticipantRequestDto(CancellationCause, CancellationComment, ParticipationRole, ExternalId, EmailAddress, BookingIdentifier, ContactDetails, AuthorityParticipantParticipate, Name, PhoneNumber);
             }
        }

        public async Task UpdateBooking(Guid indkaldelseId, UpdateBookingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateBookingAsync(indkaldelseId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateBooking(Guid indkaldelseId, Action<UpdateBookingRequestDtoWrapper>? action = null)
        {
            UpdateBookingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateBookingInIndkaldelseV2Facade();
            action?.Invoke(input);
            UpdateBookingRequestDto body = input.Build();

            await UpdateBooking(indkaldelseId, body);
        }

        public class UpdateBookingRequestDtoWrapper
        {
             public DateTime? CancellationDeadline { get; set; }
             public DateTime MeetingStartDateTime { get; set; }
             public DateTime? MeetingEndDateTime { get; set; }
             public SamtaleTypeCodeList MeetingType { get; set; }
             public MoedeGruppeTypeCodeList MeetingGroupType { get; set; }
             public SamtaleformTypeCodeList MeetingFormType { get; set; }
             public Guid? GroupMeetingId { get; set; }
             public Boolean RebookingPossible { get; set; }
             public DateTime? RebookingDeadline { get; set; }
             public Boolean CancellationPossible { get; set; }
             public string MeetingTitle { get; set; }
             public string MeetingDescription { get; set; }
             public Boolean ShowCaseWorkerNameToCitizen { get; set; }
             public CaseWorkerDto AttendingCaseWorker { get; set; }
             public MeetingLocationDto MeetingLocation { get; set; }
             public ContactInformationDto ContactInformation { get; set; }
             public Boolean? SelfBooked { get; set; }
             public int? MeetingDuration { get; set; }
             public ICollection<AuthorityParticipantDto> AuthorityParticipant { get; set; }

             public UpdateBookingRequestDto Build()
             {
                 return new UpdateBookingRequestDto(AttendingCaseWorker, CancellationPossible, CancellationDeadline, GroupMeetingId, ContactInformation, MeetingDescription, MeetingGroupType, MeetingLocation, MeetingEndDateTime, MeetingStartDateTime, MeetingTitle, MeetingDuration, AuthorityParticipant, RebookingDeadline, RebookingPossible, MeetingFormType, MeetingType, SelfBooked, ShowCaseWorkerNameToCitizen);
             }
        }

        protected override IndkaldelseClient GetServiceClient(HttpClient httpClient) => new IndkaldelseClient(httpClient);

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
