namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class AnkiroSearchMockServerEndpoint : CustomMockServerEndpointBase
{
    public AnkiroSearchMockServerEndpoint(string scriptSubFolder) : base(scriptSubFolder)
    {
    }

    public override string ResponseExtension => ".xml";
    public override string ScriptFolder => "Ankiro/Search";
    public string GetEndpoint(string dockerHttpEndpoint) => new($"{dockerHttpEndpoint}Services/SearchWebService.svc");
}