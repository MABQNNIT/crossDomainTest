namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    public class VisiteringOgStatusEndpointProvider : IVisiteringOgStatusEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public VisiteringOgStatusEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }
        public string GetEndpoint() => $"https://localhost:{_environment!.VisiteringOgStatus!.WebApi!.GetMappedPublicPort(443)}/";
    }
}