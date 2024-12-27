namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb_ext
{
    public class KontaktforloebEndpointProvider : EndpointProviderBase, IKontaktforloebEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public KontaktforloebEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        protected override string EndpointSuffix => "kontaktforloeb";
    }
}