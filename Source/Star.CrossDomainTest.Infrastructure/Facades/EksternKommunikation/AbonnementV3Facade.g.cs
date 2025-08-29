#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V3.Abonnement;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AbonnementV3Facade : ServiceFacadeBase<AbonnementClient>
    {
        private readonly IEksternKommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IEksternKommunikationEndpointProvider _endpointProvider;

        public AbonnementV3Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksternKommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksternKommunikationEndpointProvider>();
        }

        public async Task<Guid> CreateSubscriberSystem(CreateSubscriberSystemRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateSubscriberSystemAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateSubscriberSystem(Action<CreateSubscriberSystemRequestDtoWrapper>? action = null)
        {
            CreateSubscriberSystemRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateSubscriberSystemInAbonnementV3Facade();
            action?.Invoke(input);
            CreateSubscriberSystemRequestDto body = input.Build();

            return await CreateSubscriberSystem(body);
        }

        public class CreateSubscriberSystemRequestDtoWrapper
        {
             public string Name { get; set; }
             public string BaseUrl { get; set; }
             public string EmailAddress { get; set; }
             public ClientSystemTypeCodeList ClientSystemType { get; set; }

             public CreateSubscriberSystemRequestDto Build()
             {
                 return new CreateSubscriberSystemRequestDto(BaseUrl, ClientSystemType, EmailAddress, Name);
             }
        }

        public async Task DeleteSubscriberSystem(Guid systemIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteSubscriberSystemAsync(systemIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<SubscriberSystemDto> GetSubscriberSystem(Guid systemIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSubscriberSystemAsync(systemIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSubscriberSystemResponseDto> GetSubscriberSystems()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSubscriberSystemsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSubscriptionResponseDto> GetSubscriptions(Guid? subscriberSystemIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSubscriptionsAsync(subscriberSystemIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task SyncSubscriptions(SyncSubscriptionRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SyncSubscriptionsAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SyncSubscriptions(Action<SyncSubscriptionRequestDtoWrapper>? action = null)
        {
            SyncSubscriptionRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSyncSubscriptionsInAbonnementV3Facade();
            action?.Invoke(input);
            SyncSubscriptionRequestDto body = input.Build();

            await SyncSubscriptions(body);
        }

        public class SyncSubscriptionRequestDtoWrapper
        {
             public Guid SystemIdentifier { get; set; }
             public ICollection<SyncSubscriptionDto> Subscriptions { get; set; }

             public SyncSubscriptionRequestDto Build()
             {
                 return new SyncSubscriptionRequestDto(Subscriptions, SystemIdentifier);
             }
        }

        public async Task UpdateSubscriberSystem(Guid systemIdentifier, UpdateSubscriberSystemRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateSubscriberSystemAsync(systemIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateSubscriberSystem(Guid systemIdentifier, Action<UpdateSubscriberSystemRequestDtoWrapper>? action = null)
        {
            UpdateSubscriberSystemRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateSubscriberSystemInAbonnementV3Facade();
            action?.Invoke(input);
            UpdateSubscriberSystemRequestDto body = input.Build();

            await UpdateSubscriberSystem(systemIdentifier, body);
        }

        public class UpdateSubscriberSystemRequestDtoWrapper
        {
             public string Name { get; set; }
             public string BaseUrl { get; set; }
             public string EmailAddress { get; set; }

             public UpdateSubscriberSystemRequestDto Build()
             {
                 return new UpdateSubscriberSystemRequestDto(BaseUrl, EmailAddress, Name);
             }
        }

        protected override AbonnementClient GetServiceClient(HttpClient httpClient) => new AbonnementClient(httpClient);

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
