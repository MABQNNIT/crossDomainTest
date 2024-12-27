namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus_ext
{
    public class VisiteringOgStatusEndpointProvider : EndpointProviderBase, IVisiteringOgStatusEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public VisiteringOgStatusEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        protected override string EndpointSuffix => "visiteringogstatus";
    }
}