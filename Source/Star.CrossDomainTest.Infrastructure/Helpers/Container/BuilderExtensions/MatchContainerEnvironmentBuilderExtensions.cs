namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;

public static class MatchContainerEnvironmentBuilderExtensions
{
    public static IContainerEnvironmentBuilder WithMatch(this IContainerEnvironmentBuilder builder)
    {
        return builder;
    }
}