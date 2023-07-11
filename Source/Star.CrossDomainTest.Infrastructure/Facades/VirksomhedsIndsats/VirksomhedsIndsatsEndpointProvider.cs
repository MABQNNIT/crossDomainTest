using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    public class VirksomhedsIndsatsEndpointProvider : IVirksomhedsIndsatsEndpointProvider
    {
        private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;

        public VirksomhedsIndsatsEndpointProvider(IContainerEnvironmentBuilder containerEnvironmentBuilder)
        {
            _containerEnvironmentBuilder = containerEnvironmentBuilder;
        }
        public string GetEndpoint() => $"https://localhost:{_containerEnvironmentBuilder!.VirksomhedsIndsats!.WebApi!.GetMappedPublicPort(443)}/";
    }
}