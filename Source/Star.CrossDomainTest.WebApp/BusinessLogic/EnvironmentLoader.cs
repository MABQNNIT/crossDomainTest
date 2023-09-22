using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;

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
            var profileDataBuilder = new ProfileDataBuilder(builder.ProfileDataDb!.GetConnectionString(true));
            await profileDataBuilder.Build(Constants.LSSClientCertInfo.SubjectName);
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
            .WithMockServerDfdg("Simple1")
            .WithMockServerJobnet("Simple1")
            .WithMockServerLegacy("Simple1")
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