using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.Shared;
using Star.JobSearch.ClientApi.V1.CodeLists;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch.V1
{
    public class CodeListsV1Facade : ServiceFacadeBase<CodeListsClient>
    {
        public CodeListsV1Facade(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
        }

        public async Task<ICollection<CodeListDto>> GetCodeLists()
        {
            ActiveOrganisationDto activeOrganisation = JobSearchHeaderFactory.CreateActiveOrganisation();
            RequestUserMetadataDto requestUserMetadata = JobSearchHeaderFactory.CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCodeListsAsync(activeOrganisation, requestUserMetadata));
        }

        protected override CodeListsClient GetServiceClient(HttpClient httpClient) => new CodeListsClient(httpClient);

        protected override string GetEndpoint() => "https://localhost:5010/";
    }
}