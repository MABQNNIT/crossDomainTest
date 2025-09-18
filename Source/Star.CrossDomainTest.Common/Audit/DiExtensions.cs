using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Common.Audit
{
    public static class DiExtensions
    {
        public static IServiceCollection AddAudit(this IServiceCollection services)
        {
            services.AddScoped<IAuditLogger, AuditLogger>();
            return services;
        }
    }
}