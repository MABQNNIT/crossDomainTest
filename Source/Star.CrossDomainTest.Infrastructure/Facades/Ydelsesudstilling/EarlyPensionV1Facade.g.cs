#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Ydelsesudstilling.ClientApi.Shared;
using Star.Ydelsesudstilling.ClientApi.V1.EarlyPension;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EarlyPensionV1Facade : ServiceFacadeBase<EarlyPensionClient>
    {
        private readonly IYdelsesudstillingDefaultDataProvider _defaultDataProvider;
        private readonly IYdelsesudstillingEndpointProvider _endpointProvider;

        public EarlyPensionV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IYdelsesudstillingDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IYdelsesudstillingEndpointProvider>();
        }

        public async Task<Guid> CreateEarlyPension(Guid? tidligPensionIdentifier, CreateEarlyPensionRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateEarlyPensionAsync(civilRegistrationIdentifier, tidligPensionIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateEarlyPension(Guid? tidligPensionIdentifier, Action<CreateEarlyPensionRequestDtoWrapper>? action = null)
        {
            CreateEarlyPensionRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateEarlyPensionInEarlyPensionV1Facade();
            action?.Invoke(input);
            CreateEarlyPensionRequestDto body = input.Build();

            return await CreateEarlyPension(tidligPensionIdentifier, body);
        }

        public class CreateEarlyPensionRequestDtoWrapper
        {
             public EarlyPensionInfoDto EarlyPensionInfo { get; set; }
             public CompensationPaymentDto CompensationPayment { get; set; }

             public CreateEarlyPensionRequestDto Build()
             {
                 return new CreateEarlyPensionRequestDto(CompensationPayment, EarlyPensionInfo);
             }
        }

        public async Task<GetEarlyPensionResponseDto> GetEarlyPension(Guid tidligPensionIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEarlyPensionAsync(civilRegistrationIdentifier, tidligPensionIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetEarlyPensionResponseDto> GetEarlyPensions()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEarlyPensionsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override EarlyPensionClient GetServiceClient(HttpClient httpClient) => new EarlyPensionClient(httpClient);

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
