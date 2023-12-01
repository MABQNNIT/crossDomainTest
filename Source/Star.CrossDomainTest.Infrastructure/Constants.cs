namespace Star.CrossDomainTest.Infrastructure;

public class Constants
{
    public const int WireMockDefaultHttpPort = 8080;
    public const int WireMockDefaultHttpsPort = 8443;

    //NOTE: Below password in source code is considered OK as certificates are completely useless outside tværgående test harness
    public const string
        LocalPfxPath = "/https/local.pfx",
        LocalPfxPassword = "1234";
    //    StarCertPassword = "kwjitf8880VHSE",
    //    AKasseCertPassword = "utncpt3251HARX",
    //    JobCenterCertPassword = "rrursz4637DVRP";

    public static readonly CertificateInfo StarClientCert = new("UI:DK-O:G:ddbb1cba-ebca-4eea-ac6e-cb5942c1fbeb", "kwjitf8880VHSE");
    public static readonly CertificateInfo JobCenterClientCert = new("UI:DK-O:G:4eae74c5-804f-4db4-8fef-d0cb3b9e65f6", "rrursz4637DVRP");
    public static readonly CertificateInfo UnemploymentFundClientCert = new("UI:DK-O:G:b77b3a39-32b1-46b7-a53b-df86da402779", "utncpt3251HARX");

    //password in source code is by exception accepted as the pw is only used for this cert.
    public static readonly CertificateInfo LSSClientCertInfo = new("CVR:29973334-FID:9100000000506", "BxP3n!7D");

    public const string
        RabbitMqSubscriberUser = "RabbitSubUser",
        RabbitMqSubscriberPassword = "WVU[Hv9Q8)", //this password is generated for this purpose only. Should be moves out of source code later.
        RabbitMqPublisherUser = "RabbitPubUser",
        RabbitMqPublisherPassword = "!!!-Hv9Q8["; //this password is generated for this purpose only. Should be moves out of source code later.
}

public record CertificateInfo(string SubjectName, string Password);