using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    public class VisiteringOgStatusEndpointProvider : IVisiteringOgStatusEndpointProvider
    {
        private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;

        public VisiteringOgStatusEndpointProvider(IContainerEnvironmentBuilder containerEnvironmentBuilder)
        {
            _containerEnvironmentBuilder = containerEnvironmentBuilder;
        }
        public string GetEndpoint() => $"https://localhost:{_containerEnvironmentBuilder!.VisiteringOgStatus!.WebApi!.GetMappedPublicPort(443)}/";
    }
}