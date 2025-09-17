#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Foundation.Communication.Common;
using Star.Foundation.Communication.Sms;
using Star.Foundation.Communication.Email;
using Star.EksternKommunikation.ClientApi.V1.ExternalCommunicationStatus;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class ExternalCommunicationStatusV1Facade : ServiceFacadeBase<ExternalCommunicationStatusClient>
    {
        private readonly IEksternKommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IEksternKommunikationEndpointProvider _endpointProvider;

        public ExternalCommunicationStatusV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksternKommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksternKommunikationEndpointProvider>();
        }

        public async Task<GetNemSmsSubscriptionResponseDto> GetPersonNemSmsSubscription()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonNemSmsSubscriptionAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<NotificationStatusEmailResponseDto> NotificationStatusEmail(NotificationStatusEmailRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.NotificationStatusEmailAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<NotificationStatusEmailResponseDto> NotificationStatusEmail(Action<NotificationStatusEmailRequestDtoWrapper>? action = null)
        {
            NotificationStatusEmailRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForNotificationStatusEmailInExternalCommunicationStatusV1Facade();
            action?.Invoke(input);
            NotificationStatusEmailRequestDto body = input.Build();

            return await NotificationStatusEmail(body);
        }

        public class NotificationStatusEmailRequestDtoWrapper
        {
             public CitizenNotificationMessageTypeCodeList? CitizenNotificationMessageType { get; set; }
             public DateTime? SearchStartDate { get; set; }
             public DateTime? SearchEndDate { get; set; }
             public Boolean? SentValidator { get; set; }
             public string EmailAddress { get; set; }

             public NotificationStatusEmailRequestDto Build()
             {
                 return new NotificationStatusEmailRequestDto(CitizenNotificationMessageType, EmailAddress, SentValidator, SearchEndDate, SearchStartDate);
             }
        }

        public async Task<NotificationStatusSmsResponseDto> NotificationStatusSms(NotificationStatusSmsRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.NotificationStatusSmsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<NotificationStatusSmsResponseDto> NotificationStatusSms(Action<NotificationStatusSmsRequestDtoWrapper>? action = null)
        {
            NotificationStatusSmsRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForNotificationStatusSmsInExternalCommunicationStatusV1Facade();
            action?.Invoke(input);
            NotificationStatusSmsRequestDto body = input.Build();

            return await NotificationStatusSms(body);
        }

        public class NotificationStatusSmsRequestDtoWrapper
        {
             public CitizenNotificationMessageTypeCodeList? CitizenNotificationMessageType { get; set; }
             public DateTime? SearchStartDate { get; set; }
             public DateTime? SearchEndDate { get; set; }
             public Boolean? SentValidator { get; set; }

             public NotificationStatusSmsRequestDto Build()
             {
                 return new NotificationStatusSmsRequestDto(CitizenNotificationMessageType, SentValidator, SearchEndDate, SearchStartDate);
             }
        }

        protected override ExternalCommunicationStatusClient GetServiceClient(HttpClient httpClient) => new ExternalCommunicationStatusClient(httpClient);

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
