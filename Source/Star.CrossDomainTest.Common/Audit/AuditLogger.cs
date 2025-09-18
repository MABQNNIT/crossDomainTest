using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Star.CrossDomainTest.Common.Audit;

internal class AuditLogger : IAuditLogger
{
    private readonly ILogger _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditLogger(ILogger<AuditLogger> logger, IHttpContextAccessor httpContextAccessor)
    {
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
    }

    public void Audit<T>(IAuditAction action, IEnumerable<AuditMessage<T>> messages)
    {
        //var traceId = System.Diagnostics.Activity.Current?.TraceId.ToString();
        foreach (var m in messages)
        {
            _logger.LogInformation("{AuditAction}, {CivilRegistrationIdentifier}, {User}, {@Details}", action.ActionName, m.CivilRegistrationIdentifier, _httpContextAccessor?.HttpContext?.User?.Identity?.Name, m.Details);
        }
    }

    public void Audit<T>(IAuditAction action, AuditMessage<T> message)
    {
        Audit(action, [message]);
    }
}