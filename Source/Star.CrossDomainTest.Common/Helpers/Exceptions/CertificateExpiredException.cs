namespace Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;

public class CertificateExpiredException : Exception
{
    public CertificateExpiredException(string? message) : base(message)
    {
    }
}