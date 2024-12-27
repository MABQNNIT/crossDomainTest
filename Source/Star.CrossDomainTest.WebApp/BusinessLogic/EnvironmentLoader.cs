using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.WebApp.BusinessLogic;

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

        IContainerEnvironmentBuilder environmentBuilder = CreateFullEnvironmentBuilder();

        var environment = await environmentBuilder.StartEnvironment(builder => Task.CompletedTask);

        _isLoaded = true;
        _environment = environment;
    }

    private static IContainerEnvironmentBuilder CreateFullEnvironmentBuilder()
    {
        throw new NotImplementedException();
        //return ContainerEnvironmentBuilderFactory.Create()
        //    .WithMockServerDfdg(scriptSubFolder: "Simple1")
        //    .WithMockServerJobnet(scriptSubFolder: "Simple1")
        //    .WithMockServerLegacy(scriptSubFolder: "Simple1")
        //    .WithJobSearch()
        //    .WithBorgerkommunikation()
        //    .WithEksternKommunikation()
        //    .WithKontaktforloeb()
        //    .WithEksterneData()
        //    .WithVisiteringOgStatus()
        //    .WithYdelsesudstilling()
        //    .WithVirksomhedsindsats()
        //    .WithBorgerindsats()
        //    .WithLss();
    }

    public static IContainerEnvironment GetEnvironment()
    {
        return _environment ?? throw new Exception("TODO");
    }
}