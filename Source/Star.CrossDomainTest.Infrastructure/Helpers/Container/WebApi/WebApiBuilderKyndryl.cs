namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

public class WebApiBuilderKyndryl : WebApiBuilderBase
{
    private readonly int _port;

    public WebApiBuilderKyndryl(int port)
    {
        _port = port;
    }

    protected override WebApiBuilderBase Init()
    {
        return base.Init()
            .WithPortBinding(_port, 443)
            .WithEnvironment("ASPNETCORE_URLS", "http://+:80;https://+:443")
            .AddFeatures(isSit:false);
    }
}