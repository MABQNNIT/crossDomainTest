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
using Star.Borgerindsats.ClientApi.V2.Plan;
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
    public partial class PlanV2Facade : ServiceFacadeBase<PlanClient>
    {
        private readonly IBorgerindsatsDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerindsatsEndpointProvider _endpointProvider;

        public PlanV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerindsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerindsatsEndpointProvider>();
        }

        public async Task<Guid> CreatePlan(CreatePlanRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreatePlanAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreatePlan(Action<CreatePlanRequestDtoWrapper>? action = null)
        {
            CreatePlanRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreatePlanInPlanV2Facade();
            action?.Invoke(input);
            CreatePlanRequestDto body = input.Build();

            return await CreatePlan(body);
        }

        public class CreatePlanRequestDtoWrapper
        {
             public PlanTypeCodeList PlanType { get; set; }
             public CreatePlanmaalDto Planmaal { get; set; }
             public UddannelsesplanDto UddannelsesPlan { get; set; }

             public CreatePlanRequestDto Build()
             {
                 return new CreatePlanRequestDto(Planmaal, PlanType, UddannelsesPlan);
             }
        }

        public async Task<Guid> CreatePlanMedId(Guid planversionIdentifier, CreatePlanRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreatePlanMedIdAsync(civilRegistrationIdentifier, planversionIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreatePlanMedId(Guid planversionIdentifier, Action<CreatePlanRequestDtoWrapper>? action = null)
        {
            CreatePlanRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreatePlanMedIdInPlanV2Facade();
            action?.Invoke(input);
            CreatePlanRequestDto body = input.Build();

            return await CreatePlanMedId(planversionIdentifier, body);
        }

        public async Task<GetPlanResponseDto> GetPlan(Guid planversionIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPlanAsync(civilRegistrationIdentifier, planversionIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPlanVersionerResponseDto> GetPlanVersioner()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPlanVersionerAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPlanResponseDto> GetSenestePlan()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSenestePlanAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateMaalbeskrivelse(Guid planVersionId, Guid maalId, UpdateMaalbeskrivelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateMaalbeskrivelseAsync(civilRegistrationIdentifier, planVersionId, maalId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateMaalbeskrivelse(Guid planVersionId, Guid maalId, Action<UpdateMaalbeskrivelseRequestDtoWrapper>? action = null)
        {
            UpdateMaalbeskrivelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateMaalbeskrivelseInPlanV2Facade();
            action?.Invoke(input);
            UpdateMaalbeskrivelseRequestDto body = input.Build();

            await UpdateMaalbeskrivelse(planVersionId, maalId, body);
        }

        public class UpdateMaalbeskrivelseRequestDtoWrapper
        {
             public string Maalbeskrivelse { get; set; }

             public UpdateMaalbeskrivelseRequestDto Build()
             {
                 return new UpdateMaalbeskrivelseRequestDto(Maalbeskrivelse);
             }
        }

        public async Task UpdatePlanbeskrivelse(Guid planVersionId, UpdatePlanbeskrivelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdatePlanbeskrivelseAsync(civilRegistrationIdentifier, planVersionId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdatePlanbeskrivelse(Guid planVersionId, Action<UpdatePlanbeskrivelseRequestDtoWrapper>? action = null)
        {
            UpdatePlanbeskrivelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdatePlanbeskrivelseInPlanV2Facade();
            action?.Invoke(input);
            UpdatePlanbeskrivelseRequestDto body = input.Build();

            await UpdatePlanbeskrivelse(planVersionId, body);
        }

        public class UpdatePlanbeskrivelseRequestDtoWrapper
        {
             public string PlanBeskrivelse { get; set; }

             public UpdatePlanbeskrivelseRequestDto Build()
             {
                 return new UpdatePlanbeskrivelseRequestDto(PlanBeskrivelse);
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
