using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

namespace Star.CrossDomainTest.Infrastructure;

public class Constants
{
    public const string
        ModerniseringFunktionscertifikatFid = "CVR:14814833-FID:9200000001043",
        CertificatePassword = "xuuqxk9791GUWC"; //password in source code is by exception accepted as the pw is only used for this cert.

    public static string GetConnectionString(bool isLocalhost, IDBContainer dBContainer)
    {
        string server = isLocalhost ? $".,{dBContainer.GetMappedPublicPort(1433)}" : $"{dBContainer.Name},1433";
        return $@"Server={server};Database={dBContainer.DatabaseName}; User Id=sa; Password=Tes!!t1_23;Trusted_Connection=False;Pooling=true;TrustServerCertificate=true";
    }
}