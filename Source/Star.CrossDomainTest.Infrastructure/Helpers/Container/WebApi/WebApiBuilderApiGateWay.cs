//using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

//namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

//public class WebApiBuilderApiGateWay : WebApiBuilderBase
//{
//    private readonly int _port;

//    public WebApiBuilderApiGateWay(int port)
//    {
//        _port = port;
//    }

//    protected override WebApiBuilderBase Init()
//    {
//        return base.Init()
//            .WithPortBinding(_port, 443)
//            .WithEnvironment("ASPNETCORE_URLS", "https://+:443")
//            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", Constants.LocalPfxPath)
//            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", Constants.LocalPfxPassword)
//            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
//            .AddFeatures(isSit: true);
//    }
//}