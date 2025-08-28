using Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers.CustomHttpClient;

internal class CustomHandler : DelegatingHandler, ICustomHandler
{
    public CustomHandler(HttpMessageHandler inner) : base(inner)
    {
    }

    public Guid? CorrelationId { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.OK)
        {
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var endpoint = request.RequestUri!.ToString();

            try
            {
                //TODO: sometimes the content is empty (eg. on not authorized. Should that be handled? 
                var errorDetails = JsonSerializer.Deserialize<ErrorDetails>(content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

                if (Guid.TryParse(errorDetails.CorrelationId, out var correlationId))
                {
                    CorrelationId = correlationId;
                }

                throw new ServiceCallFailedException(
                    endpoint,
                    errorDetails.ErrorCode,
                    errorDetails.ErrorMessage,
                    errorDetails.Details);
            }
            catch (Exception ex)
            {
                await Console.Out.WriteLineAsync(ex.ToString());
                throw;
            }
        }

        if (response.Headers.TryGetValues(CommonHttpHeaders.CorrelationIdHeader, out var values))
        {
            var correlationIdString = values.FirstOrDefault();

            if (Guid.TryParse(correlationIdString, out var correlationId))
            {
                CorrelationId = correlationId;
            }
        }

        return response;
    }

    private class ErrorDetails
    {
        public ErrorDetails(int errorCode, string errorMessage, string details, string? correlationId)
        {
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
            Details = details;
            CorrelationId = correlationId;
        }

        public int ErrorCode { get; }
        public string ErrorMessage { get; }
        public string Details { get; }
        public string? CorrelationId { get; }
    }
}