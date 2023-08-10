using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Logging;
using Star.Foundation.Framework.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class EventWaiter
{
    public EventWaiter(ICorrelationIdCollector correlationIdCollector, ILogger<EventWaiter> logger)
    {
        _correlationIdCollector = correlationIdCollector;
        _logger = logger;
    }

    private readonly Regex _eventFinishPattern = new(@"Finish consuming (\S+)@(\S+) from (\S+)", RegexOptions.Compiled);
    private readonly Regex _eventFailedPattern = new(@"Could not consume (\S+)@(\S+) from (\S+)", RegexOptions.Compiled);
    private readonly ICorrelationIdCollector _correlationIdCollector;
    private readonly ILogger<EventWaiter> _logger;

    private readonly Dictionary<StarApplication, int> CurrentLineNumbers = new();

    public async Task WaitForConsumedEvent(IContainer container, StarApplication publisherApplication, int timeoutInMilliseconds)
    {
        DateTime expiryTime = DateTime.Now.AddMilliseconds(timeoutInMilliseconds);

        while (true)
        {
            if (DateTime.Now > expiryTime)
            {
                string message = $"{container.Name} did not receive an event within the specified timeout of '{timeoutInMilliseconds}' milliseconds";
                //throw new TimeoutException(message);
            }

            await Task.Delay(100);
            var (stdout, _) = await container.GetLogsAsync(timestampsEnabled: false).ConfigureAwait(false);

            string[] lines = stdout.GetLines();
            int currentLineNumber = CurrentLineNumbers.GetValueOrDefault(publisherApplication);

            _logger.LogInformation("Searching for match in {container} from {publisher}. {contentlength}", container.Name, publisherApplication.ToString(), stdout.Length);

            while (currentLineNumber < lines.Length)
            {
                string line = lines[currentLineNumber];
                if (IsMessageConsumedSuccessfully(line, publisherApplication))
                {
                    CurrentLineNumbers[publisherApplication] = currentLineNumber + 1;
                    return;
                }

                if (IsMessageFailed(line, publisherApplication))
                {
                    CurrentLineNumbers[publisherApplication] = currentLineNumber + 1;
                    throw new EventFailedException(publisherApplication, line);
                }

                currentLineNumber++;
            }

            CurrentLineNumbers[publisherApplication] = currentLineNumber;
        }
    }

    private bool IsMessageConsumedSuccessfully(string line, StarApplication publisherApplication)
    {
        return IsMessageMatched(_eventFinishPattern, line, publisherApplication);
    }

    private bool IsMessageFailed(string line, StarApplication publisherApplication)
    {
        return IsMessageMatched(_eventFailedPattern, line, publisherApplication);
    }

    private bool IsMessageMatched(Regex regex, string line, StarApplication publisherApplication)
    {
        System.Text.RegularExpressions.Match match = regex.Match(line);

        if (match.Groups[3].Value.TrimEnd(':') == publisherApplication.ToString())
        {
            Guid correlationId = Guid.Parse(match.Groups[2].Value);

            if (_correlationIdCollector.GetCollectedCorrelationIds().Contains(correlationId))
            {
                return true;
            }
        }

        return false;
    }
}