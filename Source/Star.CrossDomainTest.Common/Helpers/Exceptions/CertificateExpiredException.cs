namespace Star.CrossDomainTest.Common.Helpers.Exceptions;

public class CertificateExpiredException : Exception
{
    public CertificateExpiredException(string? message) : base(message)
    {
    }
}