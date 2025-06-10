using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.WebApp2.BusinessLogic;

public static class EnvironmentLoader
{
    private static bool _isLoaded = false;

    private static IContainerEnvironment? _environment = null;

    public static async Task Load()
    {
        if (_isLoaded)
        {
            return;
        }

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create(); ;

        var environment = await environmentBuilder.StartEnvironment(builder => Task.CompletedTask);

        _isLoaded = true;
        _environment = environment;
    }

    public static IContainerEnvironment GetEnvironment()
    {
        return _environment ?? throw new Exception("TODO");
    }
}