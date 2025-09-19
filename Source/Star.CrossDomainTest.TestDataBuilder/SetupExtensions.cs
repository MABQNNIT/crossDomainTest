using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.TestDataBuilder.BuilderInvocation;
using Star.CrossDomainTest.TestDataBuilder.BuilderMethodExtraction;
using Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic;
using Star.Foundation.Framework.CancellationTokenHandling;

namespace Star.CrossDomainTest.TestDataBuilder
{
    public static class SetupExtensions
    {
        public static IServiceCollection AddTestDataBuilder(this IServiceCollection services)
        {
            return services
                .AddScoped<ICancellationTokenManager, CancellationTokenManager>()
                .AddTransient<IBuilderMethodExtractor, BuilderMethodExtractor>()
                .AddTransient<IBuilderInvoker, BuilderInvoker>()
                .AddTransient<IPersonaProvider, PersonaProvider>();
        }
    }

    internal class CancellationTokenManager : ICancellationTokenManager
    {
        private CancellationToken _cancellationToken = CancellationToken.None;

        public CancellationToken GetCancellationToken() => _cancellationToken;

        public void SetCancellationToken(CancellationToken cancellationToken)
        {
            _cancellationToken = cancellationToken;
        }
    }
}
