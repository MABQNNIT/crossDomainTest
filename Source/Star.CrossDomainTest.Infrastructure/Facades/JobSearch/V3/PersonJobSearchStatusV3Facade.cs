using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.Shared;
using Star.JobSearch.ClientApi.V3.PersonJobSearchStatus;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch.V3
{
    public class PersonJobSearchStatusV3Facade : ServiceFacadeBase<PersonJobSearchStatusClient>
    {
        public PersonJobSearchStatusV3Facade(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
        }

        public async Task<GetPersonJobSearchStatusResponseDto> GetPersonJobSearchStatus()
        {
            ActiveOrganisationDto activeOrganisation = JobSearchHeaderFactory.CreateActiveOrganisation();
            RequestUserMetadataDto requestUserMetadata = JobSearchHeaderFactory.CreateRequestUserMetadata(SecurityContext);
            return await Execute(x => x.GetPersonJobSearchStatusAsync(TestPerson.CivilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override PersonJobSearchStatusClient GetServiceClient(HttpClient httpClient) => new PersonJobSearchStatusClient(httpClient);

        protected override string GetEndpoint() => "https://localhost:5010/";
    }
}