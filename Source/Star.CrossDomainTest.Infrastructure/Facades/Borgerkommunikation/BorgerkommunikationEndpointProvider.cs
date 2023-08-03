using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    public class BorgerkommunikationEndpointProvider : IBorgerkommunikationEndpointProvider
    {
        private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;

        public BorgerkommunikationEndpointProvider(IContainerEnvironmentBuilder containerEnvironmentBuilder)
        {
            _containerEnvironmentBuilder = containerEnvironmentBuilder;
        }
        public string GetEndpoint() => $"https://localhost:{_containerEnvironmentBuilder!.Borgerkommunikation!.WebApi!.GetMappedPublicPort(443)}/";
    }
}