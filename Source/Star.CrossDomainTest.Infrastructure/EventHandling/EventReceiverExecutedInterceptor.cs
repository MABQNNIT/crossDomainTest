using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.CrossDomainTestFramework.EventHandling;
using Star.Foundation.Framework.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.EventHandling
{
    internal class EventReceiverExecutedInterceptor
    {
        private readonly ICorrelationIdCollector _correlationIdCollector;
        private readonly TestExecutor _executor;

        public EventReceiverExecutedInterceptor(ICorrelationIdCollector correlationIdCollector, TestExecutor executor)
        {
            _correlationIdCollector = correlationIdCollector;
            _executor = executor;
        }

        public async void HandleEventHandlerExecuted(object? sender, EventHandlerExecutedEventArgs args)
        {
            var map = new Dictionary<StarApplication, Func<StarApplication, Task>>()
            {
                { StarApplication.JobSearch, _executor.InJobSearch().InvokeEventHandler },
                { StarApplication.Taxonomy, _executor.InTaxonomy().InvokeEventHandler },
                { StarApplication.EksterneData, _executor.InEksterneData().InvokeEventHandler }
            };

            // Vi venter 100 ms, så CorrelationId kan nå at udlæses
            await Task.Delay(100);
            if (_correlationIdCollector.GetCollectedCorrelationIds().Contains(args.CorrelationId))
            {
                if (map.ContainsKey(args.Subscriber))
                {
                    Func<StarApplication, Task> func = map[args.Subscriber];
                    await func.Invoke(args.Publisher);
                }
            }
        }
    }
}
