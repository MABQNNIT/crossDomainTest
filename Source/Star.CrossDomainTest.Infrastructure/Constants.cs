namespace Star.CrossDomainTest.Infrastructure;

public class Constants
{
    public const int WireMockDefaultHttpPort = 8080;
    public const int WireMockDefaultHttpsPort = 8443;

    public const string 
        LocalPfxPath = "/https/local.pfx",
        LocalPfxPassword = "1234";


    //password in source code is by exception accepted as the pw is only used for this cert.
    public static readonly CertificateInfo
        LSSClientCertInfo = new("CVR:29973334-FID:9100000000506", "BxP3n!7D"),
        ModerniseringFunktionscertifikatCertInfo = new("UI:DK-O:G:cfd06518-68a0-4f9f-8129-fca8064ad2e5", "snwbby8131GYCZ");
    
    public const string
        RabbitMqSubscriberUser = "RabbitSubUser",
        RabbitMqSubscriberPassword = "WVU[Hv9Q8)", //this password is generated for this purpose only. Should be moves out of source code later.
        RabbitMqPublisherUser = "RabbitPubUser",
        RabbitMqPublisherPassword = "!!!-Hv9Q8["; //this password is generated for this purpose only. Should be moves out of source code later.
}

public record CertificateInfo(string SubjectName, string Password);