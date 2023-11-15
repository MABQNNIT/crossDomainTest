namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record ApiGatewayEnvironment(string ImageVersion, WebApiContainer? WebApi) : IWebApi;