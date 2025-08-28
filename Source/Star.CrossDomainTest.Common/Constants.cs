namespace Star.CrossDomainTest.Infrastructure;

public class Constants
{
    public const int WireMockDefaultHttpPort = 8080;
    public const int WireMockDefaultHttpsPort = 8443;

    //NOTE: Below password in source code is considered OK as certificates are completely useless outside tværgående test harness
    public const string
        LocalPfxPath = "/https/wildcard.star.localhost_20260916.pfx",
        LocalPfxPassword = "";

    //password in source code is by exception accepted as the pw is only used for this cert.
    //public static readonly CertificateInfo StarClientCert = new("UI:DK-O:G:ddbb1cba-ebca-4eea-ac6e-cb5942c1fbeb");
    public static readonly CertificateInfo StarClientCert = new("UI:DK-O:G:943CDD6F-374F-413D-AF54-6E677AB0F439");


    public static readonly CertificateInfo JobCenterClientCert = new("UI:DK-O:G:4eae74c5-804f-4db4-8fef-d0cb3b9e65f6");
    public static readonly CertificateInfo UnemploymentFundClientCert = new("UI:DK-O:G:b77b3a39-32b1-46b7-a53b-df86da402779");
    //public static readonly CertificateInfo LSSClientCertInfo = new("CVR:29973334-FID:9100000000506");

    //these passwords are generated for this purpose only.
    //public static UsernamePassword
    //    RabbitMqSubscriberUser = new("admin", "admin12345"),
    //    RabbitMqPublisherUser = new("admin", "admin12345");
}

public record CertificateInfo(string SubjectName);