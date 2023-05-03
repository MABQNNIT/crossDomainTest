namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public class JobSearchEndpointProvider : IJobSearchEndpointProvider
    {
        public string GetEndpoint() => "https://localhost:5010/";
    }
}
