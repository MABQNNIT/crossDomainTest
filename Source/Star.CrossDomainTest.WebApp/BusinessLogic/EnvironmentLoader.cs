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

            var profileDataBuilder = new ProfileDataBuilder(Constants.GetConnectionString(true, environment.ProfileDataDbContainer));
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
                .WithLss()
                .Build();

            //return ContainerEnvironmentBuilderFactory.Create()
            //    .WithProfileData()
            //    .WithStagingDwh()
            //    .WithRabbitMq()
            //    .WithJobSearchDb()
            //    .WithJobSearchWebApi()
            //    .WithJobSearchEventReceiver()
            //    .WithMockServerDfdg("Simple1")
            //    .WithLss()
            //    .Build();
        }

        public static IContainerEnvironmentBuilder GetEnvironment()
        {
            return _environment ?? throw new Exception("TODO");
        }
    }
}
