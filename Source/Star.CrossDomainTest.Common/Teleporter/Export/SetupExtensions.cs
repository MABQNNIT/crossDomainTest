using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    public static class SetupExtensions
    {
        public static IServiceCollection AddTeleporterExport(this IServiceCollection services)
        {
            return services
                .AddTransient<RelationFetcher>()
                .AddTransient<IConnectionStringProvider, ConnectionStringProvider>()
                .AddTransient<HierarchyResolver>()
                .AddTransient<ScriptAssembler>()
                .AddTransient<HierarchyVisualizer>()
                .AddTransient<HierarchyOptimizer>()
                .AddTransient<ScriptExecutor>()
                .AddTransient<TemporalTableFetcher>()
                .AddTransient<IExporter, Exporter>()
                .AddTransient<IDeleter, Deleter>();
        }
    }
}
