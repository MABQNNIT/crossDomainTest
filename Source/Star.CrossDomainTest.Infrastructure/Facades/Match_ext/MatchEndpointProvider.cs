using Star.CrossDomainTest.Infrastructure.Facades.Match;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match_ext
{
    public class MatchEndpointProvider : IMatchEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public MatchEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        public string GetEndpoint() => $"https://localhost:{_environment!.ApiGateway!.WebApi!.GetMappedPublicPort(443)}/api/match/";
    }
}