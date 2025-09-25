using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.DataAccess;
using Star.CrossDomainTest.Common.PersonaProviderLogic;

namespace Star.CrossDomainTest.Common
{
    public static class SetupExtensions
    {
        public static IServiceCollection AddSyntheticPersonStorage(this IServiceCollection services)
        {
            return services
                .AddTransient<ISyntheticPersonStorage, SyntheticPersonStorage>()
                .AddTransient<IPersonCentricDatabaseNameProvider, PersonCentricDatabaseNameProvider>();
        }

        public static IServiceCollection AddPersonaProvider(this IServiceCollection services)
        {
            return services
                .AddTransient<IPersonaProvider, PersonaProvider>();
        }
    }
}
