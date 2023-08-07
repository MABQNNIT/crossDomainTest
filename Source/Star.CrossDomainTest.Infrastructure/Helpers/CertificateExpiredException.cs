using System;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class CertificateExpiredException : Exception
{
    public CertificateExpiredException(string? message) : base(message)
    {
    }
}