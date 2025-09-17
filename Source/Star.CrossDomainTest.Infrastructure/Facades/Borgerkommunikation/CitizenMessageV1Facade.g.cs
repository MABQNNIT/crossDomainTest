#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.ClientApi.V1.CitizenMessage;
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
    public partial class CitizenMessageV1Facade : ServiceFacadeBase<CitizenMessageClient>
    {
        private readonly IBorgerkommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerkommunikationEndpointProvider _endpointProvider;

        public CitizenMessageV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerkommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerkommunikationEndpointProvider>();
        }

        public async Task<CreateCitizenMessageResponseDto> CreateCitizenMessage(CreateCitizenMessageRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateCitizenMessageAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateCitizenMessageResponseDto> CreateCitizenMessage(Action<CreateCitizenMessageRequestDtoWrapper>? action = null)
        {
            CreateCitizenMessageRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateCitizenMessageInCitizenMessageV1Facade();
            action?.Invoke(input);
            CreateCitizenMessageRequestDto body = input.Build();

            return await CreateCitizenMessage(body);
        }

        public class CreateCitizenMessageRequestDtoWrapper
        {
             public FromUserDto FromUser { get; set; }
             public PersonsDto PersonCivilRegistrationIdentifierCollection { get; set; }
             public CitizenMessageContextTypeCodeList ContextTypeIdentifier { get; set; }
             public string Title { get; set; }
             public string Text { get; set; }
             public CitizenMessageResponseTypeCodeList CitizenMessageResponseTypeIdentifier { get; set; }
             public CitizenMessageChannelTypeCodeList CitizenMessageChannelTypeIdentifier { get; set; }
             public CitizenMessageRecipientDto CitizenMessageRecipient { get; set; }
             public Boolean ShowInMessagebox { get; set; }
             public DateTime? MessageVisibleFromDate { get; set; }
             public DateTime? MessageVisibleToDate { get; set; }
             public DateTime? MessageLatestReply { get; set; }
             public MessageImportanceTypeCodeList MessageImportantIdentifier { get; set; }
             public ICollection<MessageDocumentDto> MessageDocumentCollection { get; set; }
             public Boolean ArchiveMessage { get; set; }
             public string CitizenMessageTag { get; set; }

             public CreateCitizenMessageRequestDto Build()
             {
                 return new CreateCitizenMessageRequestDto(CitizenMessageChannelTypeIdentifier, FromUser, ArchiveMessage, MessageVisibleFromDate, MessageVisibleToDate, CitizenMessageTag, CitizenMessageResponseTypeIdentifier, ContextTypeIdentifier, CitizenMessageRecipient, PersonCivilRegistrationIdentifierCollection, MessageLatestReply, Text, Title, MessageDocumentCollection, MessageImportantIdentifier, ShowInMessagebox);
             }
        }

        public async Task<CreateCitizenMessageReplyResponseDto> CreateCitizenMessageReply(Guid borgerbeskedIdentifier, CreateCitizenMessageReplyRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateCitizenMessageReplyAsync(civilRegistrationIdentifier, borgerbeskedIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateCitizenMessageReplyResponseDto> CreateCitizenMessageReply(Guid borgerbeskedIdentifier, Action<CreateCitizenMessageReplyRequestDtoWrapper>? action = null)
        {
            CreateCitizenMessageReplyRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateCitizenMessageReplyInCitizenMessageV1Facade();
            action?.Invoke(input);
            CreateCitizenMessageReplyRequestDto body = input.Build();

            return await CreateCitizenMessageReply(borgerbeskedIdentifier, body);
        }

        public class CreateCitizenMessageReplyRequestDtoWrapper
        {
             public FromUserDto FromUser { get; set; }
             public string Text { get; set; }
             public ICollection<MessageDocumentDto> MessageDocumentCollection { get; set; }

             public CreateCitizenMessageReplyRequestDto Build()
             {
                 return new CreateCitizenMessageReplyRequestDto(FromUser, Text, MessageDocumentCollection);
             }
        }

        public async Task<GetCitizenMessageResponseDto> GetCitizenMessage(CitizenMessageContextTypeCodeList? indholdstype, Boolean svarSkalMedtages, Boolean kunUlaeste)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCitizenMessageAsync(civilRegistrationIdentifier, indholdstype, svarSkalMedtages, kunUlaeste, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCitizenMessageByIdentifierResponseDto> GetCitizenMessageByIdentifier(Guid borgerbeskedIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCitizenMessageByIdentifierAsync(civilRegistrationIdentifier, borgerbeskedIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCitizenMessageCompanyResponseDto> GetCitizenMessageCompany(string cvrEnhedsid, string pNummer, Guid virksomhedKontaktIdentifier, CitizenMessageContextTypeCodeList? indholdstype, Boolean svarSkalMedtages, Boolean kunUlaeste)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCitizenMessageCompanyAsync(cvrEnhedsid, pNummer, virksomhedKontaktIdentifier, indholdstype, svarSkalMedtages, kunUlaeste, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCitizenMessageDocumentResponseDto> GetCitizenMessageDocument(Guid dokumentIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCitizenMessageDocumentAsync(civilRegistrationIdentifier, dokumentIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateCitizenMessageMark(Guid borgerbeskedIdentifier, UpdateCitizenMessageMarkRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCitizenMessageMarkAsync(borgerbeskedIdentifier, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCitizenMessageMark(Guid borgerbeskedIdentifier, Action<UpdateCitizenMessageMarkRequestDtoWrapper>? action = null)
        {
            UpdateCitizenMessageMarkRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCitizenMessageMarkInCitizenMessageV1Facade();
            action?.Invoke(input);
            UpdateCitizenMessageMarkRequestDto body = input.Build();

            await UpdateCitizenMessageMark(borgerbeskedIdentifier, body);
        }

        public class UpdateCitizenMessageMarkRequestDtoWrapper
        {
             public CitizenMessageMarkTypeCodeList MessageMark { get; set; }

             public UpdateCitizenMessageMarkRequestDto Build()
             {
                 return new UpdateCitizenMessageMarkRequestDto(MessageMark);
             }
        }

        public async Task UpdateCitizenMessageReplyStatus(Guid borgerbeskedIdentifier, Guid borgerbeskedsvarIdentifier, UpdateCitizenMessageReplyStatusRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCitizenMessageReplyStatusAsync(borgerbeskedIdentifier, borgerbeskedsvarIdentifier, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCitizenMessageReplyStatus(Guid borgerbeskedIdentifier, Guid borgerbeskedsvarIdentifier, Action<UpdateCitizenMessageReplyStatusRequestDtoWrapper>? action = null)
        {
            UpdateCitizenMessageReplyStatusRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCitizenMessageReplyStatusInCitizenMessageV1Facade();
            action?.Invoke(input);
            UpdateCitizenMessageReplyStatusRequestDto body = input.Build();

            await UpdateCitizenMessageReplyStatus(borgerbeskedIdentifier, borgerbeskedsvarIdentifier, body);
        }

        public class UpdateCitizenMessageReplyStatusRequestDtoWrapper
        {
             public CitizenMessageStatusTypeCodeList MessageStatus { get; set; }
             public string CorrectionComment { get; set; }

             public UpdateCitizenMessageReplyStatusRequestDto Build()
             {
                 return new UpdateCitizenMessageReplyStatusRequestDto(CorrectionComment, MessageStatus);
             }
        }

        public async Task UpdateCitizenMessageStatus(Guid borgerbeskedIdentifier, UpdateCitizenMessageStatusRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCitizenMessageStatusAsync(borgerbeskedIdentifier, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCitizenMessageStatus(Guid borgerbeskedIdentifier, Action<UpdateCitizenMessageStatusRequestDtoWrapper>? action = null)
        {
            UpdateCitizenMessageStatusRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCitizenMessageStatusInCitizenMessageV1Facade();
            action?.Invoke(input);
            UpdateCitizenMessageStatusRequestDto body = input.Build();

            await UpdateCitizenMessageStatus(borgerbeskedIdentifier, body);
        }

        public class UpdateCitizenMessageStatusRequestDtoWrapper
        {
             public CitizenMessageStatusTypeCodeList MessageStatus { get; set; }
             public string CorrectionComment { get; set; }

             public UpdateCitizenMessageStatusRequestDto Build()
             {
                 return new UpdateCitizenMessageStatusRequestDto(CorrectionComment, MessageStatus);
             }
        }

        protected override CitizenMessageClient GetServiceClient(HttpClient httpClient) => new CitizenMessageClient(httpClient);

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
