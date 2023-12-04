using Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using System.Net;
using System.Net.Http;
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
            SslProtocols = SslProtocols.Tls12,
            PreAuthenticate = true,
            ServerCertificateCustomValidationCallback = (_, _, _, _) => true
        };

        httpClientHandler.ClientCertificates.Add(cert);

        return new CustomHttpClient(new CustomHandler(httpClientHandler))
        {
            BaseAddress = new Uri(baseUrl)
        };
    }

    private static void ValidateCertificateIsValid(X509Certificate2 clientCertificate)
    {
        if (DateTime.Now > clientCertificate.NotAfter)
        {
            throw new CertificateExpiredException(
                $"Client certificate {clientCertificate.Subject} expired on {clientCertificate.NotAfter}");
        }
    }
}