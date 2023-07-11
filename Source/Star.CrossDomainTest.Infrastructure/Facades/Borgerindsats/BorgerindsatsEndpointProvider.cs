using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    public class BorgerindsatsEndpointProvider : IBorgerindsatsEndpointProvider
    {
        private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;

        public BorgerindsatsEndpointProvider(IContainerEnvironmentBuilder containerEnvironmentBuilder)
        {
            _containerEnvironmentBuilder = containerEnvironmentBuilder;
        }
        public string GetEndpoint() => $"https://localhost:{_containerEnvironmentBuilder!.Borgerindsats!.WebApi!.GetMappedPublicPort(443)}/";
    }
}