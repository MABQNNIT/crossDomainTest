namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record RedisEnvironment(string ImageVersion, IContainer? Redis);