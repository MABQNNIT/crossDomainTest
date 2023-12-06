namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    public class MatchEndpointProvider : IMatchEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public MatchEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }
        public string GetEndpoint() => $"https://localhost:{_environment!.Match!.WebApi!.GetMappedPublicPort(443)}/";
    }
}