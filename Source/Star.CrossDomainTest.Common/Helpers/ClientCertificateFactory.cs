using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public static class ClientCertificateFactory
{
    public static IClientCertificate Create(OrganisationTypeCodeList type, IServiceProvider serviceProvider)
    {
        return type switch
        {
            OrganisationTypeCodeList.STAR => new StarClientCertificate(serviceProvider.GetRequiredKeyedService<ICertificateLoader>(StarClientCertificate.CertificateKey)),
            OrganisationTypeCodeList.AKasse => new AKasseClientCertificate(serviceProvider.GetRequiredKeyedService<ICertificateLoader>(AKasseClientCertificate.CertificateKey)),
            OrganisationTypeCodeList.JobCenter => new JobCenterClientCertificate(serviceProvider.GetRequiredKeyedService<ICertificateLoader>(JobCenterClientCertificate.CertificateKey)),
            _ => throw new NotSupportedException($"The organisation type '{type}' does not have a matching certificate")
        };
    }

    public class JobCenterClientCertificate : IClientCertificate
    {
        private readonly ICertificateLoader _certificateLoader;
        public const string CertificateKey = "JobCenterCert";
        public JobCenterClientCertificate([FromKeyedServices(CertificateKey)] ICertificateLoader certificateLoader)
        {
            _certificateLoader = certificateLoader;
        }

        public X509Certificate2 GetCertificate2() => _certificateLoader.GetCertificate();
    }

    public class AKasseClientCertificate : IClientCertificate
    {
        private readonly ICertificateLoader _certificateLoader;
        public const string CertificateKey = "AKasseCert";
        public AKasseClientCertificate([FromKeyedServices(CertificateKey)] ICertificateLoader certificateLoader)
        {
            _certificateLoader = certificateLoader;
        }

        public X509Certificate2 GetCertificate2() => _certificateLoader.GetCertificate();
    }

    public class StarClientCertificate : IClientCertificate
    {
        private readonly ICertificateLoader _certificateLoader;
        public const string CertificateKey = "StarCert";
        public StarClientCertificate([FromKeyedServices(CertificateKey)] ICertificateLoader certificateLoader)
        {
            _certificateLoader = certificateLoader;
        }

        public X509Certificate2 GetCertificate2() => _certificateLoader.GetCertificate();
    }
}