#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.ClientApi.V1.IllnessRecoveryInformation;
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
    public partial class IllnessRecoveryInformationV1Facade : ServiceFacadeBase<IllnessRecoveryInformationClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public IllnessRecoveryInformationV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<Guid> CreateIllness(IllnessRecoveryInformationCreateIllnessRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateIllnessAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateIllness(Action<IllnessRecoveryInformationCreateIllnessRequestDtoWrapper>? action = null)
        {
            IllnessRecoveryInformationCreateIllnessRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateIllnessInIllnessRecoveryInformationV1Facade();
            action?.Invoke(input);
            IllnessRecoveryInformationCreateIllnessRequestDto body = input.Build();

            return await CreateIllness(body);
        }

        public class IllnessRecoveryInformationCreateIllnessRequestDtoWrapper
        {
             public IllnessDto Illness { get; set; }
             public SustenanceSystemCaseTypeCodeList SustenanceSystemCaseTypeId { get; set; }

             public IllnessRecoveryInformationCreateIllnessRequestDto Build()
             {
                 return new IllnessRecoveryInformationCreateIllnessRequestDto(SustenanceSystemCaseTypeId, Illness);
             }
        }

        public async Task CreateRecovery(IllnessRecoveryInformationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateRecoveryAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateRecovery(Action<IllnessRecoveryInformationRequestDtoWrapper>? action = null)
        {
            IllnessRecoveryInformationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateRecoveryInIllnessRecoveryInformationV1Facade();
            action?.Invoke(input);
            IllnessRecoveryInformationRequestDto body = input.Build();

            await CreateRecovery(body);
        }

        public class IllnessRecoveryInformationRequestDtoWrapper
        {
             public IllnessDto Illness { get; set; }

             public IllnessRecoveryInformationRequestDto Build()
             {
                 return new IllnessRecoveryInformationRequestDto(Illness);
             }
        }

        protected override IllnessRecoveryInformationClient GetServiceClient(HttpClient httpClient) => new IllnessRecoveryInformationClient(httpClient);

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
