namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal interface IClientCertificate
{
    byte[] RawData { get; }
    string PasswordClearText { get; }
}