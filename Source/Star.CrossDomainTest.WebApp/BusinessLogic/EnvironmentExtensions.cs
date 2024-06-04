using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public static class EnvironmentExtensions
    {
        public static IEnumerable<DockerEndpoint> GetWebApiEndpoints(this IContainerEnvironment environment)
        {
            foreach (var businessDomain in environment.GetBusinessDomains())
            {
                WebApiContainer? apiContainer = businessDomain.GetWebApi().WebApi;
                if (apiContainer != null)
                {
                    yield return CreateEndpoint(apiContainer, isWebApp: false);
                }
            }
            if (environment.Lss.WebApp is not null)
            {
                yield return CreateEndpoint(environment.Lss.WebApp, isWebApp: true);
            }
        }

        private static DockerEndpoint CreateEndpoint(IContainer container, bool isWebApp)
        {
            return new DockerEndpoint(container.Image.Name, $"https://star.localhost:{container.GetMappedPublicPort(443)}", isWebApp);
        }
    }
}
