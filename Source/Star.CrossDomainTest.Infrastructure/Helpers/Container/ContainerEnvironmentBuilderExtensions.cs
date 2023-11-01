namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class ContainerEnvironmentBuilderExtensions
{
    public static MsSqlContainer GetSqlServer(this IContainerEnvironmentBuilder builder)
    {
        //all cross domain tests will run on an sql server. Therefore no need to make return type nullable for now.
        return builder.Containers.OfType<MsSqlContainer>().Single();
    }
}