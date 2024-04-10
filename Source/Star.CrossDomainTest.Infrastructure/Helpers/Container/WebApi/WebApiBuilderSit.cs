namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

public class WebApiBuilderSit : WebApiBuilderBase
{
    private readonly int _port;

    public WebApiBuilderSit(int port)
    {
        _port = port;
    }

    protected override WebApiBuilderBase Init()
    {
        return base.Init()
            .WithPortBinding(_port, 80)
            .WithEnvironment("ASPNETCORE_URLS", "http://+:80")
            .AddFeatures(isSit: true);
    }
}