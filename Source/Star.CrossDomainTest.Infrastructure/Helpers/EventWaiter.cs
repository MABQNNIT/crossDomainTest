using DotNet.Testcontainers.Containers;
using Star.Foundation.Framework.Security;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class EventWaiter
{
    public EventWaiter(ICorrelationIdCollector correlationIdCollector, ILogger<EventWaiter> logger)
    {
        _correlationIdCollector = correlationIdCollector;
        _logger = logger;
    }

    private readonly Regex _eventFinishPattern = new(@"Finish consuming (\S+)@(\S+) from (\S+)", RegexOptions.Compiled);
    private readonly ICorrelationIdCollector _correlationIdCollector;
    private readonly ILogger<EventWaiter> _logger;

    public async Task WaitForConsumedEvent(IContainer container, StarApplication publisherApplication, int timeoutInMilliseconds)
    {
        DateTime expiryTime = DateTime.Now.AddMilliseconds(timeoutInMilliseconds);

        while (true)
        {
            if (DateTime.Now > expiryTime)
            {
                string message = $"{container.Name} did not receive an event within the specified timeout of '{timeoutInMilliseconds}' milliseconds";
                throw new TimeoutException(message);
            }

            await Task.Delay(100);
            var (stdout, _) = await container.GetLogsAsync(timestampsEnabled: false).ConfigureAwait(false);

            MatchCollection matches = _eventFinishPattern.Matches(stdout);
            _logger.LogInformation("Searching for match in {container} from {publisher}. {contentlength}", container.Name, publisherApplication.ToString(), stdout.Length);

            foreach (System.Text.RegularExpressions.Match match in matches)
            {
                if (match.Groups[3].Value == publisherApplication.ToString())
                {
                    Guid correlationId = Guid.Parse(match.Groups[2].Value);

                    if (_correlationIdCollector.GetCollectedCorrelationIds().Contains(correlationId))
                    {
                        return;
                    }
                }
            }
        }
    }
}
