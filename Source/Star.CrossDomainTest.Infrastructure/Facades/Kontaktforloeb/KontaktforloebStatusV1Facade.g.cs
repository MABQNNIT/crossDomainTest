#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Kontaktforloeb.ClientApi.Shared;
using Star.Kontaktforloeb.ClientApi.V1.KontaktforloebStatus;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class KontaktforloebStatusV1Facade : ServiceFacadeBase<KontaktforloebStatusClient>
    {
        private readonly IKontaktforloebDefaultDataProvider _defaultDataProvider;
        private readonly IKontaktforloebEndpointProvider _endpointProvider;

        public KontaktforloebStatusV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IKontaktforloebDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IKontaktforloebEndpointProvider>();
        }

        public async Task<GetKontaktforloebStatusResponseDto> GetKontaktforloebStatus()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetKontaktforloebStatusAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override KontaktforloebStatusClient GetServiceClient(HttpClient httpClient) => new KontaktforloebStatusClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.ImpersonatedAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.ImpersonatedAuthority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.CallingAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.CallingAuthority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto((RequestUserTypeCodeList)securityContext.Caller.CallerType, securityContext.Caller.Email, securityContext.Caller.Identifier, securityContext.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
