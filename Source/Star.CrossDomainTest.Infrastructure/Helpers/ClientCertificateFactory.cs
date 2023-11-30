using Star.Foundation.Framework.CodeListEnums;
using System.Security;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal static class ClientCertificateFactory
{
    internal static IClientCertificate Create(OrganisationTypeCodeList type)
    {
        return type switch
        {
            OrganisationTypeCodeList.STAR => StarClientCertificate.Instance,
            OrganisationTypeCodeList.AKasse => AKasseClientCertificate.Instance,
            OrganisationTypeCodeList.JobCenter => JobCenterClientCertificate.Instance,
            _ => throw new NotSupportedException($"The organisation type '{type}' does not have a matching certificate")
        };
    }

    private static SecureString ConvertToSecureString(string password)
    {
        SecureString securePassword = new();

        foreach (char c in password)
        {
            securePassword.AppendChar(c);
        }
        securePassword.MakeReadOnly();
        return securePassword;
    }

    private class JobCenterClientCertificate : IClientCertificate
    {
        public static readonly JobCenterClientCertificate Instance = new();

        public byte[] RawData { get; } = GetJobCenterCertificate();
        public string PasswordClearText => Constants.JobCenterClientCert.Password;
    }

    private class AKasseClientCertificate : IClientCertificate
    {
        public static readonly AKasseClientCertificate Instance = new();

        public byte[] RawData { get; } = GetAKasseCertificate();
        public string PasswordClearText => Constants.UnemploymentFundClientCert.Password;
    }

    private class StarClientCertificate : IClientCertificate
    {
        public static readonly StarClientCertificate Instance = new();

        public byte[] RawData { get; } = GetStarCertificate();
        public string PasswordClearText => Constants.StarClientCert.Password;
    }
}