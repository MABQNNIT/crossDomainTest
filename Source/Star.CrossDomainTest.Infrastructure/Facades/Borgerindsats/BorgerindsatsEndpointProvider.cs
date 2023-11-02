namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    public class BorgerindsatsEndpointProvider : IBorgerindsatsEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public BorgerindsatsEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }
        public string GetEndpoint() => $"https://localhost:{_environment!.Borgerindsats!.WebApi!.GetMappedPublicPort(443)}/";
    }
}