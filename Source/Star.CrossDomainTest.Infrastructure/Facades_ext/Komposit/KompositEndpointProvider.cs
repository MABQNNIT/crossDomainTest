namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit
{
    public class KompositEndpointProvider : IKompositEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public KompositEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }
        public string GetEndpoint() => $"https://localhost:{_environment!.Komposit!.WebApi!.GetMappedPublicPort(443)}/";
    }
}