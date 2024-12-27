using Star.CrossDomainTest.Infrastructure.Facades.Match;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match_ext
{
    public class MatchEndpointProvider : EndpointProviderBase, IMatchEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public MatchEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        protected override string EndpointSuffix => "match";
    }
}