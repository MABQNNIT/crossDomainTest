#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Ydelsesudstilling.ClientApi.Shared;
using Star.Ydelsesudstilling.ClientApi.V1.Virksomhedsdashboard;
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
    public partial class VirksomhedsdashboardV1Facade : ServiceFacadeBase<VirksomhedsdashboardClient>
    {
        private readonly IYdelsesudstillingDefaultDataProvider _defaultDataProvider;
        private readonly IYdelsesudstillingEndpointProvider _endpointProvider;

        public VirksomhedsdashboardV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IYdelsesudstillingDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IYdelsesudstillingEndpointProvider>();
        }

        public async Task<GetSenesteRelevanteCverResponseDto> GetSenesteRelevanteCver(string cvrNummer, string pNummer, Guid? kontaktpersonId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSenesteRelevanteCverAsync(cvrNummer, pNummer, kontaktpersonId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetMetricDataResponseDto> GetVirksomhedsMetriskData(string cvrNummer, string pNummer, Guid? kontaktpersonId, IEnumerable<int> metriskeTyper)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetVirksomhedsMetriskDataAsync(cvrNummer, pNummer, kontaktpersonId, metriskeTyper, activeOrganisation, requestUserMetadata));
        }

        protected override VirksomhedsdashboardClient GetServiceClient(HttpClient httpClient) => new VirksomhedsdashboardClient(httpClient);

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
