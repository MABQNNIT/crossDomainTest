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
            //below is a poor solution, but it's the best I can do without changing the existing code
            try
            {
                return new DockerEndpoint(container.Image.Repository, $"https://star.localhost:{container.GetMappedPublicPort(443)}", isWebApp);
            }
            catch (NullReferenceException)
            {
                return new DockerEndpoint(container.Image.Repository, $"http://star.localhost:{container.GetMappedPublicPort(80)}", isWebApp);
            }
        }
    }
}
