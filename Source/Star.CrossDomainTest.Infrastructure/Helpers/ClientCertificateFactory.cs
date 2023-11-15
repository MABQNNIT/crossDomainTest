using System.Security;
using Star.Foundation.Framework.CodeListEnums;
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
        private const string Password = Constants.JobCenterCertPassword;

        private JobCenterClientCertificate()
        {
        }

        public byte[] RawData { get; } = GetJobCenterCertificate();
        public string PasswordClearText => Password;
        public SecureString PasswordSecure { get; } = ConvertToSecureString(Password);
    }

    private class AKasseClientCertificate : IClientCertificate
    {
        public static readonly AKasseClientCertificate Instance = new();
        private const string Password = Constants.AKasseCertPassword;

        private AKasseClientCertificate()
        {
        }

        public byte[] RawData { get; } = GetAKasseCertificate();
        public string PasswordClearText => Password;
        public SecureString PasswordSecure { get; } = ConvertToSecureString(Password);
    }

    private class StarClientCertificate : IClientCertificate
    {
        public static readonly StarClientCertificate Instance = new();
        private const string Password = Constants.StarCertPassword;

        private StarClientCertificate()
        {
        }

        public byte[] RawData { get; } = GetStarCertificate();
        public string PasswordClearText => Password;
        public SecureString PasswordSecure { get; } = ConvertToSecureString(Password);
    }
}