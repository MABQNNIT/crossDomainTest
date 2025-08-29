#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Komposit.ClientApi.Shared;
using Star.Komposit.ClientApi.V1.CodeLists;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CodeListsV1Facade : ServiceFacadeBase<CodeListsClient>
    {
        private readonly IKompositDefaultDataProvider _defaultDataProvider;
        private readonly IKompositEndpointProvider _endpointProvider;

        public CodeListsV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IKompositDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IKompositEndpointProvider>();
        }

        public async Task<ICollection<AllServicesCodeListDto>> GetAllCodeLists()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAllCodeListsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<ICollection<AllServicesErrorCodeDto>> GetAllErrorCodeList()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAllErrorCodeListAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<CodeListDto> GetCodeList(string name)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCodeListAsync(name, activeOrganisation, requestUserMetadata));
        }

        public async Task<ICollection<CodeListDto>> GetCodeLists()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCodeListsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<ICollection<ErrorCodeDto>> GetErrorCodeList()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetErrorCodeListAsync(activeOrganisation, requestUserMetadata));
        }

        protected override CodeListsClient GetServiceClient(HttpClient httpClient) => new CodeListsClient(httpClient);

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
