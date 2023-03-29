using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.Shared;
using Star.JobSearch.ClientApi.V1.Joboenske;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch.V1
{
    public class JoboenskeV1Facade : ServiceFacadeBase<JoboenskeClient>
    {
        public JoboenskeV1Facade(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
        }

        public async Task CreateJoboensker(string conceptUriDa, Guid? aliasIdentifier = null, bool harUddannelse = true, int? maanederMedErfaring = 12, int? aarSidstBrugt = 2022)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = JobSearchHeaderFactory.CreateActiveOrganisation();
            RequestUserMetadataDto requestUserMetadata = JobSearchHeaderFactory.CreateRequestUserMetadata(SecurityContext);
            JoboenskerDto request = new JoboenskerDto(new[] { new JoboenskeDto(aliasIdentifier, conceptUriDa, harUddannelse, maanederMedErfaring, aarSidstBrugt) });

            await Execute(x => x.CreateJoboenskerAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, Guid.NewGuid().ToString(), request));
        }

        protected override JoboenskeClient GetServiceClient(HttpClient httpClient) => new JoboenskeClient(httpClient);

        protected override string GetEndpoint() => "https://localhost:6001/";
    }
}