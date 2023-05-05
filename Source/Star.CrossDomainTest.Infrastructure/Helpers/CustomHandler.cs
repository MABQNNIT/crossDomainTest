using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    internal class CustomHandler : DelegatingHandler
    {
        public Guid? CorrelationId { get; private set; }

        public CustomHandler(HttpMessageHandler inner) : base(inner)
        {
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            HttpResponseMessage? response = await base.SendAsync(request, cancellationToken);

            //TODO: Skal fjernes, når serialisering til ErrorDetails fungerer
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                string content = await response.Content.ReadAsStringAsync(cancellationToken);
                string? reqString = request.RequestUri?.ToString();
                throw new Exception(reqString + ":" + content);
            }

            if (response.Headers.TryGetValues("X-CorrelationId", out IEnumerable<string>? values))
            {
                string? correlationIdString = values?.FirstOrDefault();
                if (Guid.TryParse(correlationIdString, out Guid correlationId))
                {
                    CorrelationId = correlationId;
                }
            }

            return response;
        }
    }
}