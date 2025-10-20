using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Common.Teleporter.Import
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddTeleporterImporter(this IServiceCollection services)
        {
            return services
                .AddTransient<ITeleporterEngine, TeleporterEngine>()
                .AddTransient<IScriptExecutor, ScriptExecutor>();
        }
    }
}
