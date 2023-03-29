using System;
using System.Collections.Generic;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    internal class CorrelationIdCollector : ICorrelationIdCollector
    {
        private readonly HashSet<Guid> _correlationIds = new();

        public void AddCorrelationId(Guid correlationId)
        {
            if (!_correlationIds.Contains(correlationId))
            {
                _correlationIds.Add(correlationId);
            }
        }

        public IEnumerable<Guid> GetCollectedCorrelationIds() => _correlationIds;
    }
}
