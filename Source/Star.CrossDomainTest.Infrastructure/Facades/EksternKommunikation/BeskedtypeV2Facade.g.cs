#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V2.Beskedtype;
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
    public partial class BeskedtypeV2Facade : ServiceFacadeBase<BeskedtypeClient>
    {
        private readonly IEksternKommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IEksternKommunikationEndpointProvider _endpointProvider;

        public BeskedtypeV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksternKommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksternKommunikationEndpointProvider>();
        }

        public async Task CreateDistributionstrategy(CreateDistributionstrategyRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateDistributionstrategyAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateDistributionstrategy(Action<CreateDistributionstrategyRequestDtoWrapper>? action = null)
        {
            CreateDistributionstrategyRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateDistributionstrategyInBeskedtypeV2Facade();
            action?.Invoke(input);
            CreateDistributionstrategyRequestDto body = input.Build();

            await CreateDistributionstrategy(body);
        }

        public class CreateDistributionstrategyRequestDtoWrapper
        {
             public int EntityType { get; set; }
             public StrategyTypeCodeList Strategytype { get; set; }

             public CreateDistributionstrategyRequestDto Build()
             {
                 return new CreateDistributionstrategyRequestDto(EntityType, Strategytype);
             }
        }

        public async Task DeleteDistributionstrategy(DeleteDistributionstrategyRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteDistributionstrategyAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task DeleteDistributionstrategy(Action<DeleteDistributionstrategyRequestDtoWrapper>? action = null)
        {
            DeleteDistributionstrategyRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForDeleteDistributionstrategyInBeskedtypeV2Facade();
            action?.Invoke(input);
            DeleteDistributionstrategyRequestDto body = input.Build();

            await DeleteDistributionstrategy(body);
        }

        public class DeleteDistributionstrategyRequestDtoWrapper
        {
             public int EntityType { get; set; }
             public StrategyTypeCodeList Strategytype { get; set; }

             public DeleteDistributionstrategyRequestDto Build()
             {
                 return new DeleteDistributionstrategyRequestDto(EntityType, Strategytype);
             }
        }

        public async Task<GetDistributionstrategyResponseDto> GetDistributionstrategies()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetDistributionstrategiesAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetMessagetypeResponseDto> GetMessagetypes()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetMessagetypesAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPermittedMessageTypeSubscriptionResponseDto> GetPermittedMessageTypeSubscriptions()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPermittedMessageTypeSubscriptionsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateMessagetype(int entitetType, UpdateMessagetypeRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateMessagetypeAsync(entitetType, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateMessagetype(int entitetType, Action<UpdateMessagetypeRequestDtoWrapper>? action = null)
        {
            UpdateMessagetypeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateMessagetypeInBeskedtypeV2Facade();
            action?.Invoke(input);
            UpdateMessagetypeRequestDto body = input.Build();

            await UpdateMessagetype(entitetType, body);
        }

        public class UpdateMessagetypeRequestDtoWrapper
        {
             public string Name { get; set; }
             public string Description { get; set; }

             public UpdateMessagetypeRequestDto Build()
             {
                 return new UpdateMessagetypeRequestDto(Description, Name);
             }
        }

        protected override BeskedtypeClient GetServiceClient(HttpClient httpClient) => new BeskedtypeClient(httpClient);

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
