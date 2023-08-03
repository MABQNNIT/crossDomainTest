using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record AuthAccessEnvironment(string ImageVersion, WebApiContainer? AuthAccess, DatabaseContext? Database)
{
    public string ToDockerHttpsEndpoint(string name) => new($"https://{name}");
    public string ToDockerHttpsWebServiceUserEndpoint(string name) => new($"https://{name}/WebServiceUser");
    public string BaseName() => new("authaccessengine.star.localhost");
}