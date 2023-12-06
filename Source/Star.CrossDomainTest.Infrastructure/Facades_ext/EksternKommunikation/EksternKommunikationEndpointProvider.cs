namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    public class EksternKommunikationEndpointProvider : IEksternKommunikationEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public EksternKommunikationEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }
        public string GetEndpoint() => $"https://localhost:{_environment!.EksternKommunikation!.WebApi!.GetMappedPublicPort(443)}/";
    }
}
