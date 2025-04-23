using Star.CrossDomainTest.Infrastructure.Facades.Match;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match_ext
{
    public class MatchEndpointProvider : EndpointProviderBase, IMatchEndpointProvider
    {
        protected override string ApplicationName => "match";
    }
}