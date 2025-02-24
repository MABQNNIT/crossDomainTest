#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Borgerkommunikation.ClientApi.Shared;
using Star.Borgerkommunikation.ClientApi.V1.CitizenMessage;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;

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
                 return new CreateCitizenMessageRequestDto(CitizenMessageChannelTypeIdentifier, FromUser, ArchiveMessage, MessageVisibleFromDate, MessageVisibleToDate, CitizenMessageTag, 
                     CitizenMessageResponseTypeIdentifier, ContextTypeIdentifier, CitizenMessageRecipient, PersonCivilRegistrationIdentifierCollection, MessageLatestReply, Text, Title, 
                     MessageDocumentCollection, MessageImportantIdentifier, ShowInMessagebox);
             }
        }

        protected override CitizenMessageClient GetServiceClient(HttpClient httpClient) => new CitizenMessageClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.Actor.Authority.OrganisationCode, (OrganisationTypeCodeList)securityContext.Actor.Authority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.GetOriginalActor().Authority.OrganisationCode, (OrganisationTypeCodeList)securityContext.GetOriginalActor().Authority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto((RequestUserTypeCodeList)securityContext.Actor.Caller.CallerType, securityContext.Actor.Caller.Email, securityContext.Actor.Caller.Identifier, securityContext.Actor.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
