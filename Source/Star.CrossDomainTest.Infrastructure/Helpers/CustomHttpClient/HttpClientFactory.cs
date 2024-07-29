using Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

namespace Star.CrossDomainTest.Infrastructure.Helpers.CustomHttpClient;

internal static class HttpClientFactory
{
    public static CustomHttpClient Create(string baseUrl, IClientCertificate clientCertificate)
    {
        var cert = new X509Certificate2(clientCertificate.RawData, clientCertificate.PasswordClearText);

        ValidateCertificateIsValid(cert);

        ServicePointManager.Expect100Continue = true;

        var httpClientHandler = new HttpClientHandler
        {
            ClientCertificateOptions = ClientCertificateOption.Manual,
            SslProtocols = SslProtocols.Tls13,
            PreAuthenticate = true,
            ServerCertificateCustomValidationCallback = (_, _, _, _) => true
        };

        httpClientHandler.ClientCertificates.Add(cert);

        return new CustomHttpClient(new CustomHandler(new LoggingHandler(httpClientHandler)))
        {
            BaseAddress = new Uri(baseUrl)
        };
    }

    private static void ValidateCertificateIsValid(X509Certificate2 clientCertificate)
    {
        if (DateTime.Now > clientCertificate.NotAfter)
        {
            throw new CertificateExpiredException($"Client certificate {clientCertificate.Subject} expired on {clientCertificate.NotAfter}. Reach out to SF to create new ones");
        }
    }

    private class LoggingHandler : DelegatingHandler
    {
        public LoggingHandler(HttpMessageHandler innerHandler)
            : base(innerHandler)
        {
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await LogRequest(request);
            var response = await base.SendAsync(request, cancellationToken);
            
            await LogResponse(response);
            return response;
        }

        private async Task LogRequest(HttpRequestMessage request)
        {
            Console.WriteLine($"Request: {request.Method} {request.RequestUri}");
            LogHeaders(request.Headers, request.Content?.Headers);

            if (request.Content != null)
            {
                var requestBody = await request.Content.ReadAsStringAsync();
                Console.WriteLine($"Request Body: {requestBody}");
            }
        }

        private async Task LogResponse(HttpResponseMessage response)
        {
            Console.WriteLine($"Response: {response.StatusCode}");
            LogHeaders(response.Headers, response.Content?.Headers);

            var responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Response Body: {responseBody}");
        }

        private void LogHeaders(HttpHeaders headers, HttpHeaders contentHeaders)
        {
            foreach (var header in headers.Concat(contentHeaders ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>()))
            {
                Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value)}");
            }
        }
    }
}