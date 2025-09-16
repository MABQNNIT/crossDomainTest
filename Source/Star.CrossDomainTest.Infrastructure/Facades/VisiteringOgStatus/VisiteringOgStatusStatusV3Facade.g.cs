#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.ClientApi.V3.VisiteringOgStatusStatus;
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
    public partial class VisiteringOgStatusStatusV3Facade : ServiceFacadeBase<VisiteringOgStatusStatusClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public VisiteringOgStatusStatusV3Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<GetPersonExemptionsResponseDto> GetPersonExemptions(GetPersonExemptionsRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.GetPersonExemptionsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<GetPersonExemptionsResponseDto> GetPersonExemptions(Action<GetPersonExemptionsRequestDtoWrapper>? action = null)
        {
            GetPersonExemptionsRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetPersonExemptionsInVisiteringOgStatusStatusV3Facade();
            action?.Invoke(input);
            GetPersonExemptionsRequestDto body = input.Build();

            return await GetPersonExemptions(body);
        }

        public class GetPersonExemptionsRequestDtoWrapper
        {
             public DateTime? ExemptionDate { get; set; }

             public GetPersonExemptionsRequestDto Build()
             {
                 return new GetPersonExemptionsRequestDto(ExemptionDate);
             }
        }

        public async Task<GetPersonVisiteringOgStatusStatusResponseDto> GetPersonVisiteringOgStatusStatus()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonVisiteringOgStatusStatusAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSelfServiceResponseDto> GetSelfService()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSelfServiceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override VisiteringOgStatusStatusClient GetServiceClient(HttpClient httpClient) => new VisiteringOgStatusStatusClient(httpClient);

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
