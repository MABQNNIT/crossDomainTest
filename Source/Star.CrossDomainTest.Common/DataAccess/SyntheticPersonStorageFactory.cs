using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Common.DataAccess
{
    public class SyntheticPersonStorageFactory
    {
        public static ISyntheticPersonStorage Create(string connectionString)
        {
            IServiceCollection services = new ServiceCollection();
            services.AddTransient<ISyntheticPersonStorage>(x => new SyntheticPersonStorage(connectionString));
            IServiceProvider serviceProvider = services.BuildServiceProvider();
            return serviceProvider.GetRequiredService<ISyntheticPersonStorage>();
        }
    }
}
