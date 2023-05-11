using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public static class EnvironmentLoader
    {
        private static bool isLoaded = false;

        private static ContainerEnvironmentBuilder? _environment = null;

        public static async Task Load()
        {
            if (isLoaded)
            {
                return;
            }

            ContainerEnvironmentBuilder environment = ContainerEnvironmentBuilder.CreateFullEnvironment();

            await environment.StartAsync();

            var profileDataBuilder = new ProfileDataBuilder(Constants.GetConnectionString(true, environment.ProfileDataDbContainer));
            await profileDataBuilder.Build(Constants.ModerniseringFunktionscertifikatFid);

            isLoaded = true;
            _environment = environment;
        }

        public static ContainerEnvironmentBuilder GetEnvironment()
        {
            return _environment ?? throw new Exception("TODO");
        }
    }
}
