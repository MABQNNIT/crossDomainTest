using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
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

            await environment.StartAsync();

            var profileDataBuilder = new ProfileDataBuilder(environment.ProfileDataDbContainer!.GetConnectionString(true));
            //await profileDataBuilder.Build(Constants.ModerniseringFunktionscertifikatFid);
            await profileDataBuilder.Build(Constants.LSSCertSubjectName);

            _isLoaded = true;
            _environment = environment;
        }

        private static IContainerEnvironmentBuilder CreateFullEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create(true)
                .WithRabbitMq()
                .WithProfileData()
                .WithStagingDwh()
                .WithMockServerDfdg("Simple1")
                .WithMockServerJobnet("Simple1")
                .WithMockServerLegacy("Simple1")
                .WithJobSearchDb()
                .WithJobSearchWebApi()
                .WithBorgerkommunikationDb()
                .WithBorgerkommunikationWebApi()
                .WithLss()
                .Build();
        }

        public static IContainerEnvironmentBuilder GetEnvironment()
        {
            return _environment ?? throw new Exception("TODO");
        }
    }
}
