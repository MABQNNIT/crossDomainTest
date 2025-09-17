#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.ClientApi.V1.Plan;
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
    public partial class PlanV1Facade : ServiceFacadeBase<PlanClient>
    {
        private readonly IBorgerindsatsDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerindsatsEndpointProvider _endpointProvider;

        public PlanV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerindsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerindsatsEndpointProvider>();
        }

        public async Task<PublishPlanResponseDto> CreatePlan(CreatePlanRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreatePlanAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<PublishPlanResponseDto> CreatePlan(Action<CreatePlanRequestDtoWrapper>? action = null)
        {
            CreatePlanRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreatePlanInPlanV1Facade();
            action?.Invoke(input);
            CreatePlanRequestDto body = input.Build();

            return await CreatePlan(body);
        }

        public class CreatePlanRequestDtoWrapper
        {
             public PlanTypeCodeList PlanType { get; set; }
             public PlanmaalDto Planmaal { get; set; }

             public CreatePlanRequestDto Build()
             {
                 return new CreatePlanRequestDto(Planmaal, PlanType);
             }
        }

        protected override PlanClient GetServiceClient(HttpClient httpClient) => new PlanClient(httpClient);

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
