using System.Security.Cryptography.X509Certificates;

namespace Star.CrossDomainTest.Common.Helpers.Interfaces;

public interface IClientCertificate
{
    X509Certificate2 GetCertificate2();
}