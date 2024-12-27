namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling_ext
{
    public class YdelsesudstillingEndpointProvider : EndpointProviderBase, IYdelsesudstillingEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public YdelsesudstillingEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        protected override string EndpointSuffix => "ydelsesudstilling";
    }
}