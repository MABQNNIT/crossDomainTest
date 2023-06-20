using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

namespace Star.CrossDomainTest.Infrastructure;

public class Constants
{
    public const int WireMockDefaultHttpPort = 8080;
    public const int WireMockDefaultHttpsPort = 8443;

    public const string
        LSSClientCertPassword = "BxP3n!7D",
        LSSCertSubjectName = "CVR:29973334-FID:9100000000506",
        ModerniseringFunktionscertifikatFid = "CVR:14814833-FID:9200000001043",
        CertificatePassword = "xuuqxk9791GUWC"; //password in source code is by exception accepted as the pw is only used for this cert.

    public static string GetConnectionString(bool isLocalhost, MsSqlContainer dBContainer)
    {
        string server = isLocalhost ? $".,{dBContainer.ExternalPort}" : $"{dBContainer.ContainerName},1433";
        return $@"Server={server};Database={dBContainer.DatabaseName}; User Id={MsSqlBuilder.DefaultUsername}; Password={MsSqlBuilder.DefaultPassword};Trusted_Connection=False;Pooling=true;TrustServerCertificate=true";
    }
    public static string GetIDSConnectonString(bool isLocalhost, MsSqlContainer dBContainer)
    {
        string server = isLocalhost ? $".,{dBContainer.ExternalPort}" : $"{dBContainer.ContainerName},1433";
        return $@"Server={server};Database={dBContainer.DatabaseName}; User Id={MsSqlBuilder.DefaultUsername}; Password=yourStrong(!)Password;Trusted_Connection=False;Pooling=true;TrustServerCertificate=true";
    }
    public static string GetAuthAccessConnectionString(bool isLocalhost, MsSqlContainer dbContainer)
    {
        string server = isLocalhost ? $".,{dbContainer.ExternalPort}" : $"{dbContainer.ContainerName},1433";
        return $@"Server={server};Database={dbContainer.DatabaseName}; User Id={MsSqlBuilder.DefaultUsername}; Password=Your_password123;Trusted_Connection=False;Pooling=true;TrustServerCertificate=true";
    }
}