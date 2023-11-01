using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.WebApp.BusinessLogic;

public static class EnvironmentLoader
{
    private static bool _isLoaded = false;

    private static IContainerEnvironmentBuilder? _environment = null;

    public static async Task Load()
    {
        if (_isLoaded)
        {
            return;
        }

        IContainerEnvironmentBuilder environment = CreateFullEnvironment();

        await environment.StartAsync(async builder =>
        {
            if (builder.ProfileDataDb is not null)
            {
                await new ProfileDataBuilder(builder.ProfileDataDb.GetConnectionString(true))
                    .AddWebServiceUser(Constants.LSSClientCertInfo.SubjectName, x => x.WithStarApplication(StarApplication.LSS))
                    .Build();
            }
        });


        _isLoaded = true;
        _environment = environment;
    }

    private static IContainerEnvironmentBuilder CreateFullEnvironment()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithRabbitMq()
            .WithProfileData()
            .WithStagingDwh()
            .WithMockServerDfdg(scriptSubFolder: "Simple1")
            .WithMockServerJobnet(scriptSubFolder: "Simple1")
            .WithMockServerLegacy(scriptSubFolder: "Simple1")
            .WithJobSearchDb().WithJobSearchWebApi()
            .WithBorgerkommunikationDb().WithBorgerkommunikationWebApi()
            .WithEksternkommunikationDb().WithEksternkommunikationWebApi()
            .WithKontaktforloebDb().WithKontaktforloebWebApi()
            .WithBorgerindsatsDb().WithBorgerindsatsWebApi()
            .WithVirksomhedsIndsatsDb().WithVirksomhedsIndsatsWebApi()
            .WithVisiteringOgStatusDb().WithVisiteringOgStatusWebApi()
            .WithYdelsesudstillingDb().WithYdelsesudstillingWebApi()
            .WithLss()
            .Build();
    }

    public static IContainerEnvironmentBuilder GetEnvironment()
    {
        return _environment ?? throw new Exception("TODO");
    }
}