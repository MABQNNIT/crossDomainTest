namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus_ext
{
    public class VisiteringOgStatusEndpointProvider : IVisiteringOgStatusEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public VisiteringOgStatusEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        public string GetEndpoint() => $"https://localhost:{_environment!.ApiGateway!.WebApi!.GetMappedPublicPort(443)}/api/visiteringogstatus/";
    }
}