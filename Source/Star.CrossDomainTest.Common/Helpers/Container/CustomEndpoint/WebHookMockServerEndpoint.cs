namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class WebHookMockServerEndpoint : CustomMockServerEndpointBase
{
    public WebHookMockServerEndpoint(string scriptSubFolder) : base(scriptSubFolder)
    {
    }

    public override string ScriptFolder => "Webhook";
    public string GetEndpoint(string dockerEndpoint) => new($"{dockerEndpoint}webhook");
}