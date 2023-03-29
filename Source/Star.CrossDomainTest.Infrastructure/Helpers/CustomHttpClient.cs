using System;
using System.Net.Http;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    internal class CustomHttpClient : HttpClient
    {
        private readonly CustomHandler _handler;

        public CustomHttpClient(CustomHandler handler) : base(handler)
        {
            _handler = handler;
        }

        public Guid? GetCorrelationId() => _handler.CorrelationId;
    }
}