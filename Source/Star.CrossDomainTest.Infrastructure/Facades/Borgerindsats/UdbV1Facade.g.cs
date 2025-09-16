#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.ClientApi.V1.Udb;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class UdbV1Facade : ServiceFacadeBase<UdbClient>
    {
        private readonly IBorgerindsatsDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerindsatsEndpointProvider _endpointProvider;

        public UdbV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerindsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerindsatsEndpointProvider>();
        }

        public async Task CloseSubscription(CloseUdbSubscriptionRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CloseSubscriptionAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CloseSubscription(Action<CloseUdbSubscriptionRequestDtoWrapper>? action = null)
        {
            CloseUdbSubscriptionRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCloseSubscriptionInUdbV1Facade();
            action?.Invoke(input);
            CloseUdbSubscriptionRequestDto body = input.Build();

            await CloseSubscription(body);
        }

        public class CloseUdbSubscriptionRequestDtoWrapper
        {
             public EducationSubscriptionCancellationCauseCodeTypeCodeList CancellationCause { get; set; }

             public CloseUdbSubscriptionRequestDto Build()
             {
                 return new CloseUdbSubscriptionRequestDto(CancellationCause);
             }
        }

        public async Task CreateSubscription(CreateUdbSubscriptionRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateSubscriptionAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateSubscription(Action<CreateUdbSubscriptionRequestDtoWrapper>? action = null)
        {
            CreateUdbSubscriptionRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateSubscriptionInUdbV1Facade();
            action?.Invoke(input);
            CreateUdbSubscriptionRequestDto body = input.Build();

            await CreateSubscription(body);
        }

        public class CreateUdbSubscriptionRequestDtoWrapper
        {
             public DateTime? SubscriptionStartDate { get; set; }

             public CreateUdbSubscriptionRequestDto Build()
             {
                 return new CreateUdbSubscriptionRequestDto(SubscriptionStartDate);
             }
        }

        public async Task<GetUdbSubscriptionResponseDto> GetSubscription()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSubscriptionAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetUdbEventsResponseDto> GetUdbEvents(string educationSourceCode)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetUdbEventsAsync(civilRegistrationIdentifier, educationSourceCode, activeOrganisation, requestUserMetadata));
        }

        protected override UdbClient GetServiceClient(HttpClient httpClient) => new UdbClient(httpClient);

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
