using Star.Foundation.Framework.Configuration;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class ContainerEnvironmentCustomizations
{
    public static WebApiBuilderBase FormatConsoleLoggingAsJson(WebApiBuilderBase builder)
    {
        return builder.WithEnvironment($"FeatureManagement__{FeatureFlags.EnableJsonConsoleFormat}", "true");
    }
}
