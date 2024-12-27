namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation_ext
{
    public class BorgerkommunikationEndpointProvider : EndpointProviderBase, IBorgerkommunikationEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public BorgerkommunikationEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        protected override string EndpointSuffix => "borgerkommunikation";
    }
}