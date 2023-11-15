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
                WebApiContainer? api = businessDomain.GetWebApi().WebApi;
                if (api != null)
                {
                    yield return CreateEndpoint(api, isWebApp: false);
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
