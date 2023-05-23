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

            IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory
                .Create()
                .WithProfileData()
                .WithStagingDwh()
                .WithRabbitMq()
                .WithJobSearchDb()
                .WithJobSearchWebApi()
                .WithJobSearchEventReceiver()
                .Build();

            await environment.StartAsync();

            var profileDataBuilder = new ProfileDataBuilder(Constants.GetConnectionString(true, environment.ProfileDataDbContainer));
            await profileDataBuilder.Build(Constants.ModerniseringFunktionscertifikatFid);

            _isLoaded = true;
            _environment = environment;
        }

        public static IContainerEnvironmentBuilder GetEnvironment()
        {
            return _environment ?? throw new Exception("TODO");
        }
    }
}
