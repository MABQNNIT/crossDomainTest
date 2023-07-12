using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    public class MatchEndpointProvider : IMatchEndpointProvider
    {
        private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;

        public MatchEndpointProvider(IContainerEnvironmentBuilder containerEnvironmentBuilder)
        {
            _containerEnvironmentBuilder = containerEnvironmentBuilder;
        }
        public string GetEndpoint() => $"https://localhost:{_containerEnvironmentBuilder!.Match!.WebApi!.GetMappedPublicPort(443)}/";
    }
}