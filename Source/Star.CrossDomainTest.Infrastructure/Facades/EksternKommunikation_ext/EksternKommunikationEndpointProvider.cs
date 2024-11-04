namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation_ext
{
    public class EksternKommunikationEndpointProvider : IEksternKommunikationEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public EksternKommunikationEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        public string GetEndpoint() => $"https://localhost:{_environment!.ApiGateway!.WebApi!.GetMappedPublicPort(443)}/api/eksternkommunikation/";
    }
}
