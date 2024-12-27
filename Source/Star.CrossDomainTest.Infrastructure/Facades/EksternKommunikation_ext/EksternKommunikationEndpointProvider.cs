namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation_ext
{
    public class EksternKommunikationEndpointProvider : EndpointProviderBase, IEksternKommunikationEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public EksternKommunikationEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        protected override string EndpointSuffix => "eksternkommunikation";
    }
}
