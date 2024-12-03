namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation_ext
{
    public class BorgerkommunikationEndpointProvider : IBorgerkommunikationEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public BorgerkommunikationEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        public string GetEndpoint() => $"https://localhost:{_environment!.ApiGateway!.WebApi!.GetMappedPublicPort(443)}/api/borgerkommunikation/";
    }
}