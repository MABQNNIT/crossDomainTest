namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class ContainerEnvironmentBuilderExtensions
{
    public static MsSqlContainer GetSqlServer(this IContainerEnvironment environment)
    {
        //all cross domain tests will run on an sql server. Therefore no need to make return type nullable for now.
        return environment.Containers.OfType<MsSqlContainer>().Single();
    }
}