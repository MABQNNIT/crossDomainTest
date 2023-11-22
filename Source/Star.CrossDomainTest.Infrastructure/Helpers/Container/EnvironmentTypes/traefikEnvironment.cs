namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record TraefikEnvironment(string ImageVersion, WebApiContainer? WebApi) : IWebApi;