using Star.Foundation.WebApiCore.Helpers;
using System.Net.Http;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class CustomHandler : DelegatingHandler
{
    public Guid? CorrelationId { get; private set; }

    public CustomHandler(HttpMessageHandler inner) : base(inner)
    {
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        HttpResponseMessage? response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode != System.Net.HttpStatusCode.OK)
        {
            string content = await response.Content.ReadAsStringAsync(cancellationToken);
            string endpoint = request.RequestUri!.ToString();

            try
            {
                //TODO: sometimes the content is empty (eg. on not authorized. Should that be handled? 
                ErrorDetails errorDetails = JsonSerializer.Deserialize<ErrorDetails>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
                throw new ServiceCallFailedException(endpoint, errorDetails.ErrorCode, errorDetails.ErrorMessage, errorDetails.Details);
            }
            catch (Exception ex)
            {
                await Console.Out.WriteLineAsync(ex.ToString());
                throw;
            }
        }

        if (response.Headers.TryGetValues(CommonHttpHeaders.CorrelationIdHeader, out IEnumerable<string>? values))
        {
            string? correlationIdString = values?.FirstOrDefault();
            if (Guid.TryParse(correlationIdString, out Guid correlationId))
            {
                CorrelationId = correlationId;
            }
        }

        return response;
    }

    private class ErrorDetails
    {
        public ErrorDetails(int errorCode, string errorMessage, string details)
        {
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
            Details = details;
        }

        public int ErrorCode { get; }
        public string ErrorMessage { get; }
        public string Details { get; }
    }
}

