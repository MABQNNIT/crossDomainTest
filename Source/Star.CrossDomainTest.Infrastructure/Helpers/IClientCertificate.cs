using System.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal interface IClientCertificate
{
    byte[] RawData { get; }
    SecureString PasswordSecure { get; }
    string PasswordClearText { get; }
}