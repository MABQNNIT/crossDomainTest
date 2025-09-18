using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Audit;

namespace Star.CrossDomainTest.Teleporter.Import
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddTeleporterImporter(this IServiceCollection services)
        {
            return services
                .AddTransient<ITeleporterEngine, TeleporterEngine>()
                .AddTransient<IScriptExecutor, ScriptExecutor>()
                .AddAudit(); ;
        }
    }
}
