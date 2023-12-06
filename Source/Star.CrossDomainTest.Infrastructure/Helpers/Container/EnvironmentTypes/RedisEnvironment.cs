namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record RedisEnvironment(string ImageVersion, WebApiContainer? Redis)
{
    public string BaseName() => new("redis");

}