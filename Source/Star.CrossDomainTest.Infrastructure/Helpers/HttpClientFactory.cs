using System;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal static class HttpClientFactory
{
    public static CustomHttpClient Create(string baseUrl)
    {
        var clientCertificate = new X509Certificate2(GetClientCertificate(), Constants.ModerniseringFunktionscertifikatCertInfo.SubjectName);

        ValidateCertificateIsValid(clientCertificate);

        ServicePointManager.Expect100Continue = true;

        HttpClientHandler httpClientHandler = new HttpClientHandler
        {
            ClientCertificateOptions = ClientCertificateOption.Manual,
            SslProtocols = SslProtocols.Tls12,
            PreAuthenticate = true,
            ServerCertificateCustomValidationCallback = (_, _, _, _) => true
        };

        httpClientHandler.ClientCertificates.Add(clientCertificate);

        return new CustomHttpClient(new CustomHandler(httpClientHandler))
        {
            BaseAddress = new Uri(baseUrl)
        };
    }

    private static void ValidateCertificateIsValid(X509Certificate2 clientCertificate)
    {
        if (DateTime.Now > clientCertificate.NotAfter)
        {
            throw new CertificateExpiredException($"Client certificate {clientCertificate.Subject} expired on {clientCertificate.NotAfter}");
        }
    }
}