using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.Shared;
using Star.JobSearch.ClientApi.V2.Cv;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch.V2
{
    public class CvV2Facade : ServiceFacadeBase<CvClient>
    {
        public CvV2Facade(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
        }

        public async Task<GetCvResponseDto> GetCv()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = JobSearchHeaderFactory.CreateActiveOrganisation();
            RequestUserMetadataDto requestUserMetadata = JobSearchHeaderFactory.CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task CreateCv()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = JobSearchHeaderFactory.CreateActiveOrganisation();
            RequestUserMetadataDto requestUserMetadata = JobSearchHeaderFactory.CreateRequestUserMetadata(SecurityContext);

            await Execute(x => x.CreateCvAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, Guid.NewGuid().ToString()));
        }

        public async Task CreatePreviousJobExperience()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = JobSearchHeaderFactory.CreateActiveOrganisation();
            RequestUserMetadataDto requestUserMetadata = JobSearchHeaderFactory.CreateRequestUserMetadata(SecurityContext);

            Guid? aliasIdentifier = null;
            string conceptUriDa = null;
            string description = null;
            DateTime? end = null;
            string skillsGained = null;
            DateTime start = default;
            string title = null;
            string employer = null;

            CreatePreviousJobExperienceRequestDto request = new CreatePreviousJobExperienceRequestDto(aliasIdentifier, conceptUriDa, description, employer, end, skillsGained, start, title);
            await Execute(x => x.CreatePreviousJobExperienceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, Guid.NewGuid().ToString(), request));
        }

        protected override CvClient GetServiceClient(HttpClient httpClient) => new CvClient(httpClient);

        protected override string GetEndpoint() => "https://localhost:5010/";
    }
}