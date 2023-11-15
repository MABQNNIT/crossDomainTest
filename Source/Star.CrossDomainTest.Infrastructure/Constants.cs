namespace Star.CrossDomainTest.Infrastructure;

public class Constants
{
    public const int WireMockDefaultHttpPort = 8080;
    public const int WireMockDefaultHttpsPort = 8443;

    //NOTE: Below password in source code is considered OK as certificates are completely useless outside tværgående test harness
    public const string 
        LocalPfxPath = "/https/local.pfx",
        LocalPfxPassword = "1234",
        StarCertPassword = "kwjitf8880VHSE",
        AKasseCertPassword = "utncpt3251HARX",
        JobCenterCertPassword = "rrursz4637DVRP";


    //password in source code is by exception accepted as the pw is only used for this cert.
    public static readonly CertificateInfo
        LSSClientCertInfo = new("CVR:29973334-FID:9100000000506", "BxP3n!7D");
}

public record CertificateInfo(string SubjectName, string Password);