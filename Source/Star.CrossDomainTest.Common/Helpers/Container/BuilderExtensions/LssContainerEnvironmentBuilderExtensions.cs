namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class LssContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithLss(this IContainerEnvironmentBuilder builder)
        {
            throw new NotSupportedException("LSS is dependent on AMPortalen which is not supported on starlight kit");
        }
    }
}
