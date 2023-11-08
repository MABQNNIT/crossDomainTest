using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;
using Star.Foundation.Framework.Extensions;
using System.Reflection;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public static class EnvironmentExtensions
    {
        public static IEnumerable<WebApiEndpoint> GetWebApiEndpoints(this IContainerEnvironment environment)
        {
            foreach (PropertyInfo property in environment.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                object? value = property.GetValue(environment);

                if (value == null)
                {
                    continue;
                }

                if (value is WebApiContainer webApiContainer)
                {
                    yield return new WebApiEndpoint(webApiContainer.Image.Name, $"https://star.localhost:{webApiContainer.GetMappedPublicPort(443)}");
                }

                foreach (var subProperty in value.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    if (subProperty.PropertyType.DescendsFrom<WebApiContainer>())
                    {
                        WebApiContainer? webApiContainer2 = subProperty.GetValue(value) as WebApiContainer;
                        if (webApiContainer2 is not null)
                        {
                            yield return new WebApiEndpoint(webApiContainer2.Image.Name, $"https://star.localhost:{webApiContainer2.GetMappedPublicPort(443)}");
                        }
                    }
                }
            }
        }
    }
}
