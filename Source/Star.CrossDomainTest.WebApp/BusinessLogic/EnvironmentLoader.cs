using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;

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

        var environment = await environmentBuilder.StartEnvironment(builder =>
        {
            if (builder.ProfileDataDb is not null)
            {
                return new ProfileDataBuilder(builder.ProfileDataDb.GetConnectionString(true))
                    .AddWebServiceUser(Constants.LSSClientCertInfo.SubjectName, x => x.WithStarApplication(StarApplication.LSS))
                    .Build();
            }

            return Task.CompletedTask;
        });

        _isLoaded = true;
        _environment = environment;
    }

    private static IContainerEnvironmentBuilder CreateFullEnvironmentBuilder()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithMockServerDfdg(scriptSubFolder: "Simple1")
            .WithMockServerJobnet(scriptSubFolder: "Simple1")
            .WithMockServerLegacy(scriptSubFolder: "Simple1")
            .WithJobSearch()
            .WithBorgerkommunikation()
            .WithEksternKommunikation()
            .WithKontaktforloeb()
            .WithEksterneData()
            .WithVisiteringOgStatus()
            .WithYdelsesudstilling()
            .WithVirksomhedsindsats()
            .WithBorgerindsats()
            .WithLss();
    }

    public static IContainerEnvironment GetEnvironment()
    {
        return _environment ?? throw new Exception("TODO");
    }
}