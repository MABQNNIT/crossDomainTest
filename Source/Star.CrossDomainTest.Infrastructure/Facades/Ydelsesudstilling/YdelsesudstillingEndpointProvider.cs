using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling
{
    public class YdelsesudstillingEndpointProvider : IYdelsesudstillingEndpointProvider
    {
        private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;

        public YdelsesudstillingEndpointProvider(IContainerEnvironmentBuilder containerEnvironmentBuilder)
        {
            _containerEnvironmentBuilder = containerEnvironmentBuilder;
        }
        public string GetEndpoint() => $"https://localhost:{_containerEnvironmentBuilder!.Ydelsesudstilling!.WebApi!.GetMappedPublicPort(443)}/";
    }
}