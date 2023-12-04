namespace Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

internal interface IClientCertificate
{
    byte[] RawData { get; }
    string PasswordClearText { get; }
}