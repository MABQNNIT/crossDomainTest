using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public static class EnvironmentLoader
    {
        private static bool isLoaded = false;

        public static async Task Load()
        {
            if (isLoaded)
            {
                return;
            }

            var environment = new ContainerEnvironmentBuilder()
               .WithInit()
               .WithProfileData()
               .WithStagingDwh()
               .WithRabbitMq()
               .WithJobSearchDb()
               .WithJobSearchWebApi()
               .WithJobSearchEventReceiver()
               .Build();

            await environment.StartAll();

            new ProfileDataBuilder(Constants.GetProfileDataConnectionString(true)).Build(Constants.ModerniseringFunktionscertifikatFid);

            isLoaded = true;
        }
    }
}
