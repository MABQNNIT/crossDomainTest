namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling_ext
{
    public class YdelsesudstillingEndpointProvider : IYdelsesudstillingEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public YdelsesudstillingEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }
        public string GetEndpoint() => $"https://localhost:{_environment!.Ydelsesudstilling!.WebApi!.GetMappedPublicPort(443)}/";
    }
}