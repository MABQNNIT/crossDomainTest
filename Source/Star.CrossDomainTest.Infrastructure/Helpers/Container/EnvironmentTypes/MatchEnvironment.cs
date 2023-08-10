namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record MatchEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database);
}